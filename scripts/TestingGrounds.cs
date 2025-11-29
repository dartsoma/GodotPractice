using Godot;
using System;
using System.Threading;

public partial class TestingGrounds : Node
{
	// Do once

	[Export]
    public PackedScene MobScene { get; set; }

    private void _on_timer_timeout()
    {
        Monster mon = MobScene.Instantiate<Monster>();


		var mobSpawnLocation = GetNode<PathFollow3D>("SpawnPath/SpawnLoc");
		
		mobSpawnLocation.ProgressRatio = GD.Randf();

		Vector3 playerPosition = GetNode<Player>("Player").Position;
		mon.Initialize(mobSpawnLocation.Position, playerPosition);

		AddChild(mon);
		GD.Print("Spawned");
    }

}
