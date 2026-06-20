using Godot;
using System;

public class Gun : Node2D
{
    public RayCast2D gunRaycast;
    [Export] public string HitableGroupName = "Enemy";

    public override void _Ready()
    {
        base._Ready();

        gunRaycast = GetNode<RayCast2D>("RayCast2D");
    }

    public override void _Process(float delta)
    {
        base._Process(delta);

        if(Input.IsActionJustPressed("shoot"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        gunRaycast.ForceRaycastUpdate();

        if(gunRaycast.IsColliding())
        {
            var collider = (KinematicBody2D)gunRaycast.GetCollider();
            if(collider.IsInGroup(HitableGroupName))
            {
                GD.Print("Hit An Object");
            }
        }
    }
}
