using Godot;
using System;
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
