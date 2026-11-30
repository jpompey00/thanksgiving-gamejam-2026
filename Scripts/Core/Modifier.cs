using Godot;
using System;

public class Modifier
{
    //effect - function()
    //description - used for tooltip

    public Action<Unit> modifierEffect;
    public String name;
    public String description;
    public String iconPath;
    //which friendly class an upgrade can be offered to
    public Type targetType = typeof(Minion);
    //the earliest level an enemy modifier can be picked
    public int minLevel = 1;

    public Modifier(Action<Unit> mE, String d, String path, String n = "")
    {
        modifierEffect = mE;
        description = d;
        iconPath = path;
        name = n;
    }
}
