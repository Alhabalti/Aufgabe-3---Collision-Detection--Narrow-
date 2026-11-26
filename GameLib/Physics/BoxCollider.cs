using System.Collections.Generic;
using System.Numerics;

namespace GameLib.Physics;

public class BoxCollider(float width, float height) : PolygonCollider
{
    public float Width { get; } = width;
    public float Height { get; } = height;

    public override List<Vector2> GetCorners()
    {
        var position = GameObject.Position;
        var halfWidth = Width * GameObject.Scale / 2f;
        var halfHeight = Height * GameObject.Scale / 2f;
        var transform = Matrix3x2.CreateRotation(GameObject.Rotation);
        transform.Translation = new Vector2(position.X, position.Y);

        return
        [
            Vector2.Transform(new Vector2(-halfWidth, -halfHeight), transform),
            Vector2.Transform(new Vector2(halfWidth, -halfHeight), transform),
            Vector2.Transform(new Vector2(halfWidth, halfHeight), transform),
            Vector2.Transform(new Vector2(-halfWidth, halfHeight), transform)
        ];
    }
}
