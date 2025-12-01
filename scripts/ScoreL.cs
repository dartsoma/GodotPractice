using Godot;
using System;

public partial class ScoreL : Label
{

  private int _score = 0;

	public void OnMonSquashed()
{
    _score += 500;
    Text = $"Score: {_score}";
}

private void _on_timer_timeout()
    {
        _score += 1;
        Text = $"Score: {_score}";
    }

}
