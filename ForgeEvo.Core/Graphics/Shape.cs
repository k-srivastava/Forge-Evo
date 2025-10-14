using ForgeEvo.Core.Engine;
using ForgeEvo.Core.Math;

namespace ForgeEvo.Core.Graphics;

/// <summary>
///     Default interface for a shape.
/// </summary>
public interface IShape : IRenderable
{
    /// <summary>
    ///     Center of the shape's bounding box.
    /// </summary>
    Vector2D Center { get; set; }

    /// <summary>
    ///     Top-left of the shape's bounding box.
    /// </summary>
    Vector2D TopLeft { get; set; }

    /// <summary>
    ///     Size of the shape's bounding box.
    /// </summary>
    Size2D Size { get; set; }
}

/// <summary>
///     Circle shape.
/// </summary>
public struct Circle : IShape
{
    /// <summary>
    ///     Minimum number of segments used to render the circle.
    /// </summary>
    public const uint MinSegments = 3;

    /// <summary>
    ///     Maximum number of segments used to render the circle.
    /// </summary>
    public const uint MaxSegments = 64;

    /// <summary>
    ///     Center of the circle.
    /// </summary>
    private Vector2D _center;

    /// <summary>
    ///     Size of the circle.
    /// </summary>
    /// <remarks>
    ///     Equivalent to a size with diameter as width and height.
    /// </remarks>
    private Size2D _size;

    /// <summary>
    ///     Radius of the circle.
    /// </summary>
    public float Radius;

    /// <summary>
    ///     Color of the circle.
    /// </summary>
    public Color Color;

    /// <summary>
    ///     Number of segments in the circle.
    /// </summary>
    public readonly uint Segments;

    /// <summary>
    ///     Create a new circle.
    /// </summary>
    /// <param name="center">Center of the circle.</param>
    /// <param name="radius">Radius of the circle.</param>
    /// <param name="color">Color of the circle.</param>
    /// <param name="segments">Number of segments in the circle.</param>
    public Circle(Vector2D center, float radius, Color color, uint segments = 32)
    {
        _center = center;
        Radius = radius;
        Color = color;
        Segments = System.Math.Clamp(segments, MinSegments, MaxSegments);

        var diameter = (uint)(radius * 2);
        _size = new(diameter, diameter);
    }

    public Vector2D TopLeft
    {
        get => new(_center.X - Radius, _center.Y - Radius);
        set => _center = new(value.X + Radius, value.Y + Radius);
    }

    public Vector2D Center
    {
        get => _center;
        set => _center = value;
    }

    public Size2D Size
    {
        get => _size;
        set
        {
            _size = value;
            Radius = value.Width / 2F;
        }
    }

    public void Enqueue()
    {
        if (!Display.Instance.Renderer.TryEnqueue(this))
            throw new InvalidOperationException("Master renderer does not have a circle renderer.");
    }
}

/// <summary>
///     Rectangle shape.
/// </summary>
public struct Rectangle : IShape
{
    /// <summary>
    ///     Top-left of the rectangle.
    /// </summary>
    private Vector2D _topLeft;

    /// <summary>
    ///     Size of the rectangle.
    /// </summary>
    private Size2D _size;

    /// <summary>
    ///     Color of the rectangle.
    /// </summary>
    public Color Color;

    /// <summary>
    ///     Rotation of the rectangle.
    /// </summary>
    public float Rotation;

    /// <summary>
    ///     Create a new rectangle.
    /// </summary>
    /// <param name="topLeft">Top-left of the rectangle.</param>
    /// <param name="size">Size of the rectangle.</param>
    /// <param name="color">Color of the rectangle.</param>
    /// <param name="rotation">Rotation of the rectangle.</param>
    public Rectangle(Vector2D topLeft, Size2D size, Color color, float rotation = 0F)
    {
        _topLeft = topLeft;
        _size = size;
        Color = color;
        Rotation = rotation;
    }

    /// <summary>
    ///     Create a new rectangle.
    /// </summary>
    /// <param name="topLeft">Top-left of the rectangle.</param>
    /// <param name="bottomRight">Bottom-right of the rectangle.</param>
    /// <param name="color">Color of the rectangle.</param>
    public Rectangle(Vector2D topLeft, Vector2D bottomRight, Color color)
    {
        _topLeft = topLeft;
        _size = new(bottomRight.X - topLeft.X, bottomRight.Y - topLeft.Y);
        Color = color;
        Rotation = 0F;
    }

    public Vector2D TopLeft
    {
        get => _topLeft;
        set => _topLeft = value;
    }

    public Vector2D Center
    {
        get => new(_topLeft.X + _size.Width / 2F, _topLeft.Y + _size.Height / 2F);
        set => _topLeft = new(value.X - _size.Width / 2F, value.Y - _size.Height / 2F);
    }

    public Size2D Size
    {
        get => _size;
        set => _size = value;
    }

    /// <summary>
    ///     Axis-aligned bounding box (AABB) of the retangle represented as a pair of minimum and maximum points.
    /// </summary>
    public (Vector2D min, Vector2D max) BoundingBox
    {
        get
        {
            Vector2D[] corners = Corners;
            Vector2D min = corners[0], max = corners[0];

            foreach (Vector2D corner in corners)
            {
                min = VectorMath.Min(min, corner);
                max = VectorMath.Max(max, corner);
            }

            return (min, max);
        }
    }

    /// <summary>
    ///     Four corners of the rectangle.
    /// </summary>
    public Vector2D[] Corners
    {
        get
        {
            if (Rotation == 0)
                return
                [
                    TopLeft, new(TopLeft.X + _size.Width, TopLeft.Y),
                    new(TopLeft.X + _size.Width, TopLeft.Y + _size.Height), new(TopLeft.X, TopLeft.Y + _size.Height)
                ];

            Size2D halfSize = _size / 2F;
            Vector2D[] local =
            [
                new(-halfSize.Width, -halfSize.Height),
                new(halfSize.Width, -halfSize.Height),
                new(halfSize.Width, halfSize.Height),
                new(-halfSize.Width, halfSize.Height)
            ];

            Vector2D center = Center;

            float cos = MathF.Cos(Rotation * MathF.PI / 180F);
            float sin = MathF.Sin(Rotation * MathF.PI / 180F);

            var world = new Vector2D[4];
            for (var i = 0; i < 4; i++)
            {
                world[i] = center + new Vector2D(
                    cos * local[i].X - sin * local[i].Y,
                    sin * local[i].X + cos * local[i].Y
                );
            }

            return world;
        }
    }

    public void Enqueue()
    {
        if (!Display.Instance.Renderer.TryEnqueue(this))
            throw new InvalidOperationException("Master renderer does not have a rectangle renderer.");
    }
}