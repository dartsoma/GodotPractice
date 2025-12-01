using Godot;
using System;

public partial class Monster : CharacterBody3D

{
    Player _player;

    bool charging = false;

    [Export]

    public int RotationLag { get; set; } = 1;

    [Export]
    public int MinSpeed { get; set; } = 10;

    [Export]
    public int MaxSpeed { get; set; } = 18;

    private int randomSpeed;

    [Signal]
    public delegate void SquashedEventHandler();

    public override void _Ready()
    {

        _player = GetNode<Player>("../Player");

    }
    public override void _PhysicsProcess(double delta)
    {
        if (IsInstanceValid(_player))
        {

            if (charging == true)
            {
                Velocity = Vector3.Forward * randomSpeed;
            } else 
            if (randomSpeed == 10)
            {

                if (Position.DistanceTo(_player.Position)<10)
                {
                    charging = true;
                    randomSpeed = 0;
                    GetNode<Timer>("ChargeWait").Start();
                }

                LookAt(_player.Position, Vector3.Up);

                Rotation = new Vector3 ( 0f, Rotation.Y, 0f );


            }
            else
            {

                Vector3 direction = Position - _player.Position;
                float yRotation = Mathf.Atan2(direction.X, direction.Z);


                float turnSpeed = RotationLag * +((float)(randomSpeed - 10) / 8);

                Rotation = new Vector3( 0f, Mathf.Lerp(Rotation.Y, yRotation, turnSpeed * (float)delta), 0f);

            }
        }
        Velocity = Vector3.Forward * randomSpeed;
        Velocity = Velocity.Rotated(Vector3.Up, Rotation.Y);


        MoveAndSlide();
    }

    public void Initialize(Vector3 startPosition, Vector3 playerPosition)
    {


        LookAtFromPosition(startPosition, playerPosition, Vector3.Up);

        RotateY((float)GD.RandRange(-Mathf.Pi / 4.0, Mathf.Pi / 4.0));


        randomSpeed = GD.RandRange(MinSpeed, MaxSpeed);

        Velocity = Vector3.Forward * randomSpeed;

        Velocity = Velocity.Rotated(Vector3.Up, Rotation.Y);
    }

    public void Squash()
    {
        EmitSignal(SignalName.Squashed);
        QueueFree();
    }
    private void _leaves_view()
    {
        QueueFree();
    }

    private void _wait_till_charge()
    {
        randomSpeed = 20;
        GetNode<Timer>("ChargeWait").Stop();
    }

}
