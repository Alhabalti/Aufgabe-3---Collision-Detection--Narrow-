using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

/// <summary>
/// The Core of the Physics Engine. Handles Collisions and updates RigidBodies every frame.
/// </summary>
public class PhysicsWorld()
{
    public static readonly List<Collider> ActiveColliders = [];
    public static readonly List<RigidBody> RigidBodies = [];
    public static Vector2 Gravity { get; set; } = new(0f, 9.81f);
    
    /// <summary>
    /// Is called every frame. Is supposed to handle all the physics simulation.
    /// </summary>
    /// <param name="deltaTime"> Time since last frame.</param>
    public void Update(double deltaTime)
    {
        foreach (var body in RigidBodies)
        {
            body.AddForce(Gravity * body.Mass);
            body.Update(deltaTime);
        }

        // فحص الأزواج المرشحة بالـ Narrow Phase ثم حل التصادم الحقيقي فقط
        foreach (var (first, second) in CollisionDetection.SortAndSweep(ActiveColliders))
        {
            var contact = CollisionDetection.CheckCollision(first, second);
            if (contact.HasValue)
            CollisionSolver.Resolve(contact.Value);
            // CollisionSolver.Resolve(first, second);
        }
    }
}
