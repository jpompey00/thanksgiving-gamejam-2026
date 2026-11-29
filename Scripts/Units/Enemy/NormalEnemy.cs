using Godot;
using System;
using System.Collections.Generic;

public class NormalEnemy : Enemy
{
    private const double HP = 40;
    private const float DAMAGE_PER_ATTACK = 5f;
    private const float ATTACK_SPEED = 4f;
    private const float DEF = 0f;
    
    public NormalEnemy()
    : base(HP, DAMAGE_PER_ATTACK, ATTACK_SPEED, DEF,
    new List<Modifier>(), new List<int>() { 1, 2, 3, 4 })
    {

    }


    public override void _Ready()
    {
        
        Godot.Collections.Array children = GetNode<Node>("/root/Control/Field/MinionRow").GetChildren();
        foreach(Node child in children){
            if(child is IFriendly)
            {
                targetPriority.Add((IFriendly) child);
            }
        }
        attackIntervalBar = GetNode<ProgressBar>("Hit Timer");
        healthBar = GetNode<ProgressBar>("Hp Bar");
        timerSetup();

        attackIntervalBar.MaxValue = attackTimer.WaitTime;
        healthBar.MaxValue = hp;
        AddChild(attackTimer);
        this.dotTimer = new Timer();
        this.dotTimerConfig(dotTimer);
        AddChild(dotTimer);
    }

    public override void _Process(float delta)
    {
        if (attackIntervalBar != null && attackTimer != null)
        {
            attackIntervalBar.Value = attackTimer.TimeLeft;
        }
        if(healthBar != null && currentHp > 0)
        {
            healthBar.Value = currentHp;
        }
        else
        {
            healthBar.Value = 0;
        }
        //GD.Print(dotTimer.TimeLeft);

        if(healthBar.Value == 0 && !isDead)
        {
            sendDeathSignal(this);
        }
    }

    public void timerSetup()
    {
        attackTimer = new Timer();
        timerConfig(attackTimer, this);
        // attackTimer.Connect("timeout", this, nameof(attackUnit));
        attackTimer.Connect("timeout", this, nameof(attackSignal));
        dotTimer = new Timer();
        timerConfig(dotTimer, this);

        
    }

    public void attackSignal()
    {
        GD.Print("[Enemy] Attack signal");
        if(targetPriority[0] is Unit)
        {
            Unit unit = (Unit)targetPriority[0];
            unit.calculateDamage(damagePerAttack);
        }
        else
        {
            GD.Print("Error, Target is not of type Unit");
        }

    }
}
