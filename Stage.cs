using Godot;
using System;
using System.Threading.Tasks;

public partial class Stage : Node3D
{
    [Export]
    public PackedScene BallScene { get; set; }
    [Signal]
    public delegate void IncrementPlayerScoreEventHandler();
    [Signal]
    public delegate void IncrementOpponentScoreEventHandler();
    private Ball ballRef;
    private Timer timerRef;
    private double prevBallZ;
    public override void _Ready()
    {
        Ball ball = BallScene.Instantiate<Ball>();
        ballRef = ball;
        ball.GlobalPosition = Vector3.Zero;

        Callable scoreWallCall = new Callable(this, MethodName.OnScoreWallHit);
        ball.Connect(Ball.SignalName.ScoreWallHit, scoreWallCall);

        Timer spawnTimer = GetNode<Timer>("Timer");
        Callable timerTimeoutCall = new Callable(this, MethodName.ResetAndLaunchBall);
        spawnTimer.Connect(Timer.SignalName.Timeout, timerTimeoutCall);
        timerRef = spawnTimer;
        spawnTimer.Start();

        OpponentPaddle opponentPaddle = GetNode<CharacterBody3D>("opponentPaddle") as OpponentPaddle;
        opponentPaddle.SetBall(ball);

        AddChild(ball);
    }

    private void OnScoreWallHit()
    {
        UpdateScoreAndReset();
    }

    private void ResetAndLaunchBall()
    {   
        ballRef.GlobalPosition = Vector3.Zero;
        ballRef.resetBallVelocity();
        LaunchTowardsContender();
    }

    public override void _Process(double delta)
    {
        double ballZPos = ballRef.GlobalPosition.Z;
        if (Math.Abs(ballZPos - prevBallZ) <= Double.Epsilon)
        {
            if (timerRef.TimeLeft > 0) return;
            timerRef.Start();
        }
        prevBallZ = ballRef.GlobalPosition.Z;
    }

    private void UpdateScoreAndReset()
    {
        Vector3 pongBallPos = ballRef.GlobalPosition;
        Vector3 playerPaddlePos = GetNode<CharacterBody3D>("playerPaddle").GlobalPosition;
        Vector3 opponentPaddle = GetNode<CharacterBody3D>("opponentPaddle").GlobalPosition;

        float distToPlayer = pongBallPos.DistanceTo(playerPaddlePos);
        float distToOpponent = pongBallPos.DistanceTo(opponentPaddle);

        if (distToOpponent < distToPlayer)
        {
            EmitSignal(SignalName.IncrementPlayerScore);
        }
        else
        {
            EmitSignal(SignalName.IncrementOpponentScore);
        }

        ballRef.GlobalPosition = Vector3.Zero;
        ballRef.resetBallVelocity();
        timerRef.Start();
    }

    private void LaunchTowardsContender()
    {
        Contender selection = (Contender)GD.RandRange(0, 1);
        string toGet = selection == Contender.PLAYER ? "playerPaddle" : "opponentPaddle";
        CharacterBody3D target = GetNode<CharacterBody3D>(toGet);
        Vector3 targetPos = target.GlobalPosition;
        ballRef.LaunchTowards(targetPos);
    }
}
