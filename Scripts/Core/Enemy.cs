using Godot;
using System;
using System.Collections.Generic;



public class Enemy : Unit
{
    protected List<Modifier> modifiers;
    protected List<Affliction> afflicitons;
    protected List<int> targetIndex;
    protected List<IFriendly> targetPriority;
    protected float threat;
    protected Timer stunTimer;
    public bool isStunned;
    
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

    public void sendDeathSignal(Enemy enemy)
    {
        EmitSignal(nameof(emitDeathSignal), enemy);
        this.isDead = true;
    }

}
