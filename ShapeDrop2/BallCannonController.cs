using System;
using GameLib.Engine;
using GameLib.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace BallDrop;

public class BallCannonController(GameObject.Template ballTemplate) : Controller
{
    private float _currentRotationAngle;
    private bool _pressedSpaceLastFrame;
    private bool _isLoaded = true;
    private float _inputStrength;
    private SpriteRenderer _arrowRenderer;
    private float _reloadTimer = -1f;
    
    private const float MaxRotation = 75f;
    private const float RotationSpeed = 5f;
    private const float ShootStrengthIncreasePerFrame = 0.01f;

    public override void Connect(GameObject gameObject)
    {
        base.Connect(gameObject);
        _arrowRenderer = GameObject.GetComponent<SpriteRenderer>();
    }

    public override void HandleInput(KeyboardState state, MouseState _)
    {
        if (state.IsKeyDown(Keys.Left))
        {
            _currentRotationAngle += RotationSpeed;
        }
        else if (state.IsKeyDown(Keys.Right))
        {
            _currentRotationAngle -= RotationSpeed;
        }
        _currentRotationAngle = Math.Clamp(_currentRotationAngle, -MaxRotation, MaxRotation);
        GameObject.Rotation = MathHelper.ToRadians(_currentRotationAngle);

        if (_pressedSpaceLastFrame)
        {
            if (state.IsKeyDown(Keys.Space))
            {
                _inputStrength = Math.Min(_inputStrength + ShootStrengthIncreasePerFrame, 1.0f);
                _arrowRenderer.Color = Color.Lerp(Color.White, Color.Red, _inputStrength);
            }
            else
            {
                var projectile = ballTemplate.Instantiate(GameObject.Position);
                ShootObject(projectile);
                _arrowRenderer.Color = Color.White;
                _inputStrength = 0;
            }
        }
        _pressedSpaceLastFrame = state.IsKeyDown(Keys.Space);
    }

    private void ShootObject(GameObject obj)
    {
        var shootDirection = new Vector2(0, 1);
        shootDirection.Rotate(GameObject.Rotation);
        var shootMagnitude = MathHelper.Lerp(20, 100, _inputStrength);
        var rigidBody = obj.GetComponent<RigidBody>(); 
        // Todo: Add an impulse to the rigidBody in shootDirection with the shootMagnitude
        rigidBody.AddImpulse(shootDirection * shootMagnitude);
    }
}