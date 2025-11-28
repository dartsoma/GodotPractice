using Godot;
using System;

public partial class Player : CharacterBody3D
{
	[Export]
        public int speed { get; set; } = 14;

    [Export]
        public int fallingSpeed { get; set; } = 75;
	private Vector3 _targetVelocity = Vector3.Zero;
}
