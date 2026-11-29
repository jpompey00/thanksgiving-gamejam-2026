using Godot;
using System;

public interface IPortal
{
    float respawnTime {get;}
    Timer respawnTimer {get;set;}
}
