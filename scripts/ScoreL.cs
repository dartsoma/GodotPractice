using Godot;
using System;

public partial class ScoreL : Label
{

  private int _score = 0;

	public void OnMonSquashed()
{
    _score += 1;
    Text = $"Score: {_score}";
}

}
