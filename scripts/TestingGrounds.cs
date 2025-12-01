using Godot;

public partial class TestingGrounds : Node
{
	private Player _player;

	public override void _Ready(){
		_player = GetNode<Player>("Player");
		 GetNode<Button>("UI/Retry").Hide();
	}

	[Export]
    public PackedScene MobScene { get; set; }

    private void _on_timer_timeout()
    {
        Monster mon = MobScene.Instantiate<Monster>();


		var mobSpawnLocation = GetNode<PathFollow3D>("SpawnPath/SpawnLoc");
		
		mobSpawnLocation.ProgressRatio = GD.Randf();

		Vector3 playerPosition = _player.Position;
		mon.Initialize(mobSpawnLocation.Position, playerPosition);

		AddChild(mon);

		mon.Squashed += GetNode<ScoreL>("UI/Backdrop/ScoreL").OnMonSquashed;
    }

	private void _on_player_hit()
    {
     GetNode<Timer>("MonsterSpawner").Stop();
	 GetNode<Button>("UI/Retry").Show();
    }
	private void _on_button_pressed()
{
        GetTree().ReloadCurrentScene();
}

}
