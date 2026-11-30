using Godot;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Security.Permissions;

public class Warrior : Minion
{
    private const double HP = 600;
    private const float DAMAGE_PER_ATTACK = 48f;
    private const float ATTACK_SPEED = 4f;
    private const double DEF = 40;
    private const float HP_REGEN = 0f;
    private const float ABILITY1_COOLDOWN = 5f;
    private const float ABILITY2_COOLDOWN = 5.5f;
    private const float THREAT_DECAY_RATE = 2f;
    private const int POSITION = 1;
    private const bool IS_PLAYER = false;

    public double abilityMultiplier = 3.0;
    public float stunDuration = 4f;
    //fractions of max HP
    public double selfDamagePercent = 0.2;
    public double selfHealPercent = 0.25;


    public Warrior()
    : base(HP, DAMAGE_PER_ATTACK,
    ATTACK_SPEED, DEF, HP_REGEN, ABILITY1_COOLDOWN,
    ABILITY2_COOLDOWN, damageAbility, stunAbility, new List<Modifier>(),
    THREAT_DECAY_RATE, POSITION, IS_PLAYER)
    {

    }

    //check how modifiers can be done here, the player units won't be remade like enemies

    //to be implemented
    //does big damage, ignoring a portion of defense. Does big damage at the cost of health.
    //If its the killing blow, it will heal back the cost
    static Action<Enemy, Minion> damageAbility = (enemy, minion) =>
    {
        //if unit currenthp > 0 do self damage
        //if unit currenthp <=0 heal self
        if (enemy != null && minion != null && minion is Warrior)
        {
            Warrior w = (Warrior)minion;
            double damage = w.damagePerAttack * w.abilityMultiplier * (100 + enemy.def) / (100 + enemy.def * 0.5);
            if (enemy.currentHp - enemy.calculateDamageNoEffect(damage) > 0)
            {
                w.selfDamage();
            }
            else
            {
                w.selfHeal();
            }
            GD.Print(w.Name + " uses damage ability on " + enemy.Name);
            enemy.spawnVfx("Warrior_Attack");
            enemy.calculateDamage(damage);
            minion.raiseThreat(40);
            minion.isAbility1OnCooldown = true;
            minion.startAbilityTimer(minion.ability1CooldownTimer);
        }
    };
    static Action<Enemy, Minion> stunAbility = (enemy, minion) =>
    {
        //start a pause timer on the game manager, which pauses the enemy's attack
        GD.Print(minion.Name + " uses stun ability on " + enemy.Name);
        enemy.stunTimerStart(((Warrior)minion).stunDuration);
        enemy.spawnVfx("Stun");
        minion.raiseThreat(100);
        minion.isAbility2OnCooldown = true;
        minion.startAbilityTimer(minion.ability2CooldownTimer);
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

    //edit numbers
    public void selfDamage()
    {
        double amount = hp * selfDamagePercent;
        currentHp -= amount;
        spawnDamageNumber(amount, FRIENDLY_DAMAGE_COLOR);
        // GD.Print("Self Damage inflicted by Ability");
    }

    public void selfHeal()
    {
        double amount = hp * selfHealPercent;
        currentHp += amount;
        spawnHealNumber(amount);
        // GD.Print("Self Heal inflicted by Ability");
    }

}
