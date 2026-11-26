using System;
using GameLib.Engine;
using Microsoft.Xna.Framework;

namespace BallDrop;

public class SquareDropper(GameObject.Template squareTemplate) : UpdateComponent
{
    private float _nextDropDelay;
    private MathHelper.Random _randomNumberGenerator;
    
    private const float DropInterval = 0.8f;
    private const int DropHeight = 70;
    private const int SpawnStartX = 100;
    private const int SpawnEndX = 700;
    private const int SpawnFreeCenterWidth = 200;
    private const int SpawnCenter = 400;

    public override void Connect(GameObject gameObject)
    {
        base.Connect(gameObject);
        _randomNumberGenerator = new MathHelper.Random((ulong)DateTime.Now.Millisecond);
    }

    public override void Update(double deltaTime)
    {
        _nextDropDelay -= (float)deltaTime;
        if (_nextDropDelay <= 0)
        {
            _nextDropDelay += DropInterval;
            DropSquare();
        }
    }

    private void DropSquare()
    {
        var randomRange = SpawnEndX - SpawnFreeCenterWidth;
        var spawnX = _randomNumberGenerator.Next(SpawnStartX, randomRange);
        if (spawnX > SpawnCenter - SpawnFreeCenterWidth * 0.5f)
            spawnX = SpawnCenter + SpawnFreeCenterWidth;

        var randomDegrees = _randomNumberGenerator.Next(0, 360);
        squareTemplate.Instantiate(new Vector2(spawnX, DropHeight), MathHelper.ToRadians(randomDegrees));
    }
}