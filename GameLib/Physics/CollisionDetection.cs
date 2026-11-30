using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace GameLib.Physics;

public readonly record struct Contact(Collider Incident, Collider Reference, Vector2 Normal, float Depth);

/// <summary>
/// Detects Collisions amongst a set of Colliders
/// </summary>
public static class CollisionDetection
{
    public static Contact? CheckCollision(Collider first, Collider second)
    {
        return (first, second) switch
        {
            (CircleCollider circleA, CircleCollider circleB) => CheckCircleToCircle(circleA, circleB),
            (PolygonCollider polyA, PolygonCollider polyB) => CheckPolygonToPolygon(polyA, polyB),
            (CircleCollider circle, PolygonCollider polygon) => CheckCircleToPolygon(circle, polygon),
            (PolygonCollider polygon, CircleCollider circle) => CheckCircleToPolygon(circle, polygon),
            _ => null
        };
    }

    private static Contact? CheckCircleToCircle(CircleCollider circleA, CircleCollider circleB)
    {
        var diff = circleB.GameObject.Position - circleA.GameObject.Position;
        var distance = diff.Length();
        var radiusA = circleA.Radius * MathF.Abs(circleA.GameObject.Scale);
        var radiusB = circleB.Radius * MathF.Abs(circleB.GameObject.Scale);
        var radiusSum = radiusA + radiusB;

        if (distance >= radiusSum)
            return null;

        var normal = distance > 0f ? diff / distance : Vector2.UnitY; // Normalize
        var depth = radiusSum - distance;
        return new Contact(circleB, circleA, normal, depth);
    }

    private static Contact? CheckPolygonToPolygon(PolygonCollider polyA, PolygonCollider polyB)
    {
        return null;
    }

    private static Contact? CheckCircleToPolygon(CircleCollider circle, PolygonCollider polygon)
    {
        return null;
    }
    public static void DetectCollisions(List<Collider> colliders)
    {
        for (var i = 0; i < colliders.Count; i++)
        {
            for (var j = i + 1; j < colliders.Count; j++)
            {
                var col1 = colliders[i];
                var col2 = colliders[j];

                if (col1 is CircleCollider circle1 && col2 is CircleCollider circle2)
                {
                    // ||p1 - p2|| <= r1 + r2
                    var distance = Vector2.Distance(circle1.GameObject.Position, circle2.GameObject.Position);
                    var radiusSum = circle1.Radius + circle2.Radius;

                    if (distance <= radiusSum)
                    {
                        circle1.TriggerCollisionWith(circle2);
                        circle2.TriggerCollisionWith(circle1);
                    }
                }
            }
        }
    }

    public static List<(Collider First, Collider Second)> SortAndSweep(IEnumerable<Collider> colliders)
    {
        var sorted = colliders
            .Select(collider => (Collider: collider, Bounds: collider.GetAABB()))
            .OrderBy(entry => entry.Bounds.MinX)
            .ToArray();

        var pairs = new List<(Collider First, Collider Second)>();
        for (var i = 0; i < sorted.Length; i++)
        {
            var first = sorted[i];
            for (var j = i + 1; j < sorted.Length; j++)
            {
                var second = sorted[j];
                if (second.Bounds.MinX > first.Bounds.MaxX)
                    break;
                
                if (!first.Collider.CanCollideWith(second.Collider))
                    continue;

                if (first.Bounds.MinY <= second.Bounds.MaxY && second.Bounds.MinY <= first.Bounds.MaxY)
                    pairs.Add((first.Collider, second.Collider));
            }
        }

        return pairs;
    }

    /// <summary>
    /// Returns the normal of the collision point of two colliding AABBs. Check beforehand that the boxes actually
    /// collide. If they don't an exception will be thrown.
    /// </summary>
    /// <param name="incMin">Minimum coordinates of the incident collider's AABB.</param>
    /// <param name="refMin">Minimum coordinates of the reference collider's AABB.</param>
    /// <param name="incMax">Maximum coordinates of the incident collider's AABB.</param>
    /// <param name="refMax">Maximum coordinates of the reference collider's AABB.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static Vector2 GetAABBContactNormal(Vector2 incMin, Vector2 refMin, Vector2 incMax, Vector2 refMax)
    {
        if (incMin.X > incMax.X) throw new ArgumentException("incMin.X must be smaller than incMax.X");
        if (refMin.X > refMax.X) throw new ArgumentException("refMin.X must be smaller than refMax.X");
        if (incMin.Y > incMax.Y) throw new ArgumentException("incMin.Y must be smaller than incMax.Y");
        if (refMin.Y > refMax.Y) throw new ArgumentException("refMin.Y must be smaller than refMax.Y");

        var x = GetAxisSeparation(incMin.X, incMax.X, refMin.X, refMax.X);
        var y = GetAxisSeparation(incMin.Y, incMax.Y, refMin.Y, refMax.Y);

        return x.Distance < y.Distance
            ? new Vector2(x.Direction, 0)
            : new Vector2(0, y.Direction);
    }

    private static (float Distance, float Direction) GetAxisSeparation(
        float incidentMin, float incidentMax, float referenceMin, float referenceMax)
    {
        var negativeDistance = incidentMax - referenceMin;
        var positiveDistance = referenceMax - incidentMin;
        if (negativeDistance < 0 || positiveDistance < 0)
            throw new ArgumentException("The AABBs must overlap or touch.");

        return negativeDistance <= positiveDistance
            ? (negativeDistance, -1f)
            : (positiveDistance, 1f);
    }
}