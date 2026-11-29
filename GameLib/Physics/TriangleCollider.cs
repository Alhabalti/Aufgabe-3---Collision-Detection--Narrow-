using System.Collections.Generic;
using System.Numerics;

namespace GameLib.Physics;
    
public class TriangleCollider(Vector2 p1 , Vector2 p2 , Vector2 p3) : PolygonCollider 
{    
    public override List<Vector2> GetCorners()
    { 
    var position = GameObject.Position;
    var scale = GameObject.Scale;
    var transform = Matrix3x2.CreateRotation(GameObject.Rotation);
    transform.Translation = new Vector2(position.X, position.Y);
    
    return
    
    [Vector2.Transform(p1 * scale, transform),
    Vector2.Transform(p2 * scale, transform),
    Vector2.Transform(p3 * scale, transform),];
  }
}
