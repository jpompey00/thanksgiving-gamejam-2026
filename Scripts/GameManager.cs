using Godot;
using System;


public class GameManager : Node
{   

    Node enemy1;
    Control warrior;

    // Declare member variables here. Examples:
    // private int a = 2;
    // private string b = "text";

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        enemy1 = GetNode<Node>("/root/Control/Field/EnemyRow/EnemyTest1");
        // GD.Print(enemy1 is Control);
        if(enemy1 != null && enemy1 is Control)
        {
            // GD.Print("Is  acontrol");
            enemy1.Connect("gui_input", this, nameof(eventRecieved));
            enemy1.Connect("mouse_entered", this, nameof(mouseEntered), new Godot.Collections.Array(){enemy1});
            enemy1.Connect("mouse_exited", this, nameof(mouseExited), new Godot.Collections.Array(){enemy1});
        }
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
            GD.Print("Warrior Selected"); 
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
            GD.Print("Ability 1 Pressed");
        }
        else if (Input.IsActionJustPressed("Ability_2"))
        {
            GD.Print("Ability 2 Pressed");
        }
        else if (Input.IsActionJustPressed("Single_Target"))
        {
            GD.Print("Single Target Pressed");
        }
        else if (Input.IsActionJustPressed("Group_Target"))
        {
            GD.Print("Group Target Pressed");
        }
        else if (Input.IsActionJustPressed("Pause"))
        {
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

    }

    public void mouseExited(Node node)
    {
        GD.Print("Mouse Exited" + node.Name);
    }
    
}
