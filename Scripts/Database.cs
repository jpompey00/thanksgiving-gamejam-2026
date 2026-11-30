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
        unit.damagePerAttack += 3;
    };
    public static Action<Unit> AttackIncreaseLv2 = unit =>
    {
        unit.damagePerAttack += 6;
    };

    public static Action<Unit> AttackSpeedIncreaseLv3 = unit =>
    {
        unit.attackSpeed *= 0.65f;
    };
    public static Action<Unit> AttackIncreaseLv3 = unit =>
    {
        unit.damagePerAttack += 12;
    };

    //level 3 modifiers aren't offered before this level
    const int LEVEL_3_MIN_LEVEL = 4;

    //must stay below the effects above, static fields are set in order
    static Modifier EnemyDefIncreaseLevel1 = new Modifier(EnemyDefIncreaseLv1, "Description", "res://Assets/Buffs/Def_Up.png");
    static Modifier EnemyDefIncreaseLevel2 = new Modifier(DefIncreaseLv2, "Greatly increases enemy defense", "res://Assets/Buffs/Def_Up.png");
    static Modifier EnemyAttackSpeedIncreaseLevel1 = new Modifier(AttackSpeedIncreaseLv1, "Increases enemy attack speed", "res://Assets/Buffs/Attack_Speed_Up.png");
    static Modifier EnemyAttackSpeedIncreaseLevel2 = new Modifier(AttackSpeedIncreaseLv2, "Greatly increases enemy attack speed", "res://Assets/Buffs/Attack_Speed_Up.png");
    static Modifier EnemyAttackIncreaseLevel1 = new Modifier(AttackIncreaseLv1, "Increases enemy damage", "res://Assets/Buffs/Attack_Up.png");
    static Modifier EnemyAttackIncreaseLevel2 = new Modifier(AttackIncreaseLv2, "Greatly increases enemy damage", "res://Assets/Buffs/Attack_Up.png");
    static Modifier EnemyAttackSpeedIncreaseLevel3 = new Modifier(AttackSpeedIncreaseLv3, "Massively increases enemy attack speed", "res://Assets/Buffs/Attack_Speed_Up.png") { minLevel = LEVEL_3_MIN_LEVEL };
    static Modifier EnemyAttackIncreaseLevel3 = new Modifier(AttackIncreaseLv3, "Massively increases enemy damage", "res://Assets/Buffs/Attack_Up.png") { minLevel = LEVEL_3_MIN_LEVEL };

    //must stay below the modifiers above
    public static readonly List<Modifier> EnemyModifiers = new List<Modifier>
    {
        EnemyDefIncreaseLevel1,
        EnemyDefIncreaseLevel2,
        EnemyAttackSpeedIncreaseLevel1,
        EnemyAttackSpeedIncreaseLevel2,
        EnemyAttackIncreaseLevel1,
        EnemyAttackIncreaseLevel2,
        EnemyAttackSpeedIncreaseLevel3,
        EnemyAttackIncreaseLevel3
    };

    //friendly upgrades, general ones work on any minion
    public static readonly List<Modifier> FriendlyModifiers = new List<Modifier>
    {
        new Modifier(unit =>
        {
            if (unit is Minion m)
            {
                m.hp += 75;
            }
        }, "+75 max HP", "res://Assets/CardIcons/heal-icon-1.png", "Vitality"),
        new Modifier(unit =>
        {
            if (unit is Minion m)
            {
                m.damagePerAttack += 6;
            }
        }, "+6 attack damage", "res://Assets/CardIcons/attack-icon-2.png", "Sharpen"),
        new Modifier(unit =>
        {
            if (unit is Minion m)
            {
                m.attackSpeed *= 0.75f;
                m.ability1CooldownTimer.WaitTime *= 0.75f;
            }
        }, "Attack interval and Ability 1 cooldown 25% shorter", "res://Assets/CardIcons/haste-icon-1.png", "Haste: Offense"),
        new Modifier(unit =>
        {
            if (unit is Minion m)
            {
                m.def += 10;
            }
        }, "+10 defense", "res://Assets/CardIcons/defense-icon-1.png", "Iron Skin"),
        new Modifier(unit =>
        {
            if (unit is Minion m)
            {
                m.attackSpeed *= 0.75f;
                m.ability2CooldownTimer.WaitTime *= 0.75f;
            }
        }, "Attack interval and Ability 2 cooldown 25% shorter", "res://Assets/CardIcons/cooldown-icon-1.png", "Haste: Tactics"),
        new Modifier(unit =>
        {
            if (unit is Warrior w)
            {
                w.abilityMultiplier += 1.0;
            }
        }, "Warrior damage ability hits harder", "res://Assets/CardIcons/attack-icon-1.png", "Heavy Blow") { targetType = typeof(Warrior) },
        new Modifier(unit =>
        {
            if (unit is Warrior w)
            {
                w.stunDuration += 1f;
            }
        }, "Warrior stun lasts 1 second longer", "res://Assets/CardIcons/stun-icon-1.png", "Concussion") { targetType = typeof(Warrior) },
        new Modifier(unit =>
        {
            if (unit is Warrior w)
            {
                w.selfHealPercent += 0.25;
            }
        }, "Warrior heals 25% more HP on a killing blow", "res://Assets/CardIcons/attack-icon-1.png", "Bloodthirst") { targetType = typeof(Warrior) },
        new Modifier(unit =>
        {
            if (unit is Rouge r)
            {
                r.dotDamage += 6f;
            }
        }, "Rogue poison deals 6 more damage", "res://Assets/CardIcons/poision-icon-1.png", "Potent Venom") { targetType = typeof(Rouge) },
        new Modifier(unit =>
        {
            if (unit is Rouge r)
            {
                r.dotCount += 1f;
            }
        }, "Rogue poison ticks 1 more time", "res://Assets/CardIcons/poision-icon-2.png", "Lingering Venom") { targetType = typeof(Rouge) },
        new Modifier(unit =>
        {
            if (unit is Rouge r)
            {
                r.defenseShredAmount = Math.Max(r.defenseShredAmount - 0.15f, 0.1f);
            }
        }, "Rogue removes more enemy defense", "res://Assets/CardIcons/defense-icon-1.png", "Armor Breaker") { targetType = typeof(Rouge) },
        new Modifier(unit =>
        {
            if (unit is Monk m)
            {
                m.healBonus += 25;
            }
        }, "Monk heals 25 more", "res://Assets/CardIcons/heal-icon-2.png", "Greater Mending") { targetType = typeof(Monk) },
        new Modifier(unit =>
        {
            if (unit is Monk m)
            {
                m.attackSpeedShredAmount += 0.25f;
            }
        }, "Monk slows enemy attacks more", "res://Assets/CardIcons/cooldown-icon-2.png", "Pressure Point") { targetType = typeof(Monk) },
        new Modifier(unit =>
        {
            if (unit is Player p)
            {
                p.hp += 75;
                p.currentHp += 75;
            }
        }, "Player gains 75 max HP and heals 75", "res://Assets/CardIcons/heal-icon-1.png", "Fortify") { targetType = typeof(Player) }
    };

}
