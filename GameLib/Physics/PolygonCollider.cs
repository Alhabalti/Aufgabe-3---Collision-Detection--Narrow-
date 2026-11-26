using System.Collections.Generic;
using System.Numerics;

namespace GameLib.Physics;

public abstract class PolygonCollider : Collider
{
    public abstract List<Vector2> GetCorners();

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