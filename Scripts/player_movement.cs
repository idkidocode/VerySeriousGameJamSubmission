using Godot;

public class player_movement : KinematicBody2D
{
    [Export] public RayCast2D floorRayCast;

    [Export] public float Speed = 200.0f;
    [Export] public float JumpPower = -700.0f;
    [Export] public float Gravity = 500.0f;

    bool getOnFloor()
    {
        var cast = floorRayCast.IsColliding();
        if(cast)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public override void _PhysicsProcess(float delta)
    {
        base._PhysicsProcess(delta);

        var velocity = new Vector2(0, 0);

        if(!getOnFloor())
        {
            velocity.y += Gravity; 
        }
            
        if (Input.IsActionJustPressed("ui_accept") && getOnFloor())
        {
            velocity.y = JumpPower;
        }
            

        var direction = Input.GetAxis("move_left", "move_right");
        if (direction != 0)
        {
            velocity.x = direction * Speed;
        }
        else
        {
            velocity.x = 0;
        }

        MoveAndSlide(velocity);
    }
}
