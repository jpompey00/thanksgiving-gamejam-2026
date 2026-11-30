using Godot;
using System;

public class Modifier
{
    //effect - function()
    //description - used for tooltip

    public Action<Unit> modifierEffect;
    String description;
    public String iconPath;

    public Modifier(Action<Unit> mE, String d, String path)
    {
        modifierEffect = mE;
        description = d;
        iconPath = path;
    }
}
