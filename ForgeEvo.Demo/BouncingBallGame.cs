using ForgeEvo.Core.Engine;
using ForgeEvo.Core.Graphics;
using ForgeEvo.Core.Math;

namespace ForgeEvo.Demo;

internal class Ball(
    in Vector2D position,
    in Vector2D velocity,
    in float radius,
    in Color color,
    Vector2D gravity,
    float bounceDecay = 0.9F
)
{
    private readonly Circle _circle = new(position, radius, color, Circle.MaxSegments);
    private readonly Vector2D _maxVelocity = Vector2D.One * 5000F;
    private Vector2D _velocity = velocity;

    public void Update(float deltaTime)
    {
        _velocity += gravity * deltaTime;
        _circle.Geometry.Center += _velocity * deltaTime;

        Bounce();

        _velocity = VectorMath.Clamp(_velocity, -_maxVelocity, _maxVelocity);
    }

    private void Bounce()
    {
        Size2D displaySize = Display.Instance.Size;

        if (_circle.Geometry.Center.X - _circle.Geometry.Radius <= 0)
        {
            _circle.Geometry.Center = new(_circle.Geometry.Radius, _circle.Geometry.Center.Y);
            _velocity = _velocity.ReflectTo(Vector2D.Right) * bounceDecay;
        }

        else if (_circle.Geometry.Center.X + _circle.Geometry.Radius >= displaySize.Width)
        {
            _circle.Geometry.Center = new(displaySize.Width - _circle.Geometry.Radius, _circle.Geometry.Center.Y);
            _velocity = _velocity.ReflectTo(Vector2D.Left) * bounceDecay;
        }

        if (_circle.Geometry.Center.Y - _circle.Geometry.Radius <= 0)
        {
            _circle.Geometry.Center = new(_circle.Geometry.Center.X, _circle.Geometry.Radius);
            _velocity = _velocity.ReflectTo(Vector2D.Up) * bounceDecay;
        }

        else if (_circle.Geometry.Center.Y + _circle.Geometry.Radius >= displaySize.Height)
        {
            _circle.Geometry.Center = new(_circle.Geometry.Center.X, displaySize.Height - _circle.Geometry.Radius);
            _velocity = _velocity.ReflectTo(Vector2D.Down) * bounceDecay;
        }
    }

    public void Render()
    {
        _circle.Enqueue();
    }
}

public class BouncingBallGame() : Game(title: "Bouncing Ball Demo")
{
    private Ball _ball = null!;

    protected override void Initialize()
    {
        Random random = new(DateTime.Now.Millisecond);

        _ball = new(
            new(Display.Size.Width / 2, Display.Size.Height / 2),
            new((float)random.NextDouble() * 500, (float)random.NextDouble() * 500),
            50, Color.PureRed.WithAlpha(200),
            Vector2D.Down * 980, 1.005F
        );
    }

    protected override void Update(float deltaTime)
    {
        if (InputHandler.IsKeyPressed(Key.Escape))
        {
            Console.WriteLine("Escape pressed, quitting...");
            Environment.Exit(0);
        }

        _ball.Update(deltaTime);
    }

    protected override void Render()
    {
        _ball.Render();

        Display.Render(Color.Black);
    }
}