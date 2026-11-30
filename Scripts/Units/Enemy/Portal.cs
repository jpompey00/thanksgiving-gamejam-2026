using Godot;
using System;
using System.Collections.Generic;

//add way to make sure game doesn't just get stuck
public class Portal : Enemy, IPortal
{
    private const double HP = 300;
    private const float DEF = 0f;
    private const float DAMAGE_PER_ATTACK = 0f;
    private const float ATTACK_SPEED = 0f;
    private const double HP_SCALE = 1.12;
    private const double MAX_RESPAWN_TIME = 12;
    private const double MIN_RESPAWN_TIME = 4;
    private const double RESPAWN_SCALE = 0.93;
    

    public float respawnTime { get; set; }
    public Timer respawnTimer { get; set; }

    [Signal]
    public delegate void emitRespawnSignal();   
    [Signal]
     public delegate void emitPortalDeathSignal();

    //need formula to increase these values by the level

    public double level;
    public TextureProgress respawnProgressBar;

    public Portal()
    : this(1)
    {
    }

    public Portal(double level)
    : base(setHP(HP, HP_SCALE, level), DAMAGE_PER_ATTACK, ATTACK_SPEED, DEF,
    new List<Modifier>(), new List<int>())
    {
        this.level = level;
        respawnTime = setRespawnTimer(level);
    }

    public override void _Ready()
    {   
        respawnTimerSetup();
        respawnProgressBar = GetNode<TextureProgress>("Respawn Timer");
        healthBar = GetNode<TextureProgress>("Hp Bar");
        respawnProgressBar.MaxValue = respawnTimer.WaitTime;
        healthBar.MaxValue = hp;
        AddChild(respawnTimer);
    }

    public override void _Process(float delta)
    {
        if(respawnProgressBar != null)
        {
            // GD.Print(respawnTimer.TimeLeft);
            respawnProgressBar.Value = respawnTimer.TimeLeft;    
        }
        if(healthBar != null)
        {
            healthBar.Value = currentHp;
        }
        if(healthBar.Value == 0 && !isDead)
        {
            sendPortalDeathSignal();
        }
    }


    public void resetForLevel(int newLevel)
    {
        level = newLevel;
        hp = setHP(HP, HP_SCALE, level);
        currentHp = hp;
        respawnTime = setRespawnTimer(level);
        isDead = false;

        healthBar.MaxValue = hp;
        healthBar.Value = currentHp;
        respawnTimer.WaitTime = respawnTime;
        respawnProgressBar.MaxValue = respawnTime;
        respawnTimer.Start();
    }

    static public float setRespawnTimer(double level)
    {
        double scaled = MAX_RESPAWN_TIME * Math.Pow(RESPAWN_SCALE, Math.Max(level - 1, 0));
        return (float)Math.Max(scaled, MIN_RESPAWN_TIME);
    }

    static public double setHP(double HP, double HP_SCALE, double level)
    {
        double scaled = HP * Math.Pow(HP_SCALE, Math.Max(level - 1, 0));
        return scaled;
    }

    public void respawnTimerConfig(Timer timer, IPortal portal)
    {
        timer.WaitTime = portal.respawnTime;
        timer.OneShot = false;
        timer.PauseMode = PauseModeEnum.Inherit;
        timer.Autostart = true;
    }

    public void respawnTimerSetup()
    {
        respawnTimer = new Timer();
        respawnTimerConfig(respawnTimer, this);
        respawnTimer.Connect("timeout", this, nameof(onRespawnTimerTimeout));
        
    }

    public void onRespawnTimerTimeout()
    {
        EmitSignal(nameof(emitRespawnSignal));
    }

    public void sendPortalDeathSignal()
    {
        EmitSignal(nameof(emitPortalDeathSignal));
        isDead = true;
    }
}
