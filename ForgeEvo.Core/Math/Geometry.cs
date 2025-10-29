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
    public Vector2D Center
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new((Min.X + Max.X) / 2F, (Min.Y + Max.Y) / 2F);
    }

    /// <summary>
    ///     Size of the bounding box.
    /// </summary>
    public Size2D Size
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(Max.X - Min.X, Max.Y - Min.Y);
    }

    /// <summary>
    ///     Check whether the bounding box intersects with another bounding box at any point.
    /// </summary>
    /// <param name="other">The other bounding box to check for intersection against.</param>
    /// <returns><c>true</c> if the bounding boxes intersect; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Intersects(AABB other) =>
        Min.X <= other.Max.X && Max.X >= other.Min.X &&
        Min.Y <= other.Max.Y && Max.Y >= other.Min.Y;

    /// <summary>
    ///     Check whether the bounding box contains a given point.
    /// </summary>
    /// <param name="point">The point to check whether it lies in the bounding box.</param>
    /// <returns><c>true</c> if the bounding box contains the point; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(Vector2D point) =>
        Min.X <= point.X && Max.X >= point.X &&
        Min.Y <= point.Y && Max.Y >= point.Y;

    /// <summary>
    ///     Merge two bounding boxes into one new bounding box with the global minimum and maximum of both boxes.
    /// </summary>
    /// <param name="other">The other bounding box to merge the current bounding box with.</param>
    /// <returns>New bounding box with the global minimum and maximum bounds of its parent bounding boxes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AABB Merge(AABB other) => new(VectorMath.Min(Min, other.Min), VectorMath.Max(Max, other.Max));

    /// <summary>
    ///     Expand the bounding box by a given amount in both directions on both axes.
    /// </summary>
    /// <param name="amount">Amount to expand the bounding box by.</param>
    /// <returns>New expanded bounding box.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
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
public sealed class CircleGeometry : IGeometry
{
    /// <summary>
    ///     Radius of the circle geometry.
    /// </summary>
    public float Radius;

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

    #region IGeometry Members

    public Vector2D TopLeft
    {
        get => new(Center.X - Radius, Center.Y - Radius);
        set => Center = new(value.X + Radius, value.Y + Radius);
    }

    public Vector2D Center { get; set; }

    public Size2D Size
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            float diameter = Radius * 2F;
            return new(diameter, diameter);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => Radius = value.Width / 2F;
    }

    public float Rotation
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set { }
    }

    public AABB BoundingBox
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(TopLeft, new(Center.X + Radius, Center.Y + Radius));
    }

    #endregion

    /// <summary>
    ///     Convert the circle geometry to a <see cref="Circle" />.
    /// </summary>
    /// <param name="color">Color of the circle.</param>
    /// <param name="segments">Number of segments to use for the circle.</param>
    /// <returns><see cref="Circle" /> with current geometry and given color and segments.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Circle ToCircle(Color color, uint segments = 32U) => new(Center, Radius, color, segments);
}

/// <summary>
///     Rectangle geometry.
/// </summary>
public sealed class RectangleGeometry : IGeometry
{
    /// <summary>
    ///     Cached corner array for the rectangle. If the position, size, and rotation of the rectangle remain unchanged, they
    ///     are cached to avoid expensive re-computations.
    /// </summary>
    private Vector2D[]? _cachedCorners;

    /// <summary>
    ///     Cached rotation for the rectangle. Used to determine if the rectangle has been rotated since the last computation.
    /// </summary>
    private float _cachedRotation = float.NaN;

    /// <summary>
    ///     Rotation of the rectangle.
    /// </summary>
    private float _rotation;

    /// <summary>
    ///     Size of the rectangle.
    /// </summary>
    private Size2D _size;

    /// <summary>
    ///     Top-left of the rectangle.
    /// </summary>
    private Vector2D _topLeft;

    /// <summary>
    ///     Create a new rectangle geometry.
    /// </summary>
    /// <param name="topLeft">Top-left of the geometry.</param>
    /// <param name="size">Size of the geometry.</param>
    /// <param name="rotation">Rotation of the geometry.</param>
    public RectangleGeometry(Vector2D topLeft, Size2D size, float rotation = 0F)
    {
        _topLeft = topLeft;
        _size = size;
        _rotation = rotation;
    }

    /// <summary>
    ///     Create a new rectangle geometry from two opposite corners.
    /// </summary>
    /// <param name="topLeft">Top-left of the geometry.</param>
    /// <param name="bottomRight">Bottom-right of the geometry.</param>
    public RectangleGeometry(Vector2D topLeft, Vector2D bottomRight)
    {
        _topLeft = topLeft;
        _size = new(bottomRight.X - topLeft.X, bottomRight.Y - topLeft.Y);
        _rotation = 0F;
    }

    /// <summary>
    ///     Four corners of the rectangle geometry.
    /// </summary>
    public Vector2D[] Corners
    {
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        get
        {
            if (_rotation == 0)
            {
                float right = _topLeft.X + _size.Width;
                float bottom = _topLeft.Y + _size.Height;

                return
                [
                    _topLeft,
                    new(right, _topLeft.Y),
                    new(right, bottom),
                    new(_topLeft.X, bottom)
                ];
            }

            if (_cachedCorners is not null && System.Math.Abs(_cachedRotation - _rotation) < 0.0001F)
                return _cachedCorners;

            Size2D halfSize = _size / 2F;
            Vector2D center = Center;

            float angle = _rotation * MathF.PI / 180F;
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);

            Vector2D[] corners =
            [
                new(
                    center.X - halfSize.Width * cos + halfSize.Height * sin,
                    center.Y - halfSize.Width * sin - halfSize.Height * cos
                ),

                new(
                    center.X + halfSize.Width * cos + halfSize.Height * sin,
                    center.Y + halfSize.Width * sin - halfSize.Height * cos
                ),

                new(
                    center.X + halfSize.Width * cos - halfSize.Height * sin,
                    center.Y + halfSize.Width * sin + halfSize.Height * cos
                ),

                new(
                    center.X - halfSize.Width * cos - halfSize.Height * sin,
                    center.Y - halfSize.Width * sin + halfSize.Height * cos
                )
            ];

            _cachedCorners = corners;
            _cachedRotation = _rotation;

            return corners;
        }
    }

    #region IGeometry Members

    public Vector2D TopLeft
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _topLeft;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set
        {
            _topLeft = value;
            InvalidateCornerCache();
        }
    }

    public Vector2D Center
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(_topLeft.X + _size.Width / 2F, _topLeft.Y + _size.Height / 2F);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set
        {
            _topLeft = new(value.X - _size.Width / 2F, value.Y - _size.Height / 2F);
            InvalidateCornerCache();
        }
    }

    public Size2D Size
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _size;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set
        {
            _size = value;
            InvalidateCornerCache();
        }
    }

    public float Rotation
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _rotation;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set
        {
            _rotation = value;
            InvalidateCornerCache();
        }
    }

    public AABB BoundingBox
    {
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        get
        {
            if (_rotation == 0)
            {
                Size2D halfSize = _size / 2F;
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

    #endregion

    /// <summary>
    ///     Convert the rectangle geometry to a <see cref="Rectangle" />.
    /// </summary>
    /// <param name="color">Color of the rectangle.</param>
    /// <param name="rotation">Rotation of the rectangle.</param>
    /// <returns><see cref="Rectangle" /> with current geometry and given color and rotation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Rectangle ToRectangle(Color color, float rotation = 0F) => new(Center, _size, color, rotation);

    /// <summary>
    ///     Reset the cached corner array and rotation if the position, size, or rotation of the rectangle is changed.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void InvalidateCornerCache()
    {
        _cachedCorners = null;
        _cachedRotation = float.NaN;
    }
}

/// <summary>
///     Triangle geometry.
/// </summary>
public sealed class TriangleGeometry : IGeometry
{
    /// <summary>
    ///     Cached corner array for the triangle. If the position, size, and rotation of the triangle remain unchanged, they
    ///     are cached to avoid expensive re-computations.
    /// </summary>
    private Vector2D[]? _cachedCorners;

    /// <summary>
    ///     Cached rotation for the triangle. Used to determine if the triangle has been rotated since the last computation.
    /// </summary>
    private float _cachedRotation = float.NaN;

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

    /// <summary>
    ///     Rotation of the triangle.
    /// </summary>
    private float _rotation;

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
        _rotation = rotation;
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
        _rotation = rotation;
    }

    /// <summary>
    ///     Three corners of the triangle geometry.
    /// </summary>
    public Vector2D[] Corners
    {
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        get
        {
            if (_rotation == 0)
                return [_corner1, _corner2, _corner3];

            if (_cachedCorners is not null && System.Math.Abs(_cachedRotation - _rotation) < 0.0001F)
                return _cachedCorners;

            Vector2D center = Center;

            float angle = _rotation * MathF.PI / 180F;
            float cos = MathF.Cos(angle);
            float sin = MathF.Sin(angle);

            return
            [
                Rotate(_corner1, center, cos, sin), Rotate(_corner2, center, cos, sin),
                Rotate(_corner3, center, cos, sin)
            ];

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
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

    #region IGeometry Members

    public Vector2D TopLeft
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => VectorMath.Min(VectorMath.Min(_corner1, _corner2), _corner3);

        set
        {
            Vector2D delta = value - TopLeft;

            _corner1 += delta;
            _corner2 += delta;
            _corner3 += delta;

            InvalidateCornerCache();
        }
    }

    public Vector2D Center
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new((_corner1.X + _corner2.X + _corner3.X) / 3F, (_corner1.Y + _corner2.Y + _corner3.Y) / 3F);

        set
        {
            Vector2D delta = value - Center;

            _corner1 += delta;
            _corner2 += delta;
            _corner3 += delta;

            InvalidateCornerCache();
        }
    }

    public Size2D Size
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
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

            InvalidateCornerCache();
        }
    }

    public float Rotation
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _rotation;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set
        {
            _rotation = value;
            InvalidateCornerCache();
        }
    }

    public AABB BoundingBox
    {
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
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

    #endregion

    /// <summary>
    ///     Convert the triangle geometry to a <see cref="Triangle" />.
    /// </summary>
    /// <param name="color">Color of the triangle.</param>
    /// <param name="rotation">Rotation of the triangle.</param>
    /// <returns><see cref="Triangle" /> with current geometry and given color and rotation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Triangle ToTriangle(Color color, float rotation = 0F) => new(Center, Size, color, rotation);

    /// <summary>
    ///     Reset the cached corner array and rotation if the position, size, or rotation of the triangle is changed.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void InvalidateCornerCache()
    {
        _cachedCorners = null;
        _cachedRotation = float.NaN;
    }
}