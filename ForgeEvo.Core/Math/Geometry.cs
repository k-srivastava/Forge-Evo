using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using ForgeEvo.Core.Graphics;

namespace ForgeEvo.Core.Math;

/// <summary>
///     Create a new immutable axis-aligned bounding box (AABB).
/// </summary>
/// <param name="min">Minimum bound of the box.</param>
/// <param name="max">Maximum bound of the box.</param>
public readonly struct AABB(in Vector2D min, in Vector2D max) : IEquatable<AABB>
{
    /// <summary>
    ///     Minimum bound of the box.
    /// </summary>
    public readonly Vector2D Min = min;

    /// <summary>
    ///     Maximum bound of the box.
    /// </summary>
    public readonly Vector2D Max = max;

    /// <summary>
    ///     Center of the bounding box.
    /// </summary>
    public Vector2D Center => new((Min.X + Max.X) / 2F, (Min.Y + Max.Y) / 2F);

    /// <summary>
    ///     Size of the bounding box.
    /// </summary>
    public Size2D Size => new(Max.X - Min.X, Max.Y - Min.Y);

    /// <summary>
    ///     Check whether the bounding box intersects with another bounding box at any point.
    /// </summary>
    /// <param name="other">The other bounding box to check for intersection against.</param>
    /// <returns><c>true</c> if the bounding boxes intersect; otherwise, <c>false</c>.</returns>
    public bool Intersects(AABB other) =>
        Min.X <= other.Max.X && Max.X >= other.Min.X &&
        Min.Y <= other.Max.Y && Max.Y >= other.Min.Y;

    /// <summary>
    ///     Check whether the bounding box contains a given point.
    /// </summary>
    /// <param name="point">The point to check whether it lies in the bounding box.</param>
    /// <returns><c>true</c> if the bounding box contains the point; otherwise, <c>false</c>.</returns>
    public bool Contains(Vector2D point) =>
        Min.X <= point.X && Max.X >= point.X &&
        Min.Y <= point.Y && Max.Y >= point.Y;

    /// <summary>
    ///     Merge two bounding boxes into one new bounding box with the global minimum and maximum of both boxes.
    /// </summary>
    /// <param name="other">The other bounding box to merge the current bounding box with.</param>
    /// <returns>New bounding box with the global minimum and maximum bounds of its parent bounding boxes.</returns>
    public AABB Merge(AABB other) => new(VectorMath.Min(Min, other.Min), VectorMath.Max(Max, other.Max));

    /// <summary>
    ///     Expand the bounding box by a given amount in both directions on both axes.
    /// </summary>
    /// <param name="amount">Amount to expand the bounding box by.</param>
    /// <returns>New expanded bounding box.</returns>
    public AABB Expand(float amount) => new(new(Min.X - amount, Min.Y - amount), new(Max.X + amount, Max.Y + amount));

    #region Operators

    /// <summary>
    ///     Check whether two bounding boxes are equal. They are equal if they have equal minimum and maximum bounds.
    /// </summary>
    /// <param name="a">First bounding box.</param>
    /// <param name="b">Second bounding box.</param>
    /// <returns>Whether the two bounding boxes are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(AABB a, AABB b) => a.Min == b.Min && a.Max == b.Max;

    /// <summary>
    ///     Check whether two bounding boxes are not equal. They are not equal if they have dissimilar minimum or maximum
    ///     bounds.
    /// </summary>
    /// <param name="a">First bounding box.</param>
    /// <param name="b">Second bounding box.</param>
    /// <returns>Whether the two bounding boxes are not equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(AABB a, AABB b) => !(a == b);

    #endregion

    #region Equality / Overrides

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(AABB other) => Min == other.Min && Max == other.Max;

    public override bool Equals([NotNullWhen(true)] object? obj) => obj is AABB other && Equals(other);

    public override string ToString() => $"AABB(Min: {Min}, Max: {Max})";

    public override int GetHashCode() => HashCode.Combine(Min, Max);

    #endregion
}

/// <summary>
///     Default interface for 2D geometry.
/// </summary>
public interface IGeometry
{
    /// <summary>
    ///     Top-left of the geometry's bounding box.
    /// </summary>
    Vector2D TopLeft { get; set; }

    /// <summary>
    ///     Center of the geometry's bounding box.
    /// </summary>
    Vector2D Center { get; set; }

    /// <summary>
    ///     Size of the geometry's bounding box.
    /// </summary>
    Size2D Size { get; set; }

    /// <summary>
    ///     Rotation of the geometry.
    /// </summary>
    float Rotation { get; set; }

    /// <summary>
    ///     Axis-aligned bounding box of the geometry.
    /// </summary>
    AABB BoundingBox { get; }
}

/// <summary>
///     Circle geometry.
/// </summary>
public struct CircleGeometry : IGeometry
{
    /// <summary>
    ///     Size of the circle geometry.
    /// </summary>
    /// <remarks>
    ///     Equivalent to a size with diameter as width and height.
    /// </remarks>
    private Size2D _size;

    /// <summary>
    ///     Radius of the circle geometry.
    /// </summary>
    public float Radius;

    public Vector2D TopLeft
    {
        get => new(Center.X - Radius, Center.Y - Radius);
        set => Center = new(value.X + Radius, value.Y + Radius);
    }

    public Vector2D Center { get; set; }

    public Size2D Size
    {
        get => _size;
        set
        {
            _size = value;
            Radius = value.Width / 2F;
        }
    }

    public float Rotation
    {
        get => 0;
        set { }
    }

    public AABB BoundingBox => new(TopLeft, new(Center.X + Radius, Center.Y + Radius));

    /// <summary>
    ///     Create a new circle geometry.
    /// </summary>
    /// <param name="center">Center of the geometry.</param>
    /// <param name="radius">Radius of the geometry.</param>
    public CircleGeometry(Vector2D center, float radius)
    {
        Center = center;
        Radius = radius;

        var diameter = (uint)(radius * 2);
        Size = new(diameter, diameter);
    }

    /// <summary>
    ///     Convert the circle geometry to a <see cref="Circle" />.
    /// </summary>
    /// <param name="color">Color of the circle.</param>
    /// <param name="segments">Number of segments to use for the circle.</param>
    /// <returns><see cref="Circle" /> with current geometry and given color and segments.</returns>
    public Circle ToCircle(Color color, uint segments = 32U) => new(Center, Radius, color, segments);
}

/// <summary>
///     Rectangle geometry.
/// </summary>
public struct RectangleGeometry : IGeometry
{
    public Vector2D TopLeft { get; set; }

    public Vector2D Center
    {
        get => new(TopLeft.X + Size.Width / 2F, TopLeft.Y + Size.Height / 2F);
        set => TopLeft = new(value.X - Size.Width / 2F, value.Y - Size.Height / 2F);
    }

    public Size2D Size { get; set; }

    public float Rotation { get; set; }

    public AABB BoundingBox
    {
        get
        {
            if (Rotation == 0)
            {
                Size2D halfSize = Size / 2F;
                return new(
                    new(Center.X - halfSize.Width, Center.Y - halfSize.Height),
                    new(Center.X + halfSize.Width, Center.Y + halfSize.Height)
                );
            }

            Vector2D[] corners = Corners;
            Vector2D min = corners[0], max = corners[0];

            foreach (Vector2D corner in corners)
            {
                min = VectorMath.Min(min, corner);
                max = VectorMath.Max(max, corner);
            }

            return new(min, max);
        }
    }

    /// <summary>
    ///     Create a new rectangle geometry.
    /// </summary>
    /// <param name="topLeft">Top-left of the geometry.</param>
    /// <param name="size">Size of the geometry.</param>
    /// <param name="rotation">Rotation of the geometry.</param>
    public RectangleGeometry(Vector2D topLeft, Size2D size, float rotation = 0F)
    {
        TopLeft = topLeft;
        Size = size;
        Rotation = rotation;
    }

    /// <summary>
    ///     Create a new rectangle geometry from two opposite corners.
    /// </summary>
    /// <param name="topLeft">Top-left of the geometry.</param>
    /// <param name="bottomRight">Bottom-right of the geometry.</param>
    public RectangleGeometry(Vector2D topLeft, Vector2D bottomRight)
    {
        TopLeft = topLeft;
        Size = new(bottomRight.X - topLeft.X, bottomRight.Y - topLeft.Y);
        Rotation = 0F;
    }

    /// <summary>
    ///     Four corners of the rectangle geometry.
    /// </summary>
    public Vector2D[] Corners
    {
        get
        {
            if (Rotation == 0)
                return
                [
                    TopLeft, new(TopLeft.X + Size.Width, TopLeft.Y),
                    new(TopLeft.X + Size.Width, TopLeft.Y + Size.Height), new(TopLeft.X, TopLeft.Y + Size.Height)
                ];

            Size2D halfSize = Size / 2F;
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

    /// <summary>
    ///     Convert the rectangle geometry to a <see cref="Rectangle" />.
    /// </summary>
    /// <param name="color">Color of the rectangle.</param>
    /// <param name="rotation">Rotation of the rectangle.</param>
    /// <returns><see cref="Rectangle" /> with current geometry and given color and rotation.</returns>
    public Rectangle ToRectangle(Color color, float rotation = 0F) => new(Center, Size, color, rotation);
}

public struct TriangleGeometry : IGeometry
{
    /// <summary>
    ///     First corner of the triangle geometry.
    /// </summary>
    private Vector2D _corner1;

    /// <summary>
    ///     Second corner of the triangle geometry.
    /// </summary>
    private Vector2D _corner2;

    /// <summary>
    ///     Third corner of the triangle geometry.
    /// </summary>
    private Vector2D _corner3;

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

    public float Rotation { get; set; }

    public AABB BoundingBox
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

            return new(min, max);
        }
    }

    /// <summary>
    ///     Create a new triangle geometry.
    /// </summary>
    /// <param name="corner1">First corner of the geometry.</param>
    /// <param name="corner2">Second corner of the geometry.</param>
    /// <param name="corner3">Third corner of the geometry.</param>
    /// <param name="rotation">Rotation of the geometry.</param>
    public TriangleGeometry(Vector2D corner1, Vector2D corner2, Vector2D corner3, float rotation = 0F)
    {
        _corner1 = corner1;
        _corner2 = corner2;
        _corner3 = corner3;
        Rotation = rotation;
    }

    /// <summary>
    ///     Create a new triangle geometry.
    /// </summary>
    /// <param name="topLeft">Top-left corner of the geometry.</param>
    /// <param name="size">Size of the geometry used to position the other two corners.</param>
    /// <param name="rotation">Rotation of the geometry.</param>
    public TriangleGeometry(Vector2D topLeft, Size2D size, float rotation = 0F)
    {
        _corner1 = topLeft;
        _corner2 = new(topLeft.X + size.Width, topLeft.Y);
        _corner3 = new(topLeft.X, topLeft.Y + size.Height);
        Rotation = rotation;
    }

    /// <summary>
    ///     Three corners of the triangle geometry.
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

    /// <summary>
    ///     Convert the triangle geometry to a <see cref="Triangle" />.
    /// </summary>
    /// <param name="color">Color of the triangle.</param>
    /// <param name="rotation">Rotation of the triangle.</param>
    /// <returns><see cref="Triangle" /> with current geometry and given color and rotation.</returns>
    public Triangle ToTriangle(Color color, float rotation = 0F) => new(Center, Size, color, rotation);
}