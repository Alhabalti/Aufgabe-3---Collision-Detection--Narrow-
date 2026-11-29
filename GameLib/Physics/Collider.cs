using System;
using GameLib.Engine;

namespace GameLib.Physics;

/// <summary>
/// Abstract Components that represents the form of a GameObject.
/// Handles Collisions.
/// </summary>
public abstract class Collider : Component
{
    public RigidBody RigidBody { get; private set; }
    public float Elasticity = 1f;
    public Action<Collider> Collided;
    public byte CollisionLayer  = 0b0000_0001;
    public byte CollisionMask = 0b1111_1111; 
    

    public abstract (float MinX, float MinY, float MaxX, float MaxY) GetAABB();
    
    public void TriggerCollisionWith(Collider other) => Collided?.Invoke(other);
    public bool CanCollideWith(Collider other)
        {
        return (CollisionLayer & other.CollisionMask) != 0
            && (other.CollisionLayer & CollisionMask) != 0;
    }
    
    public override void Connect(GameObject gameObject)
    {
        base.Connect(gameObject);
        RigidBody = GameObject.GetComponent<RigidBody>();
        PhysicsWorld.ActiveColliders.Add(this);
    }

    public override void Destroy()
    {
        PhysicsWorld.ActiveColliders.Remove(this);
    }
}
