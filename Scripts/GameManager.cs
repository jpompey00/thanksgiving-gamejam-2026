using Godot;
using System;
using System.Collections.Generic;
using System.Linq;


public class GameManager : Node
{
    Minion selectedMinion = null;
    List<Enemy> enemyList = new List<Enemy>();
    List<Minion> minionList = new List<Minion>();
    HBoxContainer enemyContainer;
    HBoxContainer minionContainer;

    Control enemy1;
    Control enemy2;
    Control enemy3;
    Control enemy4;
    Minion warrior;
    Minion rogue;
    Minion monk;

    Control mouseTrackedNode;



    // Declare member variables here. Examples:
    // private int a = 2;
    // private string b = "text";

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        Godot.Collections.Array enemyArr = GetNode("/root/Control/Field/EnemyRow").GetChildren();
        foreach (var enemy in enemyArr)
        {
            if (enemy is Enemy && enemy is Control)
            {
                enemyList.Add((Enemy)enemy);
                Control enemyControl = (Control)enemy;
                enemyControl.Connect("gui_input", this, nameof(eventRecieved));
                enemyControl.Connect("mouse_entered", this, nameof(mouseEntered), new Godot.Collections.Array() { enemyControl });
                // enemyControl.Connect("mouse_exited", this, nameof(mouseExited), new Godot.Collections.Array() { enemyControl });
            }
        }

        Godot.Collections.Array MinionArr = GetNode("/root/Control/Field/MinionRow").GetChildren();
        foreach (var minion in MinionArr)
        {
            if (minion is Minion)
            {
                Minion m = (Minion)minion;
                minionList.Add(m);
                m.Connect("emitAttackSignal", this, nameof(attackFromMinionRecieved));
                warrior = m;
            }
        }

        selectedMinion = warrior;
    }



    public override void _Process(float delta)
    {
        inputManager();
    }

    public override void _UnhandledInput(InputEvent @event)
    {

    }


    //input function
    public void inputManager()
    {
        if (Input.IsActionJustPressed("Select_Warrior"))
        {
            /*
           Should decide what unit you're controlling
           Should revive the unit if it dies and put rez on cooldown
           I - none, O- none, flip flag
           */
            if (warrior != null && warrior is Minion)
            {
                selectedMinion = (Minion)warrior;
                GD.Print("Warrior Selected = " + warrior.Name);
            }
            else
            {
                GD.Print("Issue selecting Warrior");
            }

        }
        else if (Input.IsActionJustPressed("Select_Rouge"))
        {
            GD.Print("Rogue Selected");
        }
        else if (Input.IsActionJustPressed("Select_Monk"))
        {
            GD.Print("Monk Selected");
        }
        else if (Input.IsActionJustPressed("Ability_1"))
        {
            /*
            Based on the selected unit, and the hovered enemy
            it should queue up A1
            */
            GD.Print("Ability 1 Pressed");
            if (selectedMinion != null)
            {
                selectedMinion.setAction(NextAction.ABILITY_1);
                if (mouseTrackedNode != null && mouseTrackedNode is Enemy)
                {
                    selectedMinion.target = (Enemy)mouseTrackedNode;
                }
            }


        }
        else if (Input.IsActionJustPressed("Ability_2"))
        {
            GD.Print("Ability 2 Pressed");
            if (selectedMinion != null)
            {
                selectedMinion.setAction(NextAction.ABILITY_2);
                if (mouseTrackedNode != null && mouseTrackedNode is Enemy)
                {
                    selectedMinion.target = (Enemy)mouseTrackedNode;
                }
            }
        }
        else if (Input.IsActionJustPressed("Single_Target"))
        {
            /*
            Based on the selected enemy, and selected unit, it should
            direct aggro toward that one
            */
            GD.Print("Single Target Pressed");
            if (selectedMinion != null)
            {
                selectedMinion.setAction(NextAction.AUTO);
                if (mouseTrackedNode != null && mouseTrackedNode is Enemy)
                {
                    selectedMinion.target = (Enemy)mouseTrackedNode;
                }
            }
        }
        else if (Input.IsActionJustPressed("Group_Target"))
        {
            /*
            Based on the selected enemy, it should
            direct all aggro toward that one
            */
            GD.Print("Group Target Pressed");
        }
        else if (Input.IsActionJustPressed("Pause"))
        {
            /*
            Should pause the game and all timers
            Should not be functional during upgrade time
            */
            GD.Print("Pause Pressed");
        }
    }





    //signals
    public void eventRecieved(InputEvent e)
    {
        // GD.Print(e);
    }
    public void mouseEntered(Node node)
    {
        GD.Print("Mouse Entered " + node.Name);
        if (node is Control)
        {
            GD.Print("Tracking node: " + node.Name);
            mouseTrackedNode = (Control)node;
        }

    }

    // public void mouseExited(Node node)
    // {
    //     GD.Print("Mouse Exited" + node.Name);
    //     if(node is Control)
    //     {
    //         mouseTrackedNode = null;
    //     }
    // }

    public void attackFromMinionRecieved(NextAction action, Minion minion)
    {
        if (minion.target == null)
        {
            // if (mouseTrackedNode != null && mouseTrackedNode is Enemy)
            // {
            //     minion.target = (Enemy)mouseTrackedNode;
            //     GD.Print("Target selected " + minion.target.Name);
            // }
            // else
            // {
                minion.target = automaticTarget();
            // }

        }

        GD.Print("Attack received from " + minion.Name + " with action " + action);
        if (action == NextAction.ABILITY_1)
        {

            minion.ability1(minion.target, minion);
        }
        else if (action == NextAction.ABILITY_2)
        {
            minion.ability2(minion.target, minion);
        }
        else
        {
            minion.target.calculateDamage(minion.damagePerAttack);
        }
    }


    public void manualTarget()
    {

    }

    //misc
    public Enemy automaticTarget()
    {
        //target lowest HP
        Enemy target = enemyList.OrderBy(x => x.currentHp).FirstOrDefault();
        if (target != null)
        {
            GD.Print("Automatic Target chosen: " + target.Name);
            return target;

        }
        else
        {
            GD.Print("No enemies found");
        }
        return null;
    }
}
