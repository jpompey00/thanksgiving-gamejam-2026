using Godot;
using System;
using System.Collections.Generic;

public class DefenseEnemy : Enemy
{
    // Declare member variables here. Examples:
    private const double HP = 200;
    private const float DAMAGE_PER_ATTACK = 16f;
    private const float ATTACK_SPEED = 4f;
    private const float DEF = 80f;

    public DefenseEnemy()
    : base(HP, DAMAGE_PER_ATTACK, ATTACK_SPEED, DEF,
    new List<Modifier>(), new List<int>() { 1,3,2,4 })
    {

    }
}
