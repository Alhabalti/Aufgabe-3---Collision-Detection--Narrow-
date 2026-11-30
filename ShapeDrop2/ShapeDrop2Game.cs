using GameLib.Engine;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using GameLib.Physics;

namespace BallDrop;

public class ShapeDrop2Game() : Core("ShapeDrop2", 800, 960)
{
    protected override void Initialize()
    {
        base.Initialize();
        var levelEnvironment = new LevelEnvironment(Content);
        levelEnvironment.Build();
        
        CreateBallCannon();
        CreateSquareDropper();
        
        ClearColor = new Color(225, 232, 240);
    }

    private void CreateBallCannon()
    {
        var ballTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Sprites/red_circle")).WithScale(0.5f).Build(),
            new SelfDestroyWhenOffScreen(),
            // Todo: Add a rigidbody with the weight of 5
           new RigidBody(5f),
            // Todo: Add a circle collider with the radius of 20
            new CircleCollider(20f),
        ]);
        var ballCannonTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("UI/arrow")).WithCenterOffset(new Vector2(0, 30)).Build(),
            new BallCannonController(ballTemplate)
        ]);
        ballCannonTemplate.Instantiate(new Vector2(400, 65));
    }

    private void CreateSquareDropper()
    {
        var squareTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Sprites/red_square")).WithScale(0.6f).Build(),
            new SelfDestroyWhenOffScreen(),
            // Todo: Add a rigidbody with the mass of 9
            new RigidBody(9f),
            // Todo: Add a Box collider with width and height of 48 and the collision layer 2
            new BoxCollider(48f, 48f) { CollisionLayer = 0b0000_0010 },
        ]);
        var squareDropperTemplate = new GameObject.Template([
            new SquareDropper(squareTemplate)
        ]);
        squareDropperTemplate.Instantiate(Vector2.Zero);
    }
}