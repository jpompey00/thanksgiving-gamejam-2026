using Godot;
using System;
using System.Collections.Generic;
using System.Security.Permissions;

public class Rouge : Minion
{
    private const double HP = 150;
    private const float DAMAGE_PER_ATTACK = 10f;
    private const float ATTACK_SPEED = 3f;
    private const double DEF = 20;
    private const float HP_REGEN = 0f;
    private const float ABILITY1_COOLDOWN = 5f;
    private const float ABILITY2_COOLDOWN = 10f;
    private const float THREAT_DECAY_RATE = 1f;
    private const int POSITION = 0;
    private const bool IS_PLAYER = false;
    public float dotDamage = 2f;
    public float dotCount = 5;

    public Rouge()
    : base(HP, DAMAGE_PER_ATTACK,
    ATTACK_SPEED, DEF, HP_REGEN, ABILITY1_COOLDOWN,
    ABILITY2_COOLDOWN, damageAbility, stunAbility, new List<Modifier>(),
    THREAT_DECAY_RATE, POSITION, IS_PLAYER)
    {

    }

    
    static Action<Enemy, Minion> damageAbility = (enemy, minion) =>
    {
        //if unit currenthp > 0 do self damage
        //if unit currenthp <=0 heal self
        if (enemy != null && minion != null && minion is Rouge)
        {
            Rouge r = (Rouge)minion;
            
            //Dot ability, tag enemy, use variable to add dot counter and strenghth from this class, to enemy.cs 
            enemy.damageOverTime(r.dotCount,r.dotDamage);
            //enemy.calculateDamage(damage);
            
        }
    };
    static Action<Enemy, Minion> stunAbility = (enemy, minion) =>
    {
        //start a pause timer on the game manager, which pauses the enemy's attack
        enemy.isStunned = true;

    };

    public override void _Ready()
    {
        attackIntervalBar = GetNode<ProgressBar>("/root/Control/Field/MinionRow/RougeTest1/Hit Timer");
        healthBar = GetNode<ProgressBar>("/root/Control/Field/MinionRow/RougeTest1/Hp Bar");
        timerSetup();

        attackIntervalBar.MaxValue = attackTimer.WaitTime;
        healthBar.MaxValue = this.hp;
        AddChild(attackTimer);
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
    }

    public void timerSetup()
    {
        attackTimer = new Timer();
        timerConfig(attackTimer, this);
        attackTimer.Connect("timeout", this, nameof(sendAttack));
    }

    

}
