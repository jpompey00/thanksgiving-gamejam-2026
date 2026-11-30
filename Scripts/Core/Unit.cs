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
        GD.Print(damageTaken + " damage done to " + this.Name);
        shake();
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
