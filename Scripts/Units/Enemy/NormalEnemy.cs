using Godot;
using System;
using System.Collections.Generic;

public class NormalEnemy : Enemy
{
    private const double HP = 180;
    private const float DAMAGE_PER_ATTACK = 16f;
    private const float ATTACK_SPEED = 4f;
    private const float DEF = 0f;
    
    public NormalEnemy()
    : base(HP, DAMAGE_PER_ATTACK, ATTACK_SPEED, DEF,
    new List<Modifier>(), new List<int>() { 1, 2, 3, 4 })
    {

    }
}
