using System.Collections.Generic;
using GameLib.Engine;
using GameLib.Physics;
using GameLib.Utils;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
// ReSharper disable NullCoalescingConditionIsAlwaysNotNullAccordingToAPIContract

namespace BallDrop;

public class LevelEnvironment
{
    private ContentManager _content;

    private GameObject.Template _yellowBoardTemplate3x1;
    private GameObject.Template _sideBorderTemplate;
    private GameObject.Template _topBorderTemplate;
    private GameObject.Template _bounceBallTemplate;
    private GameObject.Template _triangleTemplate;
    private GameObject.Template _transparentBlockTemplate;

    private const int TileSize = 40;
    private const float SpriteScale = 0.5f;
    
    public LevelEnvironment(ContentManager content)
    {
        _content = content;
        CreateTemplates();
    }
    
    public void Build()
    {
        _yellowBoardTemplate3x1.Instantiate(new Vector2(200, 300), MathHelper.ToRadians(35f));
        _yellowBoardTemplate3x1.Instantiate(new Vector2(600, 300), MathHelper.ToRadians(-35f));
        _yellowBoardTemplate3x1.Instantiate(new Vector2(260, 700), MathHelper.ToRadians(-25f));
        _yellowBoardTemplate3x1.Instantiate(new Vector2(540, 700), MathHelper.ToRadians(25f));
        _triangleTemplate.Instantiate(new Vector2(300, 450), 0, 1.5f);
        _triangleTemplate.Instantiate(new Vector2(500, 450), 0, 1.5f);
        _bounceBallTemplate.Instantiate(new Vector2(184, 550));
        _bounceBallTemplate.Instantiate(new Vector2(328, 550));
        _bounceBallTemplate.Instantiate(new Vector2(472, 550));
        _bounceBallTemplate.Instantiate(new Vector2(616, 550));
        _bounceBallTemplate.Instantiate(new Vector2(150, 800));
        _bounceBallTemplate.Instantiate(new Vector2(400, 800));
        _bounceBallTemplate.Instantiate(new Vector2(650, 800));
        _sideBorderTemplate.Instantiate(new Vector2(TileSize/2, 12 * TileSize));
        _sideBorderTemplate.Instantiate(new Vector2(19.5f * TileSize, 12 * TileSize));
        _topBorderTemplate.Instantiate(new Vector2(10f * TileSize, TileSize/2));
        _transparentBlockTemplate.Instantiate(new Vector2(120, 170));
        _transparentBlockTemplate.Instantiate(new Vector2(680, 170));
    }

    private void CreateTemplates()
    {
        var yellowBoardRuleTextures = new ConvexTilemapRuleTextures
        {
            EdgeLeftOneHigh = _content.Load<Texture2D>("Environment/tile_left"),
            EdgeRightOneHigh = _content.Load<Texture2D>("Environment/tile_right"),
            CenterOneHigh = _content.Load<Texture2D>("Environment/tile_center")
        };
        _yellowBoardTemplate3x1 = CreateConvexTileShapeTemplate(3, 1, yellowBoardRuleTextures);
        var borderWallsRuleTextures = new ConvexTilemapRuleTextures()
        {
            Default = _content.Load<Texture2D>("Environment/tile_grey")
        };
        _sideBorderTemplate = CreateConvexTileShapeTemplate(1, 24, borderWallsRuleTextures);
        _topBorderTemplate = CreateConvexTileShapeTemplate(18, 1, borderWallsRuleTextures);
        _bounceBallTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(_content.Load<Texture2D>("Environment/blue_circle")).WithScale(SpriteScale).Build(),
            new BounceBallCollisionEffect(_content.Load<Texture2D>("Environment/yellow_circle")),
            // Todo: Add a circle collider with a radius of 20 and an elasticity of 2f
            new CircleCollider(20f) { Elasticity = 2f },
        ]);
        _triangleTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(_content.Load<Texture2D>("Environment/triangle")).Build(),
            // Todo: Add a Triangle collider with the three points (-60, 37), (60, 37), (0, -37) (relative to the center)
            // Reminder: The y-Axis in MonoGame points down
            new TriangleCollider(
            new System.Numerics.Vector2(-60, 37),
            new System.Numerics.Vector2(60, 37),
            new System.Numerics.Vector2(0, -37)),
        ]);
        _transparentBlockTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(_content.Load<Texture2D>("Environment/yellow_square")).WithScale(1.5f).WithColor(new Color(1, 1, 1, 0.2f)).Build(),
            // Todo: Add a Box collider with width and height of 120, this collider should not collide with layer 2
            new BoxCollider(120f, 120f) { CollisionMask = 0b1111_1101 },
        ]);
    }

    private GameObject.Template CreateConvexTileShapeTemplate(int width, int height,
        ConvexTilemapRuleTextures ruleTextures)
    {
        var components = new List<Component>();
        var dimensions = new Vector2Int(width, height);
        var bottomLeft = new Vector2(
            width % 2 != 0 ? -width / 2 * TileSize : (-width / 2 + 0.5f) * TileSize,
            height % 2 != 0 ? height / 2 * TileSize : (height / 2 - 0.5f) * TileSize
        );
        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                var texture = ruleTextures.GetTextureFromPositionAndDimensions(new Vector2Int(x, y), dimensions);
                var offset = bottomLeft + new Vector2(x * TileSize, -y * TileSize);
                components.Add(new SpriteRenderer.Builder(texture).WithCenterOffset(offset).WithScale(SpriteScale)
                    .Build());
            }
        }

        var colliderHeight = TileSize * height - 1;
        var colliderWidth = TileSize * width - 1;
        // Todo: Create a boxCollider and add it to the list "components"
        components.Add(new BoxCollider(colliderWidth, colliderHeight));
        return new GameObject.Template(components);
    }
}