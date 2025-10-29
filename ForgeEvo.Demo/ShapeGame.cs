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
    private Rectangle _rectangle = null!;
    private Triangle[] _triangles = [];

    protected override void Initialize()
    {
        _circles =
        [
            new(new(Padding + Radius, Display.Size.Height / 2F), Radius, Color.White, Circle.MinSegments, 5),
            new(new((Padding + Radius) * 2 + Radius, Display.Size.Height / 2F), Radius, Color.PureRed, 8, 4),
            new(new((Padding + Radius) * 3 + Radius * 2, Display.Size.Height / 2F), Radius, Color.PureGreen, layer: 3),
            new(
                new((Padding + Radius) * 4 + Radius * 3, Display.Size.Height / 2F), Radius, Color.PureBlue,
                Circle.MaxSegments, 2
            )
        ];

        _rectangle = new(new(25, 25), new Vector2D(Display.Size.Width - 50, Display.Size.Height - 50),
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
            .Subscribe(() => _rectangle.Geometry.Size = new(Display.Size.Width - 50, Display.Size.Height - 50));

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
            foreach (Circle circle in _circles)
                circle.Geometry.Radius += 200 * deltaTime;

        else if (InputHandler.IsKeyDown(Key.Down))
            foreach (Circle circle in _circles)
                circle.Geometry.Radius -= 200 * deltaTime;

        if (InputHandler.IsKeyDown(Key.Right))
        {
            _rectangle.Geometry.Rotation += 50 * deltaTime;

            foreach (Triangle triangle in _triangles)
                triangle.Geometry.Rotation += 50 * deltaTime;
        }

        else if (InputHandler.IsKeyDown(Key.Left))
        {
            _rectangle.Geometry.Rotation -= 50 * deltaTime;

            foreach (Triangle triangle in _triangles)
                triangle.Geometry.Rotation -= 50 * deltaTime;
        }

        else if (InputHandler.IsKeyPressed(Key.Space))
        {
            _rectangle.Geometry.Rotation = 0;

            foreach (Triangle triangle in _triangles)
                triangle.Geometry.Rotation = 0;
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