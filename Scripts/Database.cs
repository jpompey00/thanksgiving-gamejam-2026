using Godot;
using System;
using System.Collections.Generic;


//store the random upgrades for enemies and friendlies
public static class Database
{

    //example code -- replace
    public static readonly Dictionary<string, Action<Unit>> Modifiers = new Dictionary<string, Action<Unit>>
    {
        // ["Heal"] = unit => unit.Health += 10,
        // ["Poison"] = unit => unit.Health -= 5,
    };

    public static Action<Unit> Test = unit =>
    {
        // logic goes here, e.g.
        // unit.Health += 10;
    };


}
