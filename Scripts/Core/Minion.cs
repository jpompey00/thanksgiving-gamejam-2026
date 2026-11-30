using Godot;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Remoting.Messaging;

public class Minion : Unit, IMinion, IFriendly
{

    public float HpRegen { get; }

    public Timer ability1CooldownTimer { get; }
    public bool isAbility1OnCooldown { get; set; }
    public Timer ability2CooldownTimer { get; }
    public bool isAbility2OnCooldown { get; set; }
    public Action<Enemy, Minion> ability1 { get; set; }
    public Action<Enemy, Minion> ability2 { get; set; }
    public List<Modifier> modifiers { get; set; }

    public float threat { get; set; }

    public float threatDecayRate { get; }

    public int position { get; }

    public bool isAlive { get; }

    public bool isPlayer { get; }

    public NextAction nextAction { get; set; }

    //setting the target also moves this minion's target icon
    public Enemy target
    {
        get { return currentTarget; }
        set
        {
            if (currentTarget == value)
            {
                return;
            }
            currentTarget = value;
            updateTargetIcon();
        }
    }
    private Enemy currentTarget;
    private Control targetIcon;
    private bool isSelected;
    private static readonly Color COOLDOWN_TINT = new Color(0.3f, 0.3f, 0.3f);
    //values above 1 brighten the icon
    private static readonly Color QUEUED_TINT = new Color(1.6f, 1.3f, 0.3f);
    private static readonly Color DEAD_TINT = new Color(0.35f, 0.35f, 0.35f);

    [Signal]
    public delegate void emitAttackSignal(NextAction action, Minion minion);


    public Minion()
    {
    }

    public Minion(double hp, float damagePerAttack, float attackSpeed, double def,
        float hpRegen, float ability1Cooldown, float ability2Cooldown,
        Action<Enemy, Minion> ability1, Action<Enemy, Minion> ability2, List<Modifier> modifiers,
        float threatDecayRate, int position, bool isPlayer)
        : base(hp, def, damagePerAttack, attackSpeed)
    {
        this.HpRegen = hpRegen;

        this.ability1CooldownTimer = new Timer();
        abilityTimerConfig(ability1CooldownTimer, ability1Cooldown);
        ability1CooldownTimer.Connect("timeout", this, nameof(ability1TimerTimeout));
        this.ability2CooldownTimer = new Timer();
        abilityTimerConfig(ability2CooldownTimer, ability2Cooldown);
        ability2CooldownTimer.Connect("timeout", this, nameof(ability2TimerTimeout));


        this.isAbility1OnCooldown = false;
        this.isAbility2OnCooldown = false;

        this.ability1 = ability1;
        this.ability2 = ability2;
        this.modifiers = modifiers;
        this.threat = 0;
        this.threatDecayRate = threatDecayRate;
        this.position = position;
        this.isAlive = true;
        this.isPlayer = isPlayer;
        this.target = null;
    }


    public override void _Process(float delta)
    {
        if (attackIntervalBar != null && attackTimer != null)
        {
            attackIntervalBar.Value = attackTimer.TimeLeft;
        }
        if (healthBar != null && currentHp > 0)
        {
            healthBar.Value = currentHp;
        }
        if (threat > 0)
        {
            threat = Math.Max(threat - threatDecayRate * delta, 0);
        }
        if (currentHp <= 0 && !isDead)
        {
            hasDied();
        }
        updateAbilityIcon("AbilityContainer/Ability1", isAbility1OnCooldown, nextAction == NextAction.ABILITY_1);
        updateAbilityIcon("AbilityContainer/Ability2", isAbility2OnCooldown, nextAction == NextAction.ABILITY_2);
    }

    //grays out an ability icon while it's on cooldown, gold while it's queued
    private void updateAbilityIcon(string iconPath, bool onCooldown, bool queued)
    {
        Control icon = GetNodeOrNull<Control>(iconPath);
        if (icon != null)
        {
            if (onCooldown)
            {
                icon.Modulate = COOLDOWN_TINT;
            }
            else
            {
                icon.Modulate = queued && !isDead ? QUEUED_TINT : Colors.White;
            }
        }
    }

    //needs a signal because enemy can change.
    //emit a signal based on what was chosen, game manager will recieve 
    //and route accordingly or call the Ability action
    //needs to put ability on cooldown
    public void sendAttack()
    {
        EmitSignal(nameof(emitAttackSignal), nextAction, this);
    }

    public void setAction(NextAction action)
    {
        switch (action)
        {
            case NextAction.AUTO:
                //send attack
                // GD.Print("Queued up Auto Attack");
                nextAction = action;
                break;
            case NextAction.ABILITY_1:
                //send attack
                if (isAbility1OnCooldown)
                {
                    // GD.Print("Ability 1 is on cooldown");
                    break;
                }
                // GD.Print("Queued up Ability 1");
                nextAction = action;
                break;
            case NextAction.ABILITY_2:
                if (isAbility2OnCooldown)
                {
                    // GD.Print("Ability 2 is on cooldown");
                    break;
                }
                // GD.Print("Queued up Ability 2");
                nextAction = action;
                break;
        }

    }


    public void abilityTimerConfig(Timer timer, float cooldown)
    {
        timer.WaitTime = cooldown;
        timer.OneShot = false;
        timer.PauseMode = PauseModeEnum.Inherit;
        timer.Autostart = true;
        AddChild(timer);

    }

    public void startAbilityTimer(Timer timer)
    {


        timer.Start();
    }


    public void raiseThreat(float amt)
    {
        if (threat + amt > 100)
        {
            threat = 100;
        }
        else
        {
            threat += amt;
        }
    }

    public void ability1TimerTimeout()
    {
        this.isAbility1OnCooldown = false;
    }
    public void ability2TimerTimeout()
    {
        this.isAbility2OnCooldown = false;
    }

    public void heal(double heal)
    {
        //overheal is allowed
        currentHp += heal;
        if (!isDead)
        {
            spawnHealNumber(heal);
        }
        // GD.Print("Heal inflicted by Ability");
    }

    public void revive()
    {
        if (this.isDead)
        {
            currentHp = hp / 50;
            isDead = false;
            Modulate = Colors.White;
            attackTimer.Start();
            setTargetIconVisible(true);
            updateSelectionPanel();
            spawnVfx("Revive");
        }
    }

    //living minions heal 1/3 of max HP, dead minions stay dead
    public void resetForLevel()
    {
        if (!isDead && currentHp > 0)
        {
            if (currentHp < hp)
            {
                currentHp = Math.Min(currentHp + hp / 3, hp);
            }
            attackTimer.Start();
        }

        threat = 0;
        target = null;
        nextAction = NextAction.AUTO;

        ability1CooldownTimer.Stop();
        ability2CooldownTimer.Stop();
        isAbility1OnCooldown = false;
        isAbility2OnCooldown = false;
    }

    //applies changed stats to the attack timer and bars after an upgrade
    public void refreshStats()
    {
        attackTimer.WaitTime = attackSpeed;
        attackIntervalBar.MaxValue = attackSpeed;
        healthBar.MaxValue = hp;
    }

    public void hasDied()
    {
        isDead = true;
        Modulate = DEAD_TINT;
        threat = 0;
        attackTimer.Stop();
        setTargetIconVisible(false);
        updateSelectionPanel();
    }

    public void setSelected(bool selected)
    {
        isSelected = selected;
        updateSelectionPanel();
    }

    //the panel only shows on a selected, living minion
    private void updateSelectionPanel()
    {
        Panel panel = GetNodeOrNull<Panel>("Panel");
        if (panel != null)
        {
            panel.Visible = isSelected && !isDead;
        }
    }

    private void updateTargetIcon()
    {
        //the old icon is already gone if its enemy was freed
        if (targetIcon != null && IsInstanceValid(targetIcon))
        {
            targetIcon.GetParent()?.RemoveChild(targetIcon);
            targetIcon.QueueFree();
        }
        targetIcon = null;

        HBoxContainer container = currentTarget?.GetNodeOrNull<HBoxContainer>("MinonTargetContainer");
        if (container == null)
        {
            return;
        }

        PackedScene iconScene = GD.Load<PackedScene>($"res://Scenes/TargetScenes/{GetType().Name}Target.tscn");
        targetIcon = (Control)iconScene.Instance();
        targetIcon.MouseFilter = MouseFilterEnum.Ignore;
        targetIcon.Visible = !isDead;
        targetIcon.SetMeta("position", position);
        container.AddChild(targetIcon);

        //keeps the icons in position order
        foreach (Node icon in container.GetChildren())
        {
            if (icon.HasMeta("position") && Convert.ToInt32(icon.GetMeta("position")) > position)
            {
                container.MoveChild(targetIcon, icon.GetIndex());
                break;
            }
        }
    }

    private void setTargetIconVisible(bool visible)
    {
        if (targetIcon != null && IsInstanceValid(targetIcon))
        {
            targetIcon.Visible = visible;
        }
    }
}
