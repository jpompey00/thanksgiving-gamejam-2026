using Godot;
using System;
using System.Collections.Generic;
using System.Security.Permissions;

public class Rouge : Minion
{
    private const double HP = 400;
    private const float DAMAGE_PER_ATTACK = 22f;
    private const float ATTACK_SPEED = 2f;
    private const double DEF = 20;
    private const float HP_REGEN = 0f;
    private const float ABILITY1_COOLDOWN = 14.5f;
    private const float ABILITY2_COOLDOWN = 14.5f;
    private const float THREAT_DECAY_RATE = 5f;
    private const int POSITION = 2;
    private const bool IS_PLAYER = false;
    public float dotDamage = 32f;
    public float dotCount = 5;

    public float defenseShredAmount = .4f;

    public float defenseShredTime = 12f;

    public Rouge()
    : base(HP, DAMAGE_PER_ATTACK,
    ATTACK_SPEED, DEF, HP_REGEN, ABILITY1_COOLDOWN,
    ABILITY2_COOLDOWN, dotAbility, defenseShred, new List<Modifier>(),
    THREAT_DECAY_RATE, POSITION, IS_PLAYER)
    {

    }

    
    static Action<Enemy, Minion> dotAbility = (enemy, minion) =>
    {
        //if unit currenthp > 0 do self damage
        //if unit currenthp <=0 heal self
        if (enemy != null && minion != null && minion is Rouge)
        {
            Rouge r = (Rouge)minion;
            //Dot ability, tag enemy, use variable to add dot counter and strenghth from this class, to enemy.cs 
            GD.Print(r.Name + " uses poison ability on " + enemy.Name);
            enemy.damageOverTime(r.dotCount,r.dotDamage);
            enemy.spawnVfx("Poision");
            r.raiseThreat(30);
            r.isAbility1OnCooldown = true;
            r.startAbilityTimer(r.ability1CooldownTimer);
        }
    };
    static Action<Enemy, Minion> defenseShred = (enemy, minion) =>
    {
        if (enemy != null && minion != null && minion is Rouge)
        {
            Rouge r = (Rouge)minion;
            GD.Print(r.Name + " uses defense shred ability on " + enemy.Name);
            enemy.defenseDebuff(r.defenseShredAmount, r.defenseShredTime);
            enemy.spawnVfx("Defense_Down");
            r.raiseThreat(20);
            r.isAbility2OnCooldown = true;
            r.startAbilityTimer(r.ability2CooldownTimer);
        }
    };

    public override void _Ready()
    {
        attackIntervalBar = GetNode<TextureProgress>("Hit Timer");
        healthBar = GetNode<TextureProgress>("Hp Bar");
        timerSetup();

        attackIntervalBar.MaxValue = attackTimer.WaitTime;
        healthBar.MaxValue = this.hp;
        AddChild(attackTimer);
    }

    public void timerSetup()
    {
        attackTimer = new Timer();
        timerConfig(attackTimer, this);
        attackTimer.Connect("timeout", this, nameof(sendAttack));
    }

    

}
