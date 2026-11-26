using GameLib.Engine;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

/// <summary>
/// Component that represents a gameobject's physical presence in the world.
/// Does not define size or bounds of the object.
/// Handles Kinematics, Force Application, and Impulses.
/// </summary>
public class RigidBody : Component
{
    public const float PixelsPerMeter = 100f;

    public float Mass { get; set; }
    public Vector2 Velocity { get; set; } = Vector2.Zero;
    public Vector2 Acceleration { get; private set; } = Vector2.Zero;
    private Vector2 _forces = Vector2.Zero;

    public RigidBody(float mass = 1f)
    {
        Mass = mass;
    }

    /// <summary>
    /// Adds a force to the accumulated forces acting on this body (D'Alembert's principle).
    /// </summary>
    /// <param name="force">Force vector in Newtons.</param>
    public void AddForce(Vector2 force)
    {
        _forces += force;
    }

    /// <summary>
    /// Applies an instantaneous impulse to this body (Δv = J / m).
    /// </summary>
    /// <param name="impulse">Impulse vector in Newton-seconds.</param>
    public void AddImpulse(Vector2 impulse)
    {
        if (Mass <= 0f) return;
        Velocity += impulse / Mass;
    }

    public override void Connect(GameObject gameObject)
    {
        PhysicsWorld.RigidBodies.Add(this);
        base.Connect(gameObject);
    }

    /// <summary>
    /// Is called every frame. Handles physics simulation (Newton's 2nd Law & Kinematics).
    /// </summary>
    /// <param name="deltaTime">Time since last frame in seconds.</param>
    public void Update(double deltaTime)
    {
        var dt = (float)deltaTime;
        if (dt <= 0f || Mass <= 0f) return;

        // 1. Newton's 2nd Law: a = F / m
        Acceleration = _forces / Mass;

        // 2. Kinematic equations (1 meter = 100 pixels):
        // Position: x = x0 + (v0 * dt + 0.5 * a * (dt)^2) * PixelsPerMeter
        GameObject.Position += (Velocity * dt + 0.5f * Acceleration * dt * dt) * PixelsPerMeter;

        // Velocity: v = v0 + a * dt
        Velocity += Acceleration * dt;

        // 3. Reset consumed forces for the next frame
        _forces = Vector2.Zero;
    }

    public override void Destroy()
    {
        PhysicsWorld.RigidBodies.Remove(this);
    }
}