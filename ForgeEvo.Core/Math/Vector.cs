using System.Numerics;
using System.Runtime.CompilerServices;

namespace ForgeEvo.Core.Math;

/// <summary>
///     Forge's representation of an immutable SIMD 2D vector.
/// </summary>
public readonly struct Vector2D : IEquatable<Vector2D>
{
    /// <summary>
    ///     Internal <see cref="Vector2" /> storage to enable SIMD operations.
    /// </summary>
    internal readonly Vector2 Vector;

    /// <summary>
    ///     Create a new vector using its components.
    /// </summary>
    /// <param name="x">X coordinate of the vector.</param>
    /// <param name="y">Y coordinate of the vector.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2D(float x, float y) => Vector = new(x, y);

    /// <summary>
    ///     Create a new vector using <see cref="Vector2" /> directly.
    /// </summary>
    /// <param name="vector"><see cref="Vector2" /> to convert into a Forge <c>Vector2D</c>.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2D(Vector2 vector) => Vector = vector;

    /// <summary>
    ///     X component of the 2D vector.
    /// </summary>
    public float X => Vector.X;

    /// <summary>
    ///     Y component of the 2D vector.
    /// </summary>
    public float Y => Vector.Y;

    #region Constants

    /// <summary>
    ///     Default zero vector with zero length.
    /// </summary>
    public static readonly Vector2D Zero = new(0F, 0F);

    /// <summary>
    ///     Default unit vector.
    /// </summary>
    public static readonly Vector2D One = new(1F, 1F);

    /// <summary>
    ///     Default up vector with its Y component set to -1.
    /// </summary>
    public static readonly Vector2D Up = new(0F, -1F);

    /// <summary>
    ///     Default down vector with its Y component set to 1.
    /// </summary>
    public static readonly Vector2D Down = new(0F, 1F);

    /// <summary>
    ///     Default left vector with its X component set to -1.
    /// </summary>
    public static readonly Vector2D Left = new(-1F, 0F);

    /// <summary>
    ///     Default right vector with its X component set to 1.
    /// </summary>
    public static readonly Vector2D Right = new(1F, 0F);

    #endregion

    #region Conversions

    /// <summary>
    ///     Convert Forge <c>Vector2D</c> into a standard <see cref="Vector2" />.
    /// </summary>
    /// <param name="vector">Forge vector to convert.</param>
    /// <returns>Standard <see cref="Vector2" /> with the same components.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vector2(Vector2D vector) => vector.Vector;

    /// <summary>
    ///     Convert a standard <see cref="Vector2" /> into a Forge <c>Vector2D</c>.
    /// </summary>
    /// <param name="vector">Standard vector to convert.</param>
    /// <returns>Forge <c>Vector2D</c> with the same components.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vector2D(Vector2 vector) => new(vector);

    #endregion

    #region Operators

    /// <summary>
    ///     Compute the sum of two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Summed vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2D operator +(Vector2D a, Vector2D b) => new(a.Vector + b.Vector);

    /// <summary>
    ///     Compute the difference between two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Difference vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2D operator -(Vector2D a, Vector2D b) => new(a.Vector - b.Vector);

    /// <summary>
    ///     Multiply a vector with a scalar.
    /// </summary>
    /// <param name="vector">Vector to multiply.</param>
    /// <param name="scalar">Scalar to multiply the vector by.</param>
    /// <returns>Vector multiplied by the scalar.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2D operator *(Vector2D vector, float scalar) => new(vector.Vector * scalar);

    /// <summary>
    ///     Multiply a vector with a scalar.
    /// </summary>
    /// <param name="scalar">Scalar to multiply the vector by.</param>
    /// <param name="vector">Vector to multiply.</param>
    /// <returns>Vector multiplied by the scalar.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2D operator *(float scalar, Vector2D vector) => new(vector.Vector * scalar);

    /// <summary>
    ///     Divide a vector by a scalar.
    /// </summary>
    /// <param name="vector">Vector to divide.</param>
    /// <param name="scalar">Scalar to divide the vector by.</param>
    /// <returns>Vector divided by the scalar.</returns>
    /// <exception cref="DivideByZeroException">Vectors cannot be divided by a zero scalar.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2D operator /(Vector2D vector, float scalar) => scalar == 0F
        ? throw new DivideByZeroException("Cannot divide a vector by zero.")
        : new(vector.Vector / scalar);

    /// <summary>
    ///     Compute the dot product between two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Dot product of the two vectors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float operator *(Vector2D a, Vector2D b) => Vector2.Dot(a.Vector, b.Vector);

    /// <summary>
    ///     Compute the cross-product of two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Cross product of the two vectors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float operator ^(Vector2D a, Vector2D b) => a.Vector.X * b.Vector.Y - a.Vector.Y * b.Vector.X;

    /// <summary>
    ///     Negate the vector.
    /// </summary>
    /// <param name="vector">Vector to negate.</param>
    /// <returns>Negation of the vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2D operator -(Vector2D vector) => new(-vector.Vector);

    // ReSharper disable CompareOfFloatsByEqualityOperator
    /// <summary>
    ///     Check whether two vectors are equal. They are equal if they have equal X and Y components.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Whether the two vectors are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vector2D a, Vector2D b) => a.X == b.X && a.Y == b.Y;
    // ReSharper restore CompareOfFloatsByEqualityOperator

    /// <summary>
    ///     Check whether the two vectors are not equal. They are not equal if they have dissimilar X or Y components.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Whether the two vectors are not equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vector2D a, Vector2D b) => !(a == b);

    #endregion

    #region Methods

    /// <summary>
    ///     Compute the length of the vector.
    /// </summary>
    /// <returns>Length, or magnitude of the vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Length() => Vector.Length();

    /// <summary>
    ///     Compute the squared length of the vector. Useful in hot-loops due to lack of a square-root operation.
    /// </summary>
    /// <returns>Square of the length, or magnitude of the vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float LengthSquared() => Vector.LengthSquared();

    /// <summary>
    ///     Compute the normal of the vector, i.e., set its length to 1 while preserving its direction.
    /// </summary>
    /// <returns>Normal of the vector.</returns>
    /// <exception cref="DivideByZeroException">Vectors of zero lengths cannot be normalized.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2D Normal()
    {
        float length = Vector.Length();
        return length == 0F
            ? throw new DivideByZeroException("Cannot normalize a vector of zero length.")
            : new(Vector / length);
    }

    /// <summary>
    ///     Compute the orthogonal to the given vector.
    /// </summary>
    /// <returns>Orthogonal vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2D Orthogonal() => new(Vector.Y, -Vector.X);

    /// <summary>
    ///     Scale a vector to a given length while preserving its direction.
    /// </summary>
    /// <param name="scale">New length of the vector.</param>
    /// <returns>Scaled vector with the given length and the same direction.</returns>
    /// <exception cref="DivideByZeroException">Vectors of zero lengths cannot be scaled.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2D ScaleTo(float scale)
    {
        float length = Vector.Length();
        return length == 0F
            ? throw new DivideByZeroException("Cannot scale a vector of zero length.")
            : new(Vector * scale / length);
    }

    /// <summary>
    ///     Reflect the vector along the given normal to its direction.
    /// </summary>
    /// <param name="normal">Normal of the reflection.</param>
    /// <returns>Reflected vector with respect to the normal.</returns>
    /// <exception cref="ArgumentException">The normal must be normalized.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2D ReflectTo(Vector2D normal)
    {
        if (!normal.IsNormalized())
            throw new ArgumentException("Cannot reflect a vector along a normal of invalid length.");

        float dot = Vector2.Dot(Vector, normal.Vector);
        return new(Vector - 2f * dot * normal.Vector);
    }

    /// <summary>
    ///     Calculate the unsigned angle between one vector and another.
    /// </summary>
    /// <param name="to">Vector to which the angle is to be measured.</param>
    /// <returns>Unsigned angle between the two vectors in radians.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Angle(Vector2D to)
    {
        float denominator = Vector.Length() * to.Vector.Length();
        if (denominator == 0F)
            return 0F;

        float cosine = Vector2.Dot(Vector, to.Vector) / denominator;
        float clampedCosine = MathF.Min(1F, MathF.Max(-1F, cosine));
        return MathF.Acos(clampedCosine);
    }

    /// <summary>
    ///     Check whether a vector is normalized or not.
    /// </summary>
    /// <param name="tolerance">Tolerance for the floating-point comparison for normality.</param>
    /// <returns>Whether the vector is normalized.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsNormalized(float tolerance = 0.0001F)
    {
        float lengthSquared = Vector.LengthSquared();
        float bound = 2F * tolerance + tolerance * tolerance;

        return MathF.Abs(lengthSquared - 1F) < bound;
    }

    /// <summary>
    ///     Calculate the distance between two vectors using a distance-type.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <param name="type">Type of distance to be calculated.</param>
    /// <returns>Distance between the two vectors.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Distance type must be valid.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Distance(Vector2D a, Vector2D b, Distance type = Math.Distance.Euclidean)
    {
        return type switch
        {
            Math.Distance.Euclidean => Vector2.Distance(a.Vector, b.Vector),
            Math.Distance.Manhattan => MathF.Abs(a.Vector.X - b.Vector.X) + MathF.Abs(a.Vector.Y - b.Vector.Y),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    /// <summary>
    ///     Calculate the square of the distance between two vectors using a distance-type. Most useful for Euclidean distance
    ///     in hot-loops due to lack of a square-root operation.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <param name="type">Type of distance to be calculated.</param>
    /// <returns>Square of the distance between the two vectors.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Distance type must be valid.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float DistanceSquared(Vector2D a, Vector2D b, Distance type = Math.Distance.Euclidean)
    {
        return type switch
        {
            Math.Distance.Euclidean => Vector2.DistanceSquared(a.Vector, b.Vector),
            Math.Distance.Manhattan => MathF.Pow(
                MathF.Abs(a.Vector.X - b.Vector.X) + MathF.Abs(a.Vector.Y - b.Vector.Y), 2F
            ),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    /// <summary>
    ///     Compute a linear interpolation of a vector with respect to a given weight along both axes.
    /// </summary>
    /// <param name="start">Start vector.</param>
    /// <param name="end">End vector.</param>
    /// <param name="weight">Weight for the interpolation function.</param>
    /// <returns>Linearly interpolated vector between the start and end.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2D LinearInterpolation(Vector2D start, Vector2D end, float weight) =>
        new(Vector2.Lerp(start.Vector, end.Vector, weight));

    #endregion

    #region Equality / Overrides

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Vector2D other) => Vector.X.Equals(other.Vector.X) && Vector.Y.Equals(other.Vector.Y);

    public override bool Equals(object? obj) => obj is Vector2D other && Equals(other);

    public override string ToString() => $"Vector2D(X: {Vector.X}, Y: {Vector.Y})";

    public override int GetHashCode() => Vector.GetHashCode();

    #endregion
}

/// <summary>
///     Forge's representation of a mutable SIMD 2D vector.
/// </summary>
public struct MutableVector2D : IEquatable<MutableVector2D>
{
    /// <summary>
    ///     Internal <see cref="Vector2" /> storage to enable SIMD operations.
    /// </summary>
    private Vector2 _vector;

    /// <summary>
    ///     Create a new vector using its components.
    /// </summary>
    /// <param name="x">X coordinate of the vector.</param>
    /// <param name="y">Y coordinate of the vector.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public MutableVector2D(float x, float y) => _vector = new(x, y);

    /// <summary>
    ///     Create a new vector using <see cref="Vector2" /> directly.
    /// </summary>
    /// <param name="vector"><see cref="Vector2" /> to convert into a Forge <c>MutableVector2D</c>.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public MutableVector2D(Vector2 vector) => _vector = vector;

    /// <summary>
    ///     X component of the 2D vector.
    /// </summary>
    public float X
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _vector.X;
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => _vector.X = value;
    }

    /// <summary>
    ///     Y component of the 2D vector.
    /// </summary>
    public float Y
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _vector.Y;
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        set => _vector.Y = value;
    }

    #region Conversions

    /// <summary>
    ///     Convert Forge <c>MutableVector2D</c> into a standard <see cref="Vector2" />.
    /// </summary>
    /// <param name="vector">Forge vector to convert.</param>
    /// <returns>Standard <see cref="Vector2" /> with the same components.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vector2(MutableVector2D vector) => vector._vector;

    /// <summary>
    ///     Convert a standard <see cref="Vector2" /> into a Forge <c>MutableVector2D</c>.
    /// </summary>
    /// <param name="vector">Standard vector to convert.</param>
    /// <returns>Forge <c>MutableVector2D</c> with the same components.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator MutableVector2D(Vector2 vector) => new(vector);

    /// <summary>
    ///     Convert a mutable <c>MutableVector2D</c> into an immutable <c>Vector2D</c>.
    /// </summary>
    /// <param name="vector">Mutable vector to convert.</param>
    /// <returns>Immutable vector with the same components.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Vector2D(MutableVector2D vector) => new(vector._vector);

    /// <summary>
    ///     Convert an immutable <c>Vector2D</c> into a mutable <c>MutableVector2D</c>.
    /// </summary>
    /// <param name="vector">Immutable vector to convert.</param>
    /// <returns>Mutable vector with the same components.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator MutableVector2D(Vector2D vector) => new(vector.X, vector.Y);

    #endregion

    #region Operators

    /// <summary>
    ///     Compute the sum of two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Summed vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static MutableVector2D operator +(MutableVector2D a, MutableVector2D b) => new(a._vector + b._vector);

    /// <summary>
    ///     Compute the sum of two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Summed vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static MutableVector2D operator +(MutableVector2D a, Vector2D b) => new(a._vector + b.Vector);

    /// <summary>
    ///     Compute the difference between two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Difference vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static MutableVector2D operator -(MutableVector2D a, MutableVector2D b) => new(a._vector - b._vector);

    /// <summary>
    ///     Compute the difference between two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Difference vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static MutableVector2D operator -(MutableVector2D a, Vector2D b) => new(a._vector - b.Vector);

    /// <summary>
    ///     Multiply a vector with a scalar.
    /// </summary>
    /// <param name="vector">Vector to multiply.</param>
    /// <param name="scalar">Scalar to multiply the vector by.</param>
    /// <returns>Vector multiplied by the scalar.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static MutableVector2D operator *(MutableVector2D vector, float scalar) => new(vector._vector * scalar);

    /// <summary>
    ///     Multiply a vector with a scalar.
    /// </summary>
    /// <param name="scalar">Scalar to multiply the vector by.</param>
    /// <param name="vector">Vector to multiply.</param>
    /// <returns>Vector multiplied by the scalar.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static MutableVector2D operator *(float scalar, MutableVector2D vector) => new(vector._vector * scalar);

    /// <summary>
    ///     Divide a vector by a scalar.
    /// </summary>
    /// <param name="vector">Vector to divide.</param>
    /// <param name="scalar">Scalar to divide the vector by.</param>
    /// <returns>Vector divided by the scalar.</returns>
    /// <exception cref="DivideByZeroException">Vectors cannot be divided by a zero scalar.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static MutableVector2D operator /(MutableVector2D vector, float scalar) => scalar == 0F
        ? throw new DivideByZeroException("Cannot divide a vector by zero.")
        : new(vector._vector / scalar);

    /// <summary>
    ///     Compute the dot product between two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Dot product of the two vectors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float operator *(MutableVector2D a, MutableVector2D b) => Vector2.Dot(a._vector, b._vector);

    /// <summary>
    ///     Compute the dot product between two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Dot product of the two vectors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float operator *(MutableVector2D a, Vector2D b) => Vector2.Dot(a._vector, b.Vector);

    /// <summary>
    ///     Compute the cross-product of two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Cross product of the two vectors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float operator ^(MutableVector2D a, MutableVector2D b) =>
        a._vector.X * b._vector.Y - a._vector.Y * b._vector.X;

    /// <summary>
    ///     Compute the cross-product of two vectors.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Cross product of the two vectors.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float operator ^(MutableVector2D a, Vector2D b) =>
        a._vector.X * b.Vector.Y - a._vector.Y * b.Vector.X;

    /// <summary>
    ///     Negate the vector.
    /// </summary>
    /// <param name="vector">Vector to negate.</param>
    /// <returns>Negation of the vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static MutableVector2D operator -(MutableVector2D vector) => new(-vector._vector);

    // ReSharper disable CompareOfFloatsByEqualityOperator
    /// <summary>
    ///     Check whether two vectors are equal. They are equal if they have equal X and Y components.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Whether the two vectors are equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(MutableVector2D a, MutableVector2D b) => a.X == b.X && a.Y == b.Y;
    // ReSharper restore CompareOfFloatsByEqualityOperator

    /// <summary>
    ///     Check whether the two vectors are not equal. They are not equal if they have dissimilar X or Y components.
    /// </summary>
    /// <param name="a">First vector.</param>
    /// <param name="b">Second vector.</param>
    /// <returns>Whether the two vectors are not equal.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(MutableVector2D a, MutableVector2D b) => !(a == b);

    #endregion

    #region Methods

    /// <summary>
    ///     Compute the length of the vector.
    /// </summary>
    /// <returns>Length, or magnitude of the vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Length() => _vector.Length();

    /// <summary>
    ///     Compute the squared length of the vector. Useful in hot-loops due to lack of a square-root operation.
    /// </summary>
    /// <returns>Square of the length, or magnitude of the vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float LengthSquared() => _vector.LengthSquared();

    /// <summary>
    ///     Compute the normal of the vector, i.e., set its length to 1 while preserving its direction.
    /// </summary>
    /// <returns>Normal of the vector.</returns>
    /// <exception cref="DivideByZeroException">Vectors of zero lengths cannot be normalized.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public MutableVector2D Normal()
    {
        float length = _vector.Length();
        return length == 0F
            ? throw new DivideByZeroException("Cannot normalize a vector of zero length.")
            : new(_vector / length);
    }

    /// <summary>
    ///     Normalize the vector itself, i.e., set its length to 1 while preserving its direction.
    /// </summary>
    /// <exception cref="DivideByZeroException">Vectors of zero lengths cannot be normalized.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Normalize()
    {
        float length = _vector.Length();
        if (length == 0F)
            throw new DivideByZeroException("Cannot normalize a vector of zero length.");

        _vector /= length;
    }

    /// <summary>
    ///     Compute the orthogonal to the given vector.
    /// </summary>
    /// <returns>Orthogonal vector.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public MutableVector2D Orthogonal() => new(_vector.Y, -_vector.X);

    /// <summary>
    ///     Orthogonalize the vector itself.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Orthogonalize()
    {
        _vector = new(_vector.Y, -_vector.X);
    }

    /// <summary>
    ///     Scale the vector itself to a given length while preserving its direction.
    /// </summary>
    /// <param name="scale">New length of the vector itself.</param>
    /// <exception cref="DivideByZeroException">Vectors of zero lengths cannot be scaled.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Scale(float scale)
    {
        float length = _vector.Length();
        if (length == 0F)
            throw new DivideByZeroException("Cannot scale a vector of zero length.");

        _vector *= scale / length;
    }

    /// <summary>
    ///     Scale a vector to a given length while preserving its direction.
    /// </summary>
    /// <param name="scale">New length of the vector.</param>
    /// <returns>Scaled vector with the given length and the same direction.</returns>
    /// <exception cref="DivideByZeroException">Vectors of zero lengths cannot be scaled.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public MutableVector2D ScaleTo(float scale)
    {
        float length = _vector.Length();
        return length == 0F
            ? throw new DivideByZeroException("Cannot scale a vector of zero length.")
            : new(_vector * (scale / length));
    }

    /// <summary>
    ///     Reflect the vector itself along the given normal to its direction.
    /// </summary>
    /// <param name="normal">Normal of the reflection.</param>
    /// <exception cref="DivideByZeroException">The normal must be normalized.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reflect(Vector2D normal)
    {
        if (!normal.IsNormalized())
            throw new DivideByZeroException("Cannot reflect a vector along a normal of invalid length.");

        float dot = Vector2.Dot(_vector, normal.Vector);
        _vector -= 2f * dot * normal.Vector;
    }

    /// <summary>
    ///     Reflect the vector along the given normal to its direction.
    /// </summary>
    /// <param name="normal">Normal of the reflection.</param>
    /// <returns>Reflected vector with respect to the normal.</returns>
    /// <exception cref="ArgumentException">The normal must be normalized.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public MutableVector2D ReflectTo(Vector2D normal) => !normal.IsNormalized()
        ? throw new DivideByZeroException("Cannot reflect a vector along a normal of invalid length.")
        : new(_vector - 2f * Vector2.Dot(_vector, normal.Vector) * normal.Vector);

    /// <summary>
    ///     Calculate the unsigned angle between one vector and another.
    /// </summary>
    /// <param name="to">Vector to which the angle is to be measured.</param>
    /// <returns>Unsigned angle between the two vectors in radians.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float Angle(Vector2D to)
    {
        float denominator = _vector.Length() * to.Vector.Length();
        if (denominator == 0F)
            return 0F;

        float cosine = Vector2.Dot(_vector, to.Vector) / denominator;
        float clampedCosine = MathF.Min(1F, MathF.Max(-1F, cosine));
        return MathF.Acos(clampedCosine);
    }

    /// <summary>
    ///     Check whether a vector is normalized or not.
    /// </summary>
    /// <param name="tolerance">Tolerance for the floating-point comparison for normality.</param>
    /// <returns>Whether the vector is normalized.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsNormalized(float tolerance = 0.0001F)
    {
        float lengthSquared = _vector.LengthSquared();
        float bound = 2F * tolerance + tolerance * tolerance;

        return MathF.Abs(lengthSquared - 1F) < bound;
    }

    #endregion

    #region Equality / Overrides

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(MutableVector2D other) => _vector.X.Equals(other._vector.X) && _vector.Y.Equals(other._vector.Y);

    public override bool Equals(object? obj) => obj is MutableVector2D other && Equals(other);

    public override string ToString() => $"MutableVector2D(X: {_vector.X}, Y: {_vector.Y})";

    public override int GetHashCode() => HashCode.Combine(_vector.X, _vector.Y);

    #endregion
}

/// <summary>
///     Provides static methods for common vector mathematical functions.
/// </summary>
public static class VectorMath
{
    /// <summary>
    ///     Returns the smaller of two vectors component-wise.
    /// </summary>
    /// <param name="x">The first vector to compare.</param>
    /// <param name="y">The second vector to compare.</param>
    /// <returns>The smaller of <c>x</c> and <c>y</c>.</returns>
    public static Vector2D Min(Vector2D x, Vector2D y) => new(MathF.Min(x.X, y.X), MathF.Min(x.Y, y.Y));

    /// <summary>
    ///     Returns the larger of two vectors component-wise.
    /// </summary>
    /// <param name="x">The first vector to compare.</param>
    /// <param name="y">The second vector to compare.</param>
    /// <returns>The larger of <c>x</c> and <c>y</c>.</returns>
    public static Vector2D Max(Vector2D x, Vector2D y) => new(MathF.Max(x.X, y.X), MathF.Max(x.Y, y.Y));

    /// <summary>
    ///     Clamp a vector to a given range.
    /// </summary>
    /// <param name="x">The vector to clamp.</param>
    /// <param name="min">The minimum bound of the clamping range.</param>
    /// <param name="max">The maximum bound of the clamping range.</param>
    /// <param name="type">Which clamping scheme to use.</param>
    /// <returns>The vector clamped to the given range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     The <c>min</c> must be lesser than or equal to the <c>max</c> on either
    ///     the components or the length based on which clamping scheme is used.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">The clamping scheme must be valid.</exception>
    public static Vector2D Clamp(Vector2D x, Vector2D min, Vector2D max, ClampType type = ClampType.ComponentWise)
    {
        switch (type)
        {
            case ClampType.ComponentWise:
            {
                if (min.X > max.X || min.Y > max.Y)
                    throw new ArgumentOutOfRangeException(nameof(min), min,
                        "Minimum bound cannot be greater than maximum bound on either component.");

                float resultX = MathF.Max(min.X, MathF.Min(max.X, x.X));
                float resultY = MathF.Max(min.Y, MathF.Min(max.Y, x.Y));
                return new(resultX, resultY);
            }

            case ClampType.LengthWise:
            {
                float xLength = x.Length();
                float minLength = min.Length();
                float maxLength = max.Length();

                if (minLength > maxLength)
                    throw new ArgumentOutOfRangeException(nameof(min), min,
                        "Minimum length cannot be greater than maximum length.");

                if (xLength < minLength)
                    return min;

                if (xLength > maxLength)
                    return max;

                return x;
            }

            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }
    }
}