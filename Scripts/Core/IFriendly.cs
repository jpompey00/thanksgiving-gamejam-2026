using Godot;
using System;


public interface IFriendly
{
    float threat {get;}
    float threatDecayRate{get;}
    //make this an enum
    int position{get;}
    Boolean isAlive{get;}
    Boolean isPlayer{get;}


}
