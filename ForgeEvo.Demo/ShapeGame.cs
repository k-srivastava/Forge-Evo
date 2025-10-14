using ForgeEvo.Core.Engine;
using ForgeEvo.Core.Graphics;
using ForgeEvo.Core.Math;

namespace ForgeEvo.Demo;

public class ShapeGame() : Game(title: "Shape Demo")
{
    private const int Radius = 200;
    private const int Padding = 25;
    private const float Delta = 45;

    private readonly Color _background = new(100, 149, 237);
    private Circle[] _circles = [];
    private Rectangle _rectangle;
    private Triangle[] _triangles = [];

    protected override void Initialize()
    {
        _circles =
        [
            new(
                new(Padding + Radius, Display.Size.Height / 2F), Radius, Color.White.WithAlpha(100), Circle.MinSegments
            ),
            new(
                new((Padding + Radius) * 2 + Radius, Display.Size.Height / 2F), Radius, Color.PureRed.WithAlpha(100), 8
            ),
            new(
                new((Padding + Radius) * 3 + Radius * 2, Display.Size.Height / 2F), Radius,
                Color.PureGreen.WithAlpha(100)
            ),
            new(
                new((Padding + Radius) * 4 + Radius * 3, Display.Size.Height / 2F), Radius,
                Color.PureBlue.WithAlpha(100), Circle.MaxSegments
            )
        ];

        _rectangle = new(new(25, 25), new(Display.Size.Width - 50, Display.Size.Height - 50),
            Color.White.WithAlpha(100));

        _triangles =
        [
            new(Vector2D.Zero, new(Delta, Delta), Color.PureRed.WithAlpha(100)),

            new(
                new(Display.Size.Width - Delta, 0),
                new(Display.Size.Width, 0),
                new(Display.Size.Width, Delta),
                Color.PureGreen.WithAlpha(100)
            ),

            new(
                new(Display.Size.Width, Display.Size.Height - Delta),
                (Vector2D)Display.Size,
                new(Display.Size.Width - Delta, Display.Size.Height),
                Color.PureBlue.WithAlpha(100)
            ),

            new(
                new(0, Display.Size.Height - Delta),
                new(0, Display.Size.Height),
                new(Delta, Display.Size.Height),
                Color.Black.WithAlpha(100)
            )
        ];

        EventBus
            .GetByName(InternalEvent.DisplayResized.ToName())
            .Subscribe(() => _rectangle.Size = new(Display.Size.Width - 50, Display.Size.Height - 50));

        EventBus
            .GetByName(InternalEvent.DisplayResized.ToName())
            .Subscribe(() => _triangles =
            [
                new(Vector2D.Zero, new(Delta, Delta), Color.PureRed.WithAlpha(100)),

                new(
                    new(Display.Size.Width - Delta, 0),
                    new(Display.Size.Width, 0),
                    new(Display.Size.Width, Delta),
                    Color.PureGreen.WithAlpha(100)
                ),

                new(
                    new(Display.Size.Width, Display.Size.Height - Delta),
                    (Vector2D)Display.Size,
                    new(Display.Size.Width - Delta, Display.Size.Height),
                    Color.PureBlue.WithAlpha(100)
                ),

                new(
                    new(0, Display.Size.Height - Delta),
                    new(0, Display.Size.Height),
                    new(Delta, Display.Size.Height),
                    Color.Black.WithAlpha(100)
                )
            ]);
    }

    protected override void Update(float deltaTime)
    {
        if (InputHandler.IsKeyPressed(Key.Escape))
        {
            Console.WriteLine("Escape pressed, quitting...");
            Environment.Exit(0);
        }

        if (InputHandler.IsKeyDown(Key.Up))
            for (var i = 0; i < _circles.Length; i++)
                _circles[i].Radius += 200 * deltaTime;

        else if (InputHandler.IsKeyDown(Key.Down))
            for (var i = 0; i < _circles.Length; i++)
                _circles[i].Radius -= 200 * deltaTime;

        if (InputHandler.IsKeyDown(Key.Right))
        {
            _rectangle.Rotation += 50 * deltaTime;

            for (var i = 0; i < _triangles.Length; i++)
                _triangles[i].Rotation += 50 * deltaTime;
        }

        else if (InputHandler.IsKeyDown(Key.Left))
        {
            _rectangle.Rotation -= 50 * deltaTime;

            for (var i = 0; i < _triangles.Length; i++)
                _triangles[i].Rotation -= 50 * deltaTime;
        }

        else if (InputHandler.IsKeyPressed(Key.Space))
        {
            _rectangle.Rotation = 0;

            for (var i = 0; i < _triangles.Length; i++)
                _triangles[i].Rotation = 0;
        }
    }

    protected override void Render()
    {
        foreach (Circle circle in _circles)
            circle.Enqueue();

        _rectangle.Enqueue();

        foreach (Triangle triangle in _triangles)
            triangle.Enqueue();

        Display.Render(_background);
    }
}