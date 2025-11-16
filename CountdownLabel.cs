using Godot;
using System;

public partial class CountdownLabel : Label
{
    Timer countdownTimerRef;
    public override void _Ready()
    {
        Timer timer = GetOwner<Node3D>().GetNode<Timer>("Timer");
        countdownTimerRef = timer;
    }

    public override void _Process(double delta)
    {
        Visible = countdownTimerRef.IsStopped()? false : true;
        Text = $"{Math.Floor(countdownTimerRef.TimeLeft+1)}";
    }
}
