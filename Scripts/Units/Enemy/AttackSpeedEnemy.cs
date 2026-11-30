using Godot;
using System;
using System.Collections.Generic;

public class AttackSpeedEnemy : Enemy
{
    private const double HP = 30;
    private const float DAMAGE_PER_ATTACK = 4f;
    private const float ATTACK_SPEED = 2.5f;
    private const float DEF = 5f;

    public AttackSpeedEnemy()
    : base(HP, DAMAGE_PER_ATTACK, ATTACK_SPEED, DEF,
    new List<Modifier>(), new List<int>() { 3,2,1,4 })
    {

    }
}
