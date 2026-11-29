using Godot;
using System;
using System.Collections.Generic;
using System.Security.Permissions;

public class Warrior: Minion
{   
    private const double HP = 150;
    private const float DAMAGE_PER_ATTACK = 10f;
    private const float ATTACK_SPEED = 3f;
    private const double DEF = 20;
    private const float HP_REGEN = 0f;
    private const float SKILL1_COOLDOWN = 5f;
    private const float SKILL2_COOLDOWN = 10f;
    private const float THREAT_DECAY_RATE = 1f;
    private const int POSITION = 0;
    private const bool IS_PLAYER = false;
    
    
    public Warrior()
    :base(HP,DAMAGE_PER_ATTACK, 
    ATTACK_SPEED,DEF,HP_REGEN, SKILL1_COOLDOWN, 
    SKILL2_COOLDOWN, aoeDamageSkill, stunSkill, new List<Modifier>(),
    THREAT_DECAY_RATE, POSITION, IS_PLAYER)
    {
        
    }

    //check how modifiers can be done here, the player units won't be remade like enemies
    
    //to be implemented
    static Action<Unit> aoeDamageSkill = unit => {};
    static Action<Unit> stunSkill = unit => {};

    public override void _Ready()
    {
        attackIntervalBar = GetNode<ProgressBar>("/root/Control/Field/MinionRow/WarriorTest1/Hit Timer");
        healthBar = GetNode<ProgressBar>("/root/Control/Field/MinionRow/WarriorTest1/Hp Bar");
        timerSetup();
        attackIntervalBar.MaxValue = attackTimer.WaitTime;
        AddChild(attackTimer);
    }

    public override void _Process(float delta)
    {
        if(attackIntervalBar != null && attackTimer != null)
        {
            attackIntervalBar.Value = attackTimer.TimeLeft;
        }
    }


    public void timerSetup()
    {
         attackTimer = new Timer();
         attackTimer.WaitTime = attackSpeed;
         attackTimer.OneShot = false;
         attackTimer.PauseMode = PauseModeEnum.Inherit;
         attackTimer.Autostart = true;
         attackTimer.Connect("timeout", this, nameof(sendAttack));
    }

}
