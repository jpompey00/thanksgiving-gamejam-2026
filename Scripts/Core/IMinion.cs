using Godot;
using System;
using System.Collections.Generic;

public interface IMinion
{
    float HpRegen {get;}
    Timer ability1CooldownTimer {get;}
    Timer ability2CooldownTimer {get;}
     
    //ability 1 effect - function(Unit)
    Action<Enemy, Minion> ability1 {get; set;}
    //ability 2 effect - function(Unit)
    Action<Enemy, Minion> ability2 {get; set;}

    //modifiers
    List<Modifier> modifiers{get; set;}
    

}
