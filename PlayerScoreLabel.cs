using Godot;
using System;

public partial class PlayerScoreLabel : Label
{
    private int _playerScore = 0;

    public override void _Ready()
    {
        Text = $"{_playerScore}";
        Node3D stageNode = GetOwner<Node3D>();

        Callable playerLabelCall = new Callable(this, MethodName.OnIncrementPlayerScore);
        stageNode.Connect("IncrementPlayerScore", playerLabelCall);
    }

    public void OnIncrementPlayerScore()
    {
        _playerScore++;
        Text = $"{_playerScore}";
    }
}
