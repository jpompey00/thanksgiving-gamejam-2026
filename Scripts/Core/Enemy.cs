using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Odbc;



public class Enemy : Unit
{
    protected List<Modifier> modifiers;
    protected List<Affliction> afflicitons;
    protected List<int> targetIndex;
    protected List<IFriendly> targetPriority;
    protected float threat;
    protected Timer stunTimer;
    public bool isStunned;

    public Timer dotTimer;
    private double dotCounter;
    private double dotStregnth;
    private double dotMaxStack = 30;

    public Timer defenseDebuffTimer;


    public Timer attackSpeedDebuffTimer;

    public float originalAttackSpeed;
    public float originalDefense;

    protected HBoxContainer buffContainer;
    protected HBoxContainer debuffContainer;
    private const int MAX_BUFF_ICONS = 4;
    private static readonly Color POISON_DAMAGE_COLOR = new Color(0.75f, 0.4f, 1f);
    private Panel hoverPanel;


    
    [Signal]
    public delegate void emitDeathSignal(Enemy enemy);

    public Enemy()
    {
    }

    public Enemy(double hp, float damagePerSecond, float attackSpeed, float def,
        List<Modifier> modifiers, List<int> targetIndex)
        : base(hp, def, damagePerSecond, attackSpeed)
    {
        this.modifiers = modifiers;
        this.afflicitons = new List<Affliction>();
        this.targetPriority = new List<IFriendly>();
        this.targetIndex = targetIndex;
        this.threat = 0;
        
        this.dotCounter = 0;
        this.dotStregnth = 0;

        this.originalAttackSpeed = attackSpeed;
        this.originalDefense = def;
        
    }

    //shared setup for attacking enemies, Portal overrides these
    public override void _Ready()
    {
        addTargets("/root/Control/Field/MinionRow");
        addTargets("/root/Control/Field/PlayerRow");

        attackIntervalBar = GetNode<TextureProgress>("Hit Timer");
        healthBar = GetNode<TextureProgress>("Hp Bar");
        timerSetup();

        attackIntervalBar.MaxValue = attackTimer.WaitTime;
        healthBar.MaxValue = hp;
        hoverPanelSetup();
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
        else
        {
            healthBar.Value = 0;
        }

        if (healthBar.Value == 0 && !isDead)
        {
            sendDeathSignal(this);
        }
    }

    public void timerSetup()
    {
        attackTimer = new Timer();
        timerConfig(attackTimer, this);
        attackTimer.OneShot = true;
        attackTimer.Connect("timeout", this, nameof(attackSignal));

        dotTimer = new Timer();
        this.dotTimerConfig(dotTimer);

        defenseDebuffTimer = new Timer();
        this.defenseDebuffTimerConfig(defenseDebuffTimer);

        attackSpeedDebuffTimer = new Timer();
        this.attackSpeedDebuffTimerConfig(attackSpeedDebuffTimer);

        AddChild(attackTimer);
        AddChild(dotTimer);
        AddChild(attackSpeedDebuffTimer);
        AddChild(defenseDebuffTimer);
    }

    private void hoverPanelSetup()
    {
        hoverPanel = GetNodeOrNull<Panel>("Panel");
        if (hoverPanel == null)
        {
            return;
        }
        //the panel covers the enemy, so it can't take the mouse from it
        hoverPanel.MouseFilter = MouseFilterEnum.Ignore;
        Connect("mouse_entered", this, nameof(setHoverPanelVisible), new Godot.Collections.Array() { true });
        Connect("mouse_exited", this, nameof(setHoverPanelVisible), new Godot.Collections.Array() { false });
    }

    public void setHoverPanelVisible(bool visible)
    {
        hoverPanel.Visible = visible;
    }

    private void addTargets(string rowPath)
    {
        foreach (Node child in GetNode<Node>(rowPath).GetChildren())
        {
            if (child is IFriendly)
            {
                targetPriority.Add((IFriendly)child);
            }
        }
    }

    //living minion with the highest threat, ties follow targetIndex order of positions.
    //falls back to the player if no minion is alive
    protected Unit selectTarget()
    {
        IFriendly target = targetPriority
            .Where(x => !x.isPlayer && x is Unit unit && !unit.isDead && unit.currentHp > 0)
            .OrderByDescending(x => x.threat)
            .ThenBy(x => targetIndex.IndexOf(x.position))
            .FirstOrDefault();

        if (target == null)
        {
            target = targetPriority.FirstOrDefault(x => x.isPlayer);
        }
        return target as Unit;
    }
    //doesn't need a signal since the player units will be in the scene always.
    protected void attackUnit(List<Unit> Units)
    {   //target index should already be sorted here
        targetIndex.ForEach(x =>
        {
            if (Units[x].currentHp > 0)
            {
                Units[x].calculateDamage(this.damagePerAttack);
            }
        });
    }

    protected float getThreat(IFriendly friendly)
    {
        if (friendly.isAlive != true)
        {
            return -100;
        }

        return friendly.threat;
    }

    public void stunTimerStart(float time)
    {
        if (stunTimer == null)
        {
            stunTimer = new Timer();
            this.stunTimerConfig(stunTimer, time);
            AddChild(stunTimer);
        }
        
        attackTimer.Stop();
        stunTimer.Start();
        isStunned = true;
        setStatusVisible("Stun", true);
    }


    public void stunTimerConfig(Timer timer, float time)
    {
        stunTimer.WaitTime = time;
        stunTimer.OneShot = true;
        stunTimer.PauseMode = PauseModeEnum.Inherit;
        stunTimer.Autostart = false;
        stunTimer.Connect("timeout", this, nameof(stunTimerTimeout));

    }
    public void dotTimerConfig(Timer timer)
    {
        // GD.Print(timer.Name);
        timer.WaitTime = 1.5f;
        timer.OneShot = false;
        timer.PauseMode = PauseModeEnum.Inherit;
        timer.Autostart = false;
        timer.Connect("timeout",this,nameof(dotTimerTimeout));

    }
    public void attackSpeedDebuffTimerConfig(Timer timer)
    {
        // GD.Print(timer.Name);
        timer.WaitTime = 4f;
        timer.OneShot = false;
        timer.PauseMode = PauseModeEnum.Inherit;
        timer.Autostart = false;
        timer.Connect("timeout",this,nameof(attackSpeedDebuffTimerTimeout));

    }
    public void defenseDebuffTimerConfig(Timer timer)
    {
        // GD.Print(timer.Name);
        timer.WaitTime = 4f;
        timer.OneShot = false;
        timer.PauseMode = PauseModeEnum.Inherit;
        timer.Autostart = false;
        timer.Connect("timeout",this,nameof(defenseDebuffTimerTimeout));

    }

    public void stunTimerTimeout()
    {
        // GD.Print("Stun ended");
        isStunned = false;
        setStatusVisible("Stun", false);
        attackTimer.Start();

    }


    public void damageOverTime(double count, double strength)
    {
        
        dotCounter += count;
        if (dotCounter > dotMaxStack)
        {
            dotCounter = dotMaxStack;
        }
        dotStregnth = strength;
        dotTimer.Start();
        setStatusVisible("Posion", true);
    }
    public void dotTimerTimeout()
    {
        currentHp = currentHp - dotStregnth;
        // GD.Print(dotStregnth + " As DOT Damage");
        spawnDamageNumber(dotStregnth, POISON_DAMAGE_COLOR);
        dotCounter--;
        if(dotCounter <= 0)
        {
            dotTimer.Stop();
            setStatusVisible("Posion", false);
        }
    }

    public void defenseDebuff(float amount, float time)
    {
        //set current def to - some percentage
        this.def = (float) originalDefense * amount;
        defenseDebuffTimer.WaitTime = time;
        defenseDebuffTimer.Start();
        setStatusVisible("Def", true);

    }

    public void defenseDebuffTimerTimeout()
    {
        // GD.Print("Defense debuff end");
        this.def = originalDefense;
        setStatusVisible("Def", false);

    }

    public void attackSpeedDebuff(float amount, float time)
    {
        //set current attackspeed to some percentage
        float debuffAmt = (float) originalAttackSpeed * amount;
        this.attackSpeed = originalAttackSpeed + debuffAmt;
        attackSpeedDebuffTimer.WaitTime = time;
        attackSpeedDebuffTimer.Start();
        setStatusVisible("AttackSpeed", true);
    }

    public void attackSpeedDebuffTimerTimeout()
    {
        // GD.Print("Attack speed debuff end");
        this.attackSpeed = originalAttackSpeed;
        setStatusVisible("AttackSpeed", false);
    }

    //shows or hides an ailment icon, names match the nodes under "Current Status"
    private void setStatusVisible(string status, bool visible)
    {
        Control icon = GetNodeOrNull<Control>("Current Status/" + status);
        if (icon != null)
        {
            icon.Visible = visible;
        }
    }

    //run before the enemy is added to the scene, so timers and bars use the new stats
    public void applyModifiers(List<Modifier> activeModifiers)
    {
        buffContainer = GetNode<HBoxContainer>("Modifier Container/Buffs");
        debuffContainer = GetNode<HBoxContainer>("Modifier Container/Debuffs");
        activeModifiers.ForEach(x =>
        {
            x.modifierEffect(this);
            addBuffIcon(x.iconPath);
        });
        originalAttackSpeed = attackSpeed;
        originalDefense = (float)def;
        currentHp = hp;
    }

    private void addBuffIcon(string iconPath)
    {
        //only the first few are displayed, the rest still apply their effect
        if (buffContainer.GetChildCount() >= MAX_BUFF_ICONS || !ResourceLoader.Exists(iconPath))
        {
            return;
        }

        TextureRect icon = new TextureRect();
        icon.Texture = GD.Load<Texture>(iconPath);
        icon.MouseFilter = MouseFilterEnum.Ignore;
        buffContainer.AddChild(icon);
    }

    public void sendDeathSignal(Enemy enemy)
    {
        EmitSignal(nameof(emitDeathSignal), enemy);
        this.isDead = true;
    }



    public void attackSignal()
    {
        // GD.Print("[Enemy] Attack signal");
        Unit target = selectTarget();
        if (target != null)
        {
            // GD.Print(this.Name + " attacks " + target.Name);
            thrust();
            target.calculateDamage(damagePerAttack);
        }
        else
        {
            // GD.Print("Error, no target found");
        }
        attackTimer.WaitTime = attackSpeed;
        attackTimer.Start();
    }

}
