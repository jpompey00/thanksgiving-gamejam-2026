using Godot;
using System;
using System.Collections.Generic;

public interface IMinion
{
    float HpRegen {get;}
    float skill1Cooldown {get;}
    float skill2Cooldown {get;}
     
    //skill 1 effect - function(Unit)
    Action<Unit> skill1 {get; set;}
    //skill 2 effect - function(Unit)
    Action<Unit> skill2 {get; set;}

    //modifiers
    List<Modifier> modifiers{get; set;}
    

}
