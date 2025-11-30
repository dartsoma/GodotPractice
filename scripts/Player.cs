using Godot;
using System;

public partial class Player : CharacterBody3D
{
	[Export]
        public int speed { get; set; } = 14;

    [Export]
        public int fallingSpeed { get; set; } = 75;

    [Export]
        public int JumpImpulse { get; set; } = 20;
    
    [Export]
        public int BounceImpulse { get; set; } = 16;    

    [Signal]
    public delegate void HitEventHandler(); 

	private Vector3 _targetVelocity = Vector3.Zero;
    public override void _PhysicsProcess(double delta)
    {

        var direction = Vector3.Zero;


        if (Input.IsActionPressed("move_right"))
        {
            direction.X -= 1.0f;
        }
        if (Input.IsActionPressed("move_left"))
        {
            direction.X += 1.0f;
        }
        if (Input.IsActionPressed("move_back"))
        {
            direction.Z -= 1.0f;
        }
        if (Input.IsActionPressed("move_forward"))
        {
            direction.Z += 1.0f;
        }
        if (direction != Vector3.Zero)
        {
            direction = direction.Normalized();
            GetNode<Node3D>("Pivot").Basis = Basis.LookingAt(direction);
        }

        
        _targetVelocity = direction * speed;
        _targetVelocity.Y = Velocity.Y;

        if (!IsOnFloor())
        {
            _targetVelocity.Y -= fallingSpeed * (float)delta;
        }


        if (IsOnFloor() && Input.IsActionJustPressed("jump"))
        {   
            _targetVelocity.Y = JumpImpulse;
        }

    for (int index = 0; index < GetSlideCollisionCount(); index++)
    {
    
        KinematicCollision3D collision = GetSlideCollision(index);

        if (collision.GetCollider() is Monster mon)
        {

            if (Vector3.Up.Dot(collision.GetNormal()) > 0.1f)
            {

                mon.Squash();
                _targetVelocity.Y += BounceImpulse;

                break;
            }
        }
    }
        Velocity = _targetVelocity;
        MoveAndSlide();

    }


private void Die()
{
    EmitSignal(SignalName.Hit);
    QueueFree();
}


    private void _on_monster_detector_body_entered(Node3D body)
    {
    Die();
    }



}