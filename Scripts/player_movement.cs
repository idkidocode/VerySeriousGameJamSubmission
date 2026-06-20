using Godot;

public class player_movement : KinematicBody2D
{
    [Export] public float Speed = 200.0f;
    public Node2D WeaponAnchor;

    public override void _Ready()
    {
        base._Ready();

        WeaponAnchor = GetNode<Node2D>("WeaponAnchor");
    }

    public override void _PhysicsProcess(float delta)
    {
        base._PhysicsProcess(delta);

        Vector2 velocity = Input.GetVector("move_left", "move_right", "move_up", "move_down") * Speed;
        
        // Rotate the weapon to face the mouse cursor and flip it if it's facing left
        WeaponAnchor.LookAt(GetGlobalMousePosition());
        WeaponAnchor.RotationDegrees = Mathf.Wrap(WeaponAnchor.RotationDegrees, 0, 360);
        if(WeaponAnchor.RotationDegrees > 90 && WeaponAnchor.RotationDegrees < 270)
        {
            WeaponAnchor.Scale = new Vector2(1, -1);
        }
        else
        {
            WeaponAnchor.Scale = new Vector2(1, 1);
        }

        MoveAndSlide(velocity);
    }
}
