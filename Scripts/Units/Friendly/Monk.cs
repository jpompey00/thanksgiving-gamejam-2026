using Godot;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Security.Permissions;

public class Monk : Minion
{
    private const double HP = 450;
    private const float DAMAGE_PER_ATTACK = 30f;
    private const float ATTACK_SPEED = 3f;
    private const double DEF = 25;
    private const float HP_REGEN = 0f;
    private const float ABILITY1_COOLDOWN = 19f;
    private const float ABILITY2_COOLDOWN = 4f;
    private const float THREAT_DECAY_RATE = 8f;
    private const int POSITION = 3;
    private const bool IS_PLAYER = false;

    //fraction of each ally's max HP, plus a flat bonus from upgrades
    public double healPercent = 0.2;
    public double healBonus = 0;
     public float attackSpeedShredAmount = .5f;

    public float attackSpeedShredTime = 6.5f;

    public Monk()
    : base(HP, DAMAGE_PER_ATTACK,
    ATTACK_SPEED, DEF, HP_REGEN, ABILITY1_COOLDOWN,
    ABILITY2_COOLDOWN, healAbility, attackSpeedShred, new List<Modifier>(),
    THREAT_DECAY_RATE, POSITION, IS_PLAYER)
    {

    }

    //check how modifiers can be done here, the player units won't be remade like enemies

    //to be implemented
    //does big damage, ignoring a portion of defense. Does big damage at the cost of health.
    //If its the killing blow, it will heal back the cost
    static Action<Enemy, Minion> healAbility = (enemy, minion) =>
    {
        //if unit currenthp > 0 do self damage
        //if unit currenthp <=0 heal self
        if (enemy != null && minion != null && minion is Monk)
        {
            //need formula for this.
            Monk w = (Monk)minion;
            GD.Print(w.Name + " uses heal ability");
            w.healAllAllies();
            w.raiseThreat(60);
            w.isAbility1OnCooldown = true;
            w.startAbilityTimer(minion.ability1CooldownTimer);
        }
    };
    static Action<Enemy, Minion> attackSpeedShred = (enemy, minion) =>
    {
        if (enemy != null && minion != null && minion is Monk)
        {
            Monk m = (Monk)minion;
            GD.Print(m.Name + " uses slow ability on " + enemy.Name);
            enemy.attackSpeedDebuff(m.attackSpeedShredAmount, m.attackSpeedShredTime);
            enemy.spawnVfx("Speed_Down");
            m.raiseThreat(20);
            m.isAbility2OnCooldown = true;
            m.startAbilityTimer(minion.ability2CooldownTimer);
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

    //edit numbers
    public void selfDamage()
    {
        currentHp -= 10;
        // GD.Print("Self Damage inflicted by Ability");
    }

    public void healAllAllies()
    {
        Godot.Collections.Array children = GetNode<Node>("/root/Control/Field/MinionRow").GetChildren();
        foreach(Node child in children){
            if(child != null && child is Minion)
            {  
                Minion m = (Minion) child;
                m.heal(m.hp * healPercent + healBonus); 
                if (!m.isDead)
                {
                    m.spawnVfx("Heal");
                }
            }
        }
    }

}
