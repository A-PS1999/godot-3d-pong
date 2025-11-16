using Godot;
using System;

public partial class PlayerPaddle : CharacterBody3D
{
    [Export]
    public float Speed { get; set; } = Constants.PLAYER_OPPONENT_SPEED;

    private Vector3 _targetVelocity = Vector3.Zero;

    public override void _PhysicsProcess(double _) {
        var direction = Vector3.Zero;

        if (Input.IsActionPressed("move_right")) {
            direction.X += 1.0f;
        }
        if (Input.IsActionPressed("move_left")) {
            direction.X -= 1.0f;
        }

        _targetVelocity.X = direction.X * Speed;

        Velocity = _targetVelocity;
        MoveAndSlide();
    }
}
