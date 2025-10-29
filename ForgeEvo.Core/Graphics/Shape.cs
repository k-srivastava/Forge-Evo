using System.Runtime.CompilerServices;
using ForgeEvo.Core.Engine;
using ForgeEvo.Core.Math;

namespace ForgeEvo.Core.Graphics;

public interface IShape : IRenderable
{
    /// <summary>
    ///     Color of the shape.
    /// </summary>
    Color Color { get; set; }

    /// <summary>
    ///     Rendering layer of the shape.
    /// </summary>
    /// <remarks>Higher layers are rendered on top of lower layers.</remarks>
    byte Layer { get; set; }
}

/// <summary>
///     Default interface for a shape.
/// </summary>
/// <typeparam name="T">Internal geometry type used by the shape.</typeparam>
public interface IShape<T> : IGeometry, IShape where T : IGeometry
{
    /// <summary>
    ///     Internal geometry of the shape.
    /// </summary>
    public T Geometry { get; set; }

    /// <summary>
    ///     Check whether the shape is visible within the bounds of the display.
    /// </summary>
    /// <param name="display">Size of the display.</param>
    /// <returns><c>true</c> if the shape is visible; otherwise, <c>false</c>.</returns>
    bool IsVisible(Size2D display);
}

/// <summary>
///     Create a new circle shape.
/// </summary>
/// <param name="geometry">Circular geometry for the shape.</param>
/// <param name="color">Color of the circle.</param>
/// <param name="segments">Number of segments in the circle.</param>
/// <param name="layer">Layer to render the circle.</param>
public struct Circle(in CircleGeometry geometry, in Color color, in uint segments = 32, in byte layer = 1)
    : IShape<CircleGeometry>
{
    /// <summary>
    ///     Minimum number of segments used to render the circle.
    /// </summary>
    public const uint MinSegments = 3;

    /// <summary>
    ///     Maximum number of segments used to render the circle.
    /// </summary>
    public const uint MaxSegments = 64;

    public CircleGeometry Geometry { get; set; } = geometry;

    public Color Color { get; set; } = color;

    public byte Layer { get; set; } = layer;

    public float Radius
    {
        get => Geometry.Radius;
        set => Geometry = Geometry with { Radius = value };
    }

    public Vector2D TopLeft
    {
        get => Geometry.TopLeft;
        set => Geometry = Geometry with { TopLeft = value };
    }

    public Vector2D Center
    {
        get => Geometry.Center;
        set => Geometry = Geometry with { Center = value };
    }

    public Size2D Size
    {
        get => Geometry.Size;
        set => Geometry = Geometry with { Size = value };
    }

    public float Rotation
    {
        get => 0;
        set { }
    }

    public AABB BoundingBox => Geometry.BoundingBox;

    /// <summary>
    ///     Number of segments in the circle.
    /// </summary>
    public readonly uint Segments = System.Math.Clamp(segments, MinSegments, MaxSegments);

    /// <summary>
    ///     Create a new circle.
    /// </summary>
    /// <param name="center">Center of the circle.</param>
    /// <param name="radius">Radius of the circle.</param>
    /// <param name="color">Color of the circle.</param>
    /// <param name="segments">Number of segments in the circle.</param>
    /// <param name="layer">Layer to render the circle.</param>
    public Circle(Vector2D center, float radius, Color color, uint segments = 32, byte layer = 1)
        : this(new(center, radius), color, segments, layer)
    {
    }

    public void Enqueue()
    {
        if (!Display.Instance.Renderer.TryEnqueue(this))
            throw new InvalidOperationException("Master renderer does not have a circle renderer.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsVisible(Size2D display) =>
        Geometry.Center.X + Geometry.Radius >= 0 && Geometry.Center.X - Geometry.Radius <= display.Width &&
        Geometry.Center.Y + Geometry.Radius >= 0 && Geometry.Center.Y - Geometry.Radius <= display.Height;
}

/// <summary>
///     Create a new rectangle shape.
/// </summary>
/// <param name="geometry">Rectangular geometry for the shape.</param>
/// <param name="color">Color of the rectangle.</param>
/// <param name="layer">Layer to render the rectangle.</param>
public struct Rectangle(in RectangleGeometry geometry, in Color color, byte layer = 1) : IShape<RectangleGeometry>
{
    public RectangleGeometry Geometry { get; set; } = geometry;

    public Color Color { get; set; } = color;

    public byte Layer { get; set; } = layer;

    public Vector2D TopLeft
    {
        get => Geometry.TopLeft;
        set => Geometry = Geometry with { TopLeft = value };
    }

    public Vector2D Center
    {
        get => Geometry.Center;
        set => Geometry = Geometry with { Center = value };
    }

    public Size2D Size
    {
        get => Geometry.Size;
        set => Geometry = Geometry with { Size = value };
    }

    public float Rotation
    {
        get => Geometry.Rotation;
        set => Geometry = Geometry with { Rotation = value };
    }

    public AABB BoundingBox => Geometry.BoundingBox;

    /// <summary>
    ///     Create a new rectangle.
    /// </summary>
    /// <param name="topLeft">Top-left of the rectangle.</param>
    /// <param name="size">Size of the rectangle.</param>
    /// <param name="color">Color of rectangle.</param>
    /// <param name="rotation">Rotation of the rectangle.</param>
    /// <param name="layer">Layer to render the rectangle.</param>
    public Rectangle(Vector2D topLeft, Size2D size, Color color, float rotation = 0F, byte layer = 1)
        : this(new(topLeft, size, rotation), color, layer)
    {
    }

    /// <summary>
    ///     Create a new rectangle.
    /// </summary>
    /// <param name="topLeft">Top-left of the rectangle.</param>
    /// <param name="bottomRight">Bottom-right of the rectangle.</param>
    /// <param name="color">Color of the rectangle.</param>
    /// <param name="layer">Layer to render the rectangle.</param>
    public Rectangle(Vector2D topLeft, Vector2D bottomRight, Color color, byte layer = 1)
        : this(new(topLeft, bottomRight), color, layer)
    {
    }

    public void Enqueue()
    {
        if (!Display.Instance.Renderer.TryEnqueue(this))
            throw new InvalidOperationException("Master renderer does not have a rectangle renderer.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsVisible(Size2D display)
    {
        // ReSharper disable LoopCanBeConvertedToQuery
        // Disabling LINQ expression for improvement performance in hot-code.
        foreach (Vector2D corner in Geometry.Corners)
        {
            if (
                corner.X >= 0 && corner.X <= display.Width &&
                corner.Y >= 0 && corner.Y <= display.Height
            )
                return true;
        }
        // ReSharper restore LoopCanBeConvertedToQuery

        return false;
    }
}

/// <summary>
///     Create a new triangle shape.
/// </summary>
/// <param name="geometry">Triangular geometry for the shape.</param>
/// <param name="color">Color of the triangle.</param>
/// <param name="layer">Layer to render the triangle.</param>
public struct Triangle(in TriangleGeometry geometry, in Color color, byte layer = 1) : IShape<TriangleGeometry>
{
    public TriangleGeometry Geometry { get; set; } = geometry;

    public Color Color { get; set; } = color;

    public byte Layer { get; set; } = layer;

    public Vector2D TopLeft
    {
        get => Geometry.TopLeft;
        set => Geometry = Geometry with { TopLeft = value };
    }

    public Vector2D Center
    {
        get => Geometry.Center;
        set => Geometry = Geometry with { Center = value };
    }

    public Size2D Size
    {
        get => Geometry.Size;
        set => Geometry = Geometry with { Size = value };
    }

    public float Rotation
    {
        get => Geometry.Rotation;
        set => Geometry = Geometry with { Rotation = value };
    }

    public AABB BoundingBox => Geometry.BoundingBox;

    /// <summary>
    ///     Create a new triangle.
    /// </summary>
    /// <param name="corner1">First corner of the triangle.</param>
    /// <param name="corner2">Second corner of the triangle.</param>
    /// <param name="corner3">Third corner of the triangle.</param>
    /// <param name="color">Color of the triangle.</param>
    /// <param name="rotation">Rotation of the triangle.</param>
    /// <param name="layer">Layer to render the triangle.</param>
    public Triangle(
        Vector2D corner1, Vector2D corner2, Vector2D corner3, Color color, float rotation = 0F, byte layer = 1
    ) : this(new(corner1, corner2, corner3, rotation), color, layer)
    {
    }

    /// <summary>
    ///     Create a new triangle.
    /// </summary>
    /// <param name="topLeft">Top-left corner of the triangle.</param>
    /// <param name="size">Size of the triangle used to position the other two corners.</param>
    /// <param name="color">Color of the triangle.</param>
    /// <param name="rotation">Rotation of the triangle.</param>
    /// <param name="layer">Layer to render the triangle.</param>
    public Triangle(Vector2D topLeft, Size2D size, Color color, float rotation = 0F, byte layer = 1)
        : this(new(topLeft, size, rotation), color, layer)
    {
    }

    public void Enqueue()
    {
        if (!Display.Instance.Renderer.TryEnqueue(this))
            throw new InvalidOperationException("Master renderer does not have a triangle renderer.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsVisible(Size2D display)
    {
        AABB boundingBox = Geometry.BoundingBox;

        return boundingBox.Min.X >= 0 && boundingBox.Max.X <= display.Width &&
               boundingBox.Min.Y >= 0 && boundingBox.Max.Y <= display.Height;
    }
}