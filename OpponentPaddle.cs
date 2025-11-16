using Godot;
using System;

public partial class OpponentPaddle : CharacterBody3D
{
    [Export]
    public float Speed { get; set; } = Constants.PLAYER_OPPONENT_SPEED;

    private float _targetXPosition;
    private Ball pongBallRef;
    private float lerpWeight = 0.11f;

    public override void _PhysicsProcess(double delta) {
        if (pongBallRef == null) return;
        _targetXPosition = Mathf.Lerp(_targetXPosition, pongBallRef.GlobalPosition.X, lerpWeight);

        float direction = Mathf.Sign(_targetXPosition - GlobalPosition.X);
        float distance = Mathf.Abs(_targetXPosition - GlobalPosition.X);

        float moveAmount = distance * Speed;

        Velocity = new Vector3(direction * moveAmount, 0, 0);
        MoveAndSlide();
    }

    public void SetBall(Ball pongBall)
    {
        pongBallRef = pongBall;
    }
}
