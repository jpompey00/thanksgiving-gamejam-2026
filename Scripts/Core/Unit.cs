using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;

public class Unit : Control
{
    //hp
    //damage per second
    //attack speed

    public double currentHp { get; set; }
    public double hp { get; set; }
    public double def { get; set; }
    public float damagePerAttack { get; set; }
    public float attackSpeed { get; set; }
    public Timer attackTimer { get; set; }
    protected TextureProgress attackIntervalBar;
    protected TextureProgress healthBar;
    public bool isDead;

    private const float SHAKE_DISTANCE = 6f;
    private const float SHAKE_STEP = 0.0375f;
    private const float THRUST_DISTANCE = 20f;
    private const float THRUST_STEP = 0.1f;
    private const int NUMBER_FONT_SIZE = 28;
    private const float NUMBER_RISE = 40f;
    private const float NUMBER_DURATION = 0.7f;
    private const float NUMBER_SPREAD = 20f;
    private static readonly Color ENEMY_DAMAGE_COLOR = new Color(1f, 1f, 1f);
    protected static readonly Color FRIENDLY_DAMAGE_COLOR = new Color(1f, 0.35f, 0.35f);
    private static readonly Color HEAL_COLOR = new Color(0.4f, 1f, 0.4f);
    private static readonly Random numberRandom = new Random();
    private static DynamicFont numberFont;
    //where each animated node sits when it isn't moving
    private Dictionary<Control, Vector2> restPositions = new Dictionary<Control, Vector2>();

    // Godot needs a parameterless constructor to instance Node scripts
    public Unit()
    {
    }

    public Unit(double hp, double def, float damagePerSecond, float attackSpeed)
    {
        this.hp = hp;
        this.currentHp = hp;
        this.def = def;
        this.damagePerAttack = damagePerSecond;
        this.attackSpeed = attackSpeed;
        this.isDead = false;
    }

    public void calculateDamage(double damage)
    {
        double defenseFloat = Math.Round(def);
        double damageTaken = damage * 100 / (100 + defenseFloat);
        currentHp -= damageTaken;
        // GD.Print(damageTaken + " damage done to " + this.Name);
        shake();
        spawnDamageNumber(damageTaken, this is Enemy ? ENEMY_DAMAGE_COLOR : FRIENDLY_DAMAGE_COLOR);
    }

    public void spawnDamageNumber(double damage, Color color)
    {
        if (damage > 0)
        {
            spawnNumber(Math.Max(Math.Round(damage), 1).ToString(), color);
        }
    }

    public void spawnHealNumber(double heal)
    {
        if (heal > 0)
        {
            spawnNumber("+" + Math.Max(Math.Round(heal), 1), HEAL_COLOR);
        }
    }

    //a number that floats up from this unit and fades out. It's added to the
    //main scene so it finishes even if the unit is removed
    private void spawnNumber(string text, Color color)
    {
        Label number = new Label();
        number.Text = text;
        number.MouseFilter = MouseFilterEnum.Ignore;
        number.AddFontOverride("font", getNumberFont());
        number.AddColorOverride("font_color", color);
        GetNode("/root/Control").AddChild(number);

        Vector2 offset = new Vector2((float)(numberRandom.NextDouble() * 2 - 1) * NUMBER_SPREAD, 0);
        Vector2 start = RectGlobalPosition + RectSize / 2 - number.GetMinimumSize() / 2 + offset;
        number.RectGlobalPosition = start;

        Tween tween = new Tween();
        number.AddChild(tween);
        tween.InterpolateProperty(number, "rect_position:y", start.y, start.y - NUMBER_RISE, NUMBER_DURATION,
            Tween.TransitionType.Quad, Tween.EaseType.Out);
        //fades during the second half
        tween.InterpolateProperty(number, "modulate:a", 1f, 0f, NUMBER_DURATION / 2,
            Tween.TransitionType.Linear, Tween.EaseType.InOut, NUMBER_DURATION / 2);
        tween.Connect("tween_all_completed", number, "queue_free");
        tween.Start();
    }

    private static DynamicFont getNumberFont()
    {
        if (numberFont == null)
        {
            numberFont = new DynamicFont();
            numberFont.FontData = GD.Load<DynamicFontData>("res://Assets/Font/antiquity-print.ttf");
            numberFont.Size = NUMBER_FONT_SIZE;
            numberFont.OutlineSize = 2;
            numberFont.OutlineColor = Colors.Black;
        }
        return numberFont;
    }

    //plays an effect over this unit. It's added to the main scene so it
    //finishes even if the unit is removed
    public void spawnVfx(string animation)
    {
        PackedScene vfxScene = GD.Load<PackedScene>("res://Scenes/VFX/VFX_AnimatedSprite.tscn");
        AnimatedSprite vfx = (AnimatedSprite)vfxScene.Instance();
        vfx.Connect("animation_finished", vfx, "queue_free");
        GetNode("/root/Control").AddChild(vfx);
        vfx.GlobalPosition = RectGlobalPosition + RectSize / 2;
        vfx.Play(animation);
        //the scene is saved partway through an animation
        vfx.Frame = 0;
    }

    //quick horizontal shake when hit
    public void shake()
    {
        Tween tween = GetNodeOrNull<Tween>("/root/Control/Tween");
        if (tween == null)
        {
            return;
        }

        foreach (Control node in animatedNodes())
        {
            float rest = restPosition(node).x;
            tween.Remove(node, "rect_position:x");
            tweenPosition(tween, node, "rect_position:x", rest, rest + SHAKE_DISTANCE, SHAKE_STEP, 0);
            tweenPosition(tween, node, "rect_position:x", rest + SHAKE_DISTANCE, rest - SHAKE_DISTANCE, SHAKE_STEP * 2, SHAKE_STEP);
            tweenPosition(tween, node, "rect_position:x", rest - SHAKE_DISTANCE, rest, SHAKE_STEP, SHAKE_STEP * 3);
        }
        tween.Start();
    }

    //vertical lunge when attacking, enemies go down and friendlies go up
    public void thrust()
    {
        Tween tween = GetNodeOrNull<Tween>("/root/Control/Tween");
        if (tween == null)
        {
            return;
        }

        float distance = this is Enemy ? THRUST_DISTANCE : -THRUST_DISTANCE;
        foreach (Control node in animatedNodes())
        {
            float rest = restPosition(node).y;
            tween.Remove(node, "rect_position:y");
            tweenPosition(tween, node, "rect_position:y", rest, rest + distance, THRUST_STEP, 0);
            tweenPosition(tween, node, "rect_position:y", rest + distance, rest, THRUST_STEP, THRUST_STEP);
        }
        tween.Start();
    }

    //the unit itself is placed by its row, so its children move instead.
    //the portal's art is the unit node, so it moves directly
    private List<Control> animatedNodes()
    {
        List<Control> nodes = new List<Control>();
        if (this is Portal)
        {
            nodes.Add(this);
            return nodes;
        }

        foreach (Node child in GetChildren())
        {
            if (child is Control control)
            {
                nodes.Add(control);
            }
        }
        return nodes;
    }

    //saved before the first animation so repeated hits don't cause drift
    private Vector2 restPosition(Control node)
    {
        if (!restPositions.ContainsKey(node))
        {
            restPositions[node] = node.RectPosition;
        }
        return restPositions[node];
    }

    private void tweenPosition(Tween tween, Control node, string property, float from, float to, float duration, float delay)
    {
        tween.InterpolateProperty(node, property, from, to, duration,
            Tween.TransitionType.Sine, Tween.EaseType.InOut, delay);
    }

    public double calculateDamageNoEffect(double damage)
    {
        float defenseFloat = (float)Math.Round(def);
        return damage * 100 / (100 + defenseFloat);

    }

    public void timerConfig(Timer timer, Unit unit)
    {
        timer.WaitTime = unit.attackSpeed;
        timer.OneShot = false;
        timer.PauseMode = PauseModeEnum.Inherit;
        timer.Autostart = true;

    }

    // public void changeAttackTimerWaitTime(float newWaitTime)
    // {
    //     attackTimer.Stop();
    //     attackTimer.WaitTime = newWaitTime;
    //     attackTimer.Start();
    // }
}
