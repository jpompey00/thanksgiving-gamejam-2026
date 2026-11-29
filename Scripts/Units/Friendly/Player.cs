using Godot;
using System;

public class Player : Unit, IFriendly
{
    private const double HP = 100;
    private const float DAMAGE_PER_ATTACK = 0;
    private const float ATTACK_SPEED = 0;
    private const double DEF = 5;

    public float threat {get;}

    public float threatDecayRate {get;}

    public int position {get;}

    public bool isAlive {get;}

    public bool isPlayer {get;}
    public float reviveCooldown;

    public Player()
    : base(HP, DEF, DAMAGE_PER_ATTACK, ATTACK_SPEED)
    {
        this.threat = -3;
        this.threatDecayRate = 0;
        this.position = 3;
        this.isAlive = true;
        this.isPlayer = true;
        this.reviveCooldown = 4;
    }
}
