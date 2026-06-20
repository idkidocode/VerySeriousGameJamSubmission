using Godot;

public class player_movement : KinematicBody2D
{
    [Export] public float Speed = 200.0f;

    public override void _PhysicsProcess(float delta)
    {
        base._PhysicsProcess(delta);

        Vector2 velocity = Input.GetVector("move_left", "move_right", "move_up", "move_down") * Speed;
        LookAt(GetGlobalMousePosition());

        MoveAndSlide(velocity);
    }
}
