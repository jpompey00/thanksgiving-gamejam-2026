using Godot;
using System;
using System.Collections.Generic;

public class AttackEnemy : Enemy
{
    private const double HP = 35;
    private const float DAMAGE_PER_ATTACK = 4.5f;
    private const float ATTACK_SPEED = 4.5f;
    private const float DEF = 10f;

    public AttackEnemy()
    : base(HP, DAMAGE_PER_ATTACK, ATTACK_SPEED, DEF,
    new List<Modifier>(), new List<int>() { 2,3, 1, 4 })
    {

    }
}
