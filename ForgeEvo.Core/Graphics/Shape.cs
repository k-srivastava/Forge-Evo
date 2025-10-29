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
public interface IShape<out T> : IShape where T : IGeometry
{
    /// <summary>
    ///     Internal geometry of the shape.
    /// </summary>
    T Geometry { get; }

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
public sealed class Circle(in CircleGeometry geometry, in Color color, in uint segments = 32, in byte layer = 1)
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

    #region IShape<CircleGeometry> Members

    public CircleGeometry Geometry { get; } = geometry;

    public Color Color { get; set; } = color;

    public byte Layer { get; set; } = layer;

    public void Enqueue()
    {
        if (!Display.Instance.Renderer.TryEnqueue(this))
            throw new InvalidOperationException("Master renderer does not have a circle renderer.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsVisible(Size2D display) =>
        Geometry.Center.X + Geometry.Radius >= 0 && Geometry.Center.X - Geometry.Radius <= display.Width &&
        Geometry.Center.Y + Geometry.Radius >= 0 && Geometry.Center.Y - Geometry.Radius <= display.Height;

    #endregion
}

/// <summary>
///     Create a new rectangle shape.
/// </summary>
/// <param name="geometry">Rectangular geometry for the shape.</param>
/// <param name="color">Color of the rectangle.</param>
/// <param name="layer">Layer to render the rectangle.</param>
public sealed class Rectangle(in RectangleGeometry geometry, in Color color, byte layer = 1) : IShape<RectangleGeometry>
{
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

    #region IShape<RectangleGeometry> Members

    public RectangleGeometry Geometry { get; } = geometry;

    public Color Color { get; set; } = color;

    public byte Layer { get; set; } = layer;

    public void Enqueue()
    {
        if (!Display.Instance.Renderer.TryEnqueue(this))
            throw new InvalidOperationException("Master renderer does not have a rectangle renderer.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsVisible(Size2D display)
    {
        AABB boundingBox = Geometry.BoundingBox;
        return boundingBox.Max.X >= 0 && boundingBox.Min.X <= display.Width &&
               boundingBox.Max.Y >= 0 && boundingBox.Min.Y <= display.Height;
    }

    #endregion
}

/// <summary>
///     Create a new triangle shape.
/// </summary>
/// <param name="geometry">Triangular geometry for the shape.</param>
/// <param name="color">Color of the triangle.</param>
/// <param name="layer">Layer to render the triangle.</param>
public sealed class Triangle(in TriangleGeometry geometry, in Color color, byte layer = 1) : IShape<TriangleGeometry>
{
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

    #region IShape<TriangleGeometry> Members

    public TriangleGeometry Geometry { get; } = geometry;

    public Color Color { get; set; } = color;

    public byte Layer { get; set; } = layer;

    public void Enqueue()
    {
        if (!Display.Instance.Renderer.TryEnqueue(this))
            throw new InvalidOperationException("Master renderer does not have a triangle renderer.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsVisible(Size2D display)
    {
        AABB boundingBox = Geometry.BoundingBox;
        return boundingBox.Max.X >= 0 && boundingBox.Min.X <= display.Width &&
               boundingBox.Max.Y >= 0 && boundingBox.Min.Y <= display.Height;
    }

    #endregion
}