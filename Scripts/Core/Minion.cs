using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;

public class Minion : Unit, IMinion, IFriendly 
{
    
    public float HpRegen {get;}

    public float skill1Cooldown {get;}

    public float skill2Cooldown {get;}

    public Action<Unit> skill1 {get; set;}
    public Action<Unit> skill2 {get; set;}
    public List<Modifier> modifiers {get; set;}

    public float threat {get;}

    public float threatDecayRate {get;}

    public int position {get;}

    public bool isAlive {get;}

    public bool isPlayer {get;}

    public Timer attackTimer{get;set;}
    protected ProgressBar attackIntervalBar;
    protected ProgressBar healthBar;
    public Minion()
    {
    }

    public Minion(double hp, float damagePerAttack, float attackSpeed, double def,
        float hpRegen, float skill1Cooldown, float skill2Cooldown,
        Action<Unit> skill1, Action<Unit> skill2, List<Modifier> modifiers,
        float threatDecayRate, int position, bool isPlayer)
        : base(hp, def, damagePerAttack, attackSpeed)
    {
        this.HpRegen = hpRegen;
        this.skill1Cooldown = skill1Cooldown;
        this.skill2Cooldown = skill2Cooldown;
        this.skill1 = skill1;
        this.skill2 = skill2;
        this.modifiers = modifiers;
        this.threat = 0;
        this.threatDecayRate = threatDecayRate;
        this.position = position;
        this.isAlive = true;
        this.isPlayer = isPlayer;
    }

    //needs a signal because enemy can change.
    public void sendAttack()
    {
        GD.Print("Attack Signal Sent");
    }
}
