using Godot;
using System;

public partial class Ball : CharacterBody3D
{
    private const float DEFAULT_FORCE = 6.0f;
    private const float MAX_BOUNCE_ANGLE = 75.0f;
    [Export]
    public float BallSpeed { get; set; } = DEFAULT_FORCE;

    [Signal]
    public delegate void ScoreWallHitEventHandler();

    private Vector3 BallVelocity = Vector3.Zero;

    public override void _PhysicsProcess(double delta)
    {
        KinematicCollision3D collision = MoveAndCollide(BallVelocity * (float)delta * BallSpeed);

        if (collision != null)
        {
            BounceOff(collision);
        }
    }

    private void BounceOff(KinematicCollision3D collision)
    {
        Node3D collisionObj = collision.GetCollider() as Node3D;
        Vector3 collisionNormal = collision.GetNormal();

        if (collisionObj.IsInGroup("paddles"))
        {
            Transform3D paddleTransform = collisionObj.GlobalTransform;
            Vector3 collisionPointLocal = paddleTransform.Inverse() * collision.GetPosition();

            Vector3 paddleSize = GetPaddleShape(collisionObj);
            float hitFactor = Mathf.Clamp(collisionPointLocal.X / (paddleSize.X / 2.0f), -1.0f, 1.0f);

            float bounceAngle = hitFactor * Mathf.DegToRad(MAX_BOUNCE_ANGLE);
            Vector3 newDirection = new Vector3(Mathf.Sin(bounceAngle), 0, Mathf.Sign(collisionNormal.Z));
            BallVelocity = newDirection.Normalized() * BallVelocity.Length();
        }
        else if (collisionObj.IsInGroup("scoreWalls"))
        {
            EmitSignal(SignalName.ScoreWallHit);
        }
        else
        {
            BallVelocity = BallVelocity.Bounce(collisionNormal);
        }
    }
    
    private Vector3 GetPaddleShape(Node3D paddle)
    {
        BoxShape3D shape = paddle.GetNode<CollisionShape3D>("CollisionShape3D").Shape as BoxShape3D;
        return shape.Size;
    }

    public void resetBallVelocity()
    {
        BallVelocity = Vector3.Zero;
    }

    public Vector3 GetBallVelocity()
    {
        return BallVelocity;
    }

    public void LaunchTowards(Vector3 targetPos, float launchSpeed = DEFAULT_FORCE)
    {
        BallVelocity = targetPos.Normalized() * launchSpeed;
    }
}
