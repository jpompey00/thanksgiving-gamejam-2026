using Godot;
using System;

public class Unit: Node
{
//hp
//damage per second
//attack speed

    public double currentHp {get; set;}
    public double hp {get; set;}
    public double def {get; set;}
    public float damagePerAttack {get; set;}
    public float attackSpeed {get; set;}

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
    }

    public void calculateDamage(float damage)
    {
        float defenseFloat = (float)Math.Round(def);
        float damageTaken = damage * 100 / (100 + defenseFloat);
        currentHp -= damageTaken;
    }
}
