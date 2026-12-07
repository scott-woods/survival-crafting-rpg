using System;
using Godot;

[GlobalClass]
public partial class Hurtbox : Area2D
{
    // A plain C# event, because a struct like HitData can't be a Godot signal argument.
    public event Action<HitData> HitReceived;

    public void ReceiveHit(HitData hit) => HitReceived?.Invoke(hit);
}