using System.Runtime.CompilerServices;
using ForgeEvo.Core.Engine;
using ForgeEvo.Core.Math;

namespace ForgeEvo.Core.Graphics;

/// <summary>
///     Default interface for a shape.
/// </summary>
public interface IShape : IRenderable
{
    /// <summary>
    ///     Top-left of the shape's bounding box.
    /// </summary>
    Vector2D TopLeft { get; set; }

    /// <summary>
    ///     Center of the shape's bounding box.
    /// </summary>
    Vector2D Center { get; set; }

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

            float angle = Rotation * MathF.PI / 180F;
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);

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

/// <summary>
///     Triangle shape.
/// </summary>
public struct Triangle : IShape
{
    /// <summary>
    ///     First corner of the triangle.
    /// </summary>
    private Vector2D _corner1;

    /// <summary>
    ///     Second corner of the triangle.
    /// </summary>
    private Vector2D _corner2;

    /// <summary>
    ///     Third corner of the triangle.
    /// </summary>
    private Vector2D _corner3;

    /// <summary>
    ///     Color of the triangle.
    /// </summary>
    public Color Color;

    /// <summary>
    ///     Rotation of the triangle.
    /// </summary>
    public float Rotation;

    /// <summary>
    ///     Create a new triangle.
    /// </summary>
    /// <param name="corner1">First corner of the triangle.</param>
    /// <param name="corner2">Second corner of the triangle.</param>
    /// <param name="corner3">Third corner of the triangle.</param>
    /// <param name="color">Color of the triangle.</param>
    /// <param name="rotation">Rotation of the triangle.</param>
    public Triangle(Vector2D corner1, Vector2D corner2, Vector2D corner3, Color color, float rotation = 0F)
    {
        _corner1 = corner1;
        _corner2 = corner2;
        _corner3 = corner3;
        Color = color;
        Rotation = rotation;
    }

    /// <summary>
    ///     Create a new triangle.
    /// </summary>
    /// <param name="topLeft">Top-left corner of the triangle.</param>
    /// <param name="size">Size of the triangle used to position the other two corners.</param>
    /// <param name="color">Color of the triangle.</param>
    /// <param name="rotation">Rotation of the triangle.</param>
    public Triangle(Vector2D topLeft, Size2D size, Color color, float rotation = 0F)
    {
        _corner1 = topLeft;
        _corner2 = new(topLeft.X + size.Width, topLeft.Y);
        _corner3 = new(topLeft.X, topLeft.Y + size.Height);
        Color = color;
        Rotation = rotation;
    }

    public Vector2D TopLeft
    {
        get => VectorMath.Min(VectorMath.Min(_corner1, _corner2), _corner3);
        set
        {
            Vector2D delta = value - TopLeft;

            _corner1 += delta;
            _corner2 += delta;
            _corner3 += delta;
        }
    }

    public Vector2D Center
    {
        get => new((_corner1.X + _corner2.X + _corner3.X) / 3F, (_corner1.Y + _corner2.Y + _corner3.Y) / 3F);
        set
        {
            Vector2D delta = value - Center;

            _corner1 += delta;
            _corner2 += delta;
            _corner3 += delta;
        }
    }

    public Size2D Size
    {
        get
        {
            Vector2D max = VectorMath.Max(VectorMath.Max(_corner1, _corner2), _corner3);
            Vector2D min = VectorMath.Min(VectorMath.Min(_corner1, _corner2), _corner3);

            return (Size2D)(max - min);
        }

        set
        {
            Size2D currentSize = Size;
            Vector2D center = Center;
            Vector2D scale = new(value.Width / currentSize.Width, value.Height / currentSize.Height);

            _corner1 = center + new Vector2D((_corner1.X - center.X) * scale.X, (_corner1.Y - center.Y) * scale.Y);
            _corner2 = center + new Vector2D((_corner2.X - center.X) * scale.X, (_corner2.Y - center.Y) * scale.Y);
            _corner3 = center + new Vector2D((_corner3.X - center.X) * scale.X, (_corner3.Y - center.Y) * scale.Y);
        }
    }

    /// <summary>
    ///     Axis-aligned bounding box (AABB) of the triangle represented as a pair of minimum and maximum points.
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
    ///     Three corners of the triangle.
    /// </summary>
    public Vector2D[] Corners
    {
        get
        {
            if (Rotation == 0)
                return [_corner1, _corner2, _corner3];

            Vector2D center = Center;

            float angle = Rotation * MathF.PI / 180F;
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);

            return
            [
                Rotate(_corner1, center, cos, sin), Rotate(_corner2, center, cos, sin),
                Rotate(_corner3, center, cos, sin)
            ];

            static Vector2D Rotate(Vector2D point, Vector2D center, float cosAngle, float sinAngle)
            {
                Vector2D local = point - center;
                return new(
                    center.X + local.X * cosAngle - local.Y * sinAngle,
                    center.Y + local.X * sinAngle + local.Y * cosAngle
                );
            }
        }
    }

    public void Enqueue()
    {
        if (!Display.Instance.Renderer.TryEnqueue(this))
            throw new InvalidOperationException("Master renderer does not have a triangle renderer.");
    }
}

/// <summary>
///     Extension methods for <see cref="IShape" /> used in a rendering context by the <see cref="ShapeRenderer" />.
/// </summary>
public static class ShapeRenderingExtensions
{
    /// <summary>
    ///     Check whether the circle is visible within the bounds of the display.
    /// </summary>
    /// <param name="circle">Circle to check for visibility.</param>
    /// <param name="display">Size of the display.</param>
    /// <returns><c>true</c> if the circle is visible; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsVisible(this Circle circle, Size2D display) =>
        circle.Center.X + circle.Radius >= 0 && circle.Center.X - circle.Radius <= display.Width &&
        circle.Center.Y + circle.Radius >= 0 && circle.Center.Y - circle.Radius <= display.Height;

    /// <summary>
    ///     Check whether the rectangle is visible within the bounds of the display.
    /// </summary>
    /// <param name="rectangle">Rectangle to check for visibility.</param>
    /// <param name="display">Size of the display.</param>
    /// <returns><c>true</c> if the rectangle is visible; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsVisible(this Rectangle rectangle, Size2D display) =>
        rectangle.TopLeft.X >= 0 && rectangle.TopLeft.X + rectangle.Size.Width <= display.Width &&
        rectangle.TopLeft.Y >= 0 && rectangle.TopLeft.Y + rectangle.Size.Height <= display.Height;

    /// <summary>
    ///     Check whether the triangle is visible within the bounds of the display.
    /// </summary>
    /// <param name="triangle">Triangle to check for visibility.</param>
    /// <param name="display">Size of the display.</param>
    /// <returns><c>true</c> if the triangle is visible; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsVisible(this Triangle triangle, Size2D display) =>
        triangle.BoundingBox.min.X >= 0 && triangle.BoundingBox.max.X <= display.Width &&
        triangle.BoundingBox.min.Y >= 0 && triangle.BoundingBox.max.Y <= display.Height;
}