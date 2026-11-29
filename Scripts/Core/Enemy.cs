using Godot;
using System;
using System.Collections.Generic;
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
    private double dotMaxStack;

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
        this.dotTimer = new Timer();
        this.dotCounter = 0;
        this.dotStregnth = 0;
        AddChild(dotTimer);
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
    }


    public void stunTimerConfig(Timer timer, float time)
    {
        stunTimer.WaitTime = time;
        stunTimer.OneShot = true;
        stunTimer.PauseMode = PauseModeEnum.Inherit;
        stunTimer.Autostart = false;
        stunTimer.Connect("timeout", this, nameof(stunTimerTimeout));

    }

    public void stunTimerTimeout()
    {
        GD.Print("Stun ended");
        isStunned = false;
        attackTimer.Start();

    }

    public void dotTimerConfig(Timer timer, Unit unit)
    {
        
        dotTimer.WaitTime = 4f;
        dotTimer.OneShot = false;
        dotTimer.PauseMode = PauseModeEnum.Inherit;
        dotTimer.Autostart = false;
        dotTimer.Connect("timeout",this,nameof(dotTimerTimeout));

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
    }
    public void dotTimerTimeout()
    {
        currentHp = currentHp - dotStregnth;
        dotCounter--;
        if(dotCounter <= 0)
        {
            dotTimer.Stop();
        }
    }

}
