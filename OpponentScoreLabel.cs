using Godot;
using System;

public partial class OpponentScoreLabel : Label
{
    private int _opponentScore = 0;

    public override void _Ready()
    {
        Text = $"{_opponentScore}";
        Node3D stageNode = GetOwner<Node3D>();

        Callable opponentLabelCall = new Callable(this, MethodName.OnIncrementOpponentScore);
        stageNode.Connect("IncrementOpponentScore", opponentLabelCall);
    }

    public void OnIncrementOpponentScore()
    {
        _opponentScore++;
        Text = $"{_opponentScore}";
    }
}
