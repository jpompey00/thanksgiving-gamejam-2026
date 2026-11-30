using Godot;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;


//store the random upgrades for enemies and friendlies
public static class Database
{

    //example code -- replace
    // public static readonly Dictionary<string, Action<Unit>> Modifiers = new Dictionary<string, Action<Unit>>
    // {
    //     // ["Heal"] = unit => unit.Health += 10,
    //     // ["Poison"] = unit => unit.Health -= 5,
    // };

    public static Action<Unit> EnemyDefIncreaseLv1 = unit =>
    {
        if(unit is Enemy)
        {
             unit.def += 10;
        }
    };
    public static Action<Unit> DefIncreaseLv2 = unit =>
    {
        unit.def += 20;
    };
    public static Action<Unit> AttackSpeedIncreaseLv1 = unit =>
    {
        unit.attackSpeed *= 0.9f;
    };
    public static Action<Unit> AttackSpeedIncreaseLv2 = unit =>
    {
        unit.attackSpeed *= 0.8f;
    };
    public static Action<Unit> AttackIncreaseLv1 = unit =>
    {
        unit.damagePerAttack += 1;
    };
    public static Action<Unit> AttackIncreaseLv2 = unit =>
    {
        unit.damagePerAttack += 2;
    };

    //must stay below the effects above, static fields are set in order
    static Modifier EnemyDefIncreaseLevel1 = new Modifier(EnemyDefIncreaseLv1, "Description", "res://Assets/Buffs/Def_Up.png");
    static Modifier EnemyDefIncreaseLevel2 = new Modifier(DefIncreaseLv2, "Greatly increases enemy defense", "res://Assets/Buffs/Def_Up.png");
    static Modifier EnemyAttackSpeedIncreaseLevel1 = new Modifier(AttackSpeedIncreaseLv1, "Increases enemy attack speed", "res://Assets/Buffs/Attack_Speed_Up.png");
    static Modifier EnemyAttackSpeedIncreaseLevel2 = new Modifier(AttackSpeedIncreaseLv2, "Greatly increases enemy attack speed", "res://Assets/Buffs/Attack_Speed_Up.png");
    static Modifier EnemyAttackIncreaseLevel1 = new Modifier(AttackIncreaseLv1, "Increases enemy damage", "res://Assets/Buffs/Attack_Up.png");
    static Modifier EnemyAttackIncreaseLevel2 = new Modifier(AttackIncreaseLv2, "Greatly increases enemy damage", "res://Assets/Buffs/Attack_Up.png");

    //must stay below the modifiers above
    public static readonly List<Modifier> EnemyModifiers = new List<Modifier>
    {
        EnemyDefIncreaseLevel1,
        EnemyDefIncreaseLevel2,
        EnemyAttackSpeedIncreaseLevel1,
        EnemyAttackSpeedIncreaseLevel2,
        EnemyAttackIncreaseLevel1,
        EnemyAttackIncreaseLevel2
    };

}
