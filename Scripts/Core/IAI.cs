using Godot;
using System;
using System.Collections.Generic;

public interface IAI
{
    //determine priority
    //attack target

    //ability
    void determinePriorty(List<IFriendly> friendlies);

}
