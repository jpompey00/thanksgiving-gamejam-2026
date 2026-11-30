using Godot;
using System;

public class Player : Unit, IFriendly
{
    private const double HP = 300;
    private const float DAMAGE_PER_ATTACK = 1f;
    private const float ATTACK_SPEED = 0;
    private const double DEF = 10;

    public float threat {get;}

    public float threatDecayRate {get;}

    public int position {get;}

    public bool isAlive {get;}

    public bool isPlayer {get;}
    public float reviveCooldown;

    public TextureProgress reviveProgressBar; 
    public Timer reviveCooldownTimer;

    public bool canRevive = true;

    [Signal]
    public delegate void gameOverSignal();
    
    public Player()
    : base(HP, DEF, DAMAGE_PER_ATTACK, ATTACK_SPEED)
    {
        this.threat = -3;
        this.threatDecayRate = 0;
        this.position = 4;
        this.isAlive = true;
        this.isPlayer = true;
        this.reviveCooldown = 60;
    }

    public override void _Ready()
    {
        reviveProgressBar = GetNode<TextureProgress>("Respawn Bar");
        healthBar = GetNode<TextureProgress>("Hp Bar");
        reviveCooldownTimer = new Timer();
        reviveProgressBar.MaxValue = reviveCooldown;
        healthBar.MaxValue = currentHp;
        reviveTimerConfig(reviveCooldownTimer, this);
        AddChild(reviveCooldownTimer);
    }

    public override void _Process(float delta)
    {
        
        healthBar.Value = currentHp;
        reviveProgressBar.Value = reviveCooldownTimer.TimeLeft;
        if(currentHp <= 0 && !isDead)
        {
            emitGameOverSignal();
        }
    }


    public void emitGameOverSignal()
    {
        isDead = true;
        EmitSignal("gameOverSignal");
    }

    public void resetForLevel()
    {
        reviveCooldownTimer.Stop();
        canRevive = true;
    }

    //applies changed stats to the health bar after an upgrade
    public void refreshStats()
    {
        healthBar.MaxValue = hp;
    }

    public void reviveTimerConfig (Timer timer, Player p)
    {
        timer.WaitTime = p.reviveCooldown;
        timer.OneShot = true;
        timer.PauseMode = PauseModeEnum.Inherit;
        timer.Autostart = false;
        timer.Connect("timeout", this, nameof(reviveTimerTimeout));

    }

    public void reviveTimerTimeout()
    {
        canRevive = true;
        reviveCooldownTimer.Stop();
    }

    public void startReviveTimer()
    {
        canRevive = false;
        reviveCooldownTimer.WaitTime = reviveCooldown;
        reviveCooldownTimer.Start();
    }
    
}
