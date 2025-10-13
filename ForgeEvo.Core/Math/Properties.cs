namespace ForgeEvo.Core.Math;

/// <summary>
///     Type of distance to be computed between any two vectors.
/// </summary>
public enum Distance
{
    Euclidean,
    Manhattan
}

/// <summary>
///     Type of clamp be to applied to a vector.
/// </summary>
public enum ClampType
{
    ComponentWise,
    LengthWise
}