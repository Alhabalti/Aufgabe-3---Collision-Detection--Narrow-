using System;

namespace GameLib.Physics;

/// <summary>
/// Represents a circular collision shape defined by its radius.
/// Inherits from Collider, providing references to GameObject and its position.
/// </summary>
public class CircleCollider : Collider
{
    public float Radius { get; set; }

    public CircleCollider(float radius)
    {
        Radius = radius;
    }

    public CircleCollider() : this(1f)
    {
    }

    public override (float MinX, float MinY, float MaxX, float MaxY) GetAABB()
    {
        var center = GameObject.Position;
        var radius = Radius * MathF.Abs(GameObject.Scale);
        return (center.X - radius, center.Y - radius, center.X + radius, center.Y + radius);
    }
}
