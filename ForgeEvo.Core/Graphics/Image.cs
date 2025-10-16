using ForgeEvo.Core.Engine;
using ForgeEvo.Core.Math;

namespace ForgeEvo.Core.Graphics;

/// <summary>
///     Represents a <see cref="Sprite" /> that can be rendered to a <see cref="Display" /> via its
///     <see cref="ImageRenderer" /> along with position and scale.
/// </summary>
public struct Image : IRenderable, IDisposable
{
    /// <summary>
    ///     Internal sprite of the image.
    /// </summary>
    internal readonly Sprite Sprite;

    /// <summary>
    ///     Unique identifier of the sprite for quick reference.
    /// </summary>
    public readonly int SpriteId;

    /// <summary>
    ///     Position of the image on the display from the top-left.
    /// </summary>
    public Vector2D Position;

    /// <summary>
    ///     Scale of the image applied to the base sprite.
    /// </summary>
    public Vector2D Scale;

    /// <summary>
    ///     Rendering layer of the image.
    /// </summary>
    /// <remarks>Higher layers are rendered on top of lower layers.</remarks>
    public uint Layer;

    /// <summary>
    ///     Create a new image using an existing sprite referenced by its ID in the <see cref="SpriteRegistry" />.
    /// </summary>
    /// <param name="spriteId">ID of the sprite used by the image.</param>
    /// <param name="position">Position of the image.</param>
    /// <param name="scale">Scale of the image.</param>
    /// <param name="layer">Layer to render the image.</param>
    /// <exception cref="ArgumentException">The sprite ID must reference an existing sprite.</exception>
    public Image(int spriteId, Vector2D position, Vector2D scale, uint layer = 1U)
    {
        SpriteId = spriteId;
        Position = position;
        Scale = scale;
        Layer = layer;

        Sprite? rawSprite = SpriteRegistry.GetById(spriteId);
        Sprite = rawSprite ?? throw new ArgumentException($"Invalid sprite ID {spriteId}.");
    }

    /// <summary>
    ///     Create a new image directly from a sprite.
    /// </summary>
    /// <param name="sprite">Sprite to be used by the image.</param>
    /// <param name="position">Position of the image.</param>
    /// <param name="scale">Scale of the image.</param>
    /// <param name="layer">Layer to render the image.</param>
    public Image(Sprite sprite, Vector2D position, Vector2D scale, uint layer = 1U)
    {
        SpriteId = sprite.Id;
        Position = position;
        Scale = scale;
        Sprite = sprite;
        Layer = layer;
    }

    /// <summary>
    ///     Size of the image taking into account the sprite size and image scaling.
    /// </summary>
    public Size2D Size => new(
        System.Math.Abs(Sprite.Size.Width * Scale.X), System.Math.Abs(Sprite.Size.Height * Scale.Y)
    );

    #region IDisposable Members

    public void Dispose()
    {
        Sprite.Dispose();
    }

    #endregion

    public void Enqueue()
    {
        if (!Display.Instance.Renderer.TryEnqueue(this))
            throw new InvalidOperationException("Master renderer does not have a sprite renderer.");
    }

    public override string ToString() => $"Image(Sprite: {Sprite}, Position: {Position}, Scale: {Scale})";
}