using System.Collections.Generic;
using System.Numerics;

namespace GameLib.Physics;

public readonly record struct Edge(Vector2 Start, Vector2 End, Vector2 Normal);

public abstract class PolygonCollider : Collider
{
    public abstract List<Vector2> GetCorners();

    public List<Edge> GetEdges() 
    {
        var corners = GetCorners();
        var edges = new List<Edge>();

        // Center 
        var center = Vector2.Zero;
        foreach (var corner in corners)
        {
            center += corner;
        }
        center /= corners.Count;

        for (var i = 0; i < corners.Count; i++)
        {
            var start = corners[i];
            var end = corners[(i + 1) % corners.Count];
            var edgeVector = end - start;
            var normal = Vector2.Normalize(new Vector2(edgeVector.Y, -edgeVector.X));

            if (Vector2.Dot(normal, start - center) < 0f)
            {
                normal = -normal;
            }

            edges.Add(new Edge(start, end, normal));
        }

        return edges;
    }

    public override (float MinX, float MinY, float MaxX, float MaxY) GetAABB()
    {
        var corners = GetCorners();
        var min = corners[0];
        var max = corners[0];

        for (var i = 1; i < corners.Count; i++)
        {
            min = Vector2.Min(min, corners[i]);
            max = Vector2.Max(max, corners[i]);
        }

        return (min.X, min.Y, max.X, max.Y);
    }
}