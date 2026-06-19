using Godot;

public class player_movement : KinematicBody2D
{
    public float getRawX()
    {
        var vel = Input.GetAxis("move_left", "move_right");
        return vel;
    }

    public override void _PhysicsProcess(float delta)
    {
        var vel = getRawX();
        MoveAndSlide(new Vector2(vel, 0));
    }
}
