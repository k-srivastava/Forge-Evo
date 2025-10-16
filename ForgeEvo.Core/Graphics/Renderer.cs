using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using ForgeEvo.Core.Math;
using JetBrains.Annotations;
using Veldrid;

namespace ForgeEvo.Core.Graphics;

/// <summary>
///     Generic interface for a renderable item.
/// </summary>
public interface IRenderable
{
    /// <summary>
    ///     Enqueue the item to its corresponding renderer's render queue.
    /// </summary>
    void Enqueue();
}

/// <summary>
///     Generic interface for a Forge renderer.
/// </summary>
public interface IRenderer : IDisposable
{
    /// <summary>
    ///     Render the contents of the render queue to its display of a given size.
    /// </summary>
    /// <param name="commandList">List of commands to be followed during the render.</param>
    /// <param name="display">Size of the display.</param>
    void Render(CommandList commandList, Size2D display);

    /// <summary>
    ///     Create a default renderer of the given type.
    /// </summary>
    /// <param name="device">Graphics device of the renderer's parent.</param>
    /// <typeparam name="TRenderer">Renderer type to instantiate.</typeparam>
    /// <typeparam name="TItem">Renderer's corresponding render item type.</typeparam>
    /// <returns>Default instance of the specified renderer.</returns>
    static TRenderer CreateDefault<TRenderer, TItem>(GraphicsDevice device)
        where TRenderer : IRenderer<TItem, TRenderer> where TItem : IRenderable => TRenderer.CreateDefault(device);
}

/// <summary>
///     Generic interface for a Forge renderer with its given render item type.
/// </summary>
/// <typeparam name="TRenderItem">Type of the item the renderer renders.</typeparam>
/// <typeparam name="TSelf">Type of the renderer itself.</typeparam>
/// <remarks>
///     The interface requires <c>TSelf</c> for reflection to enforce <c>CreateDefault</c> as an interface method at
///     compile-time.
/// </remarks>
public interface IRenderer<in TRenderItem, out TSelf> : IRenderer
    where TRenderItem : IRenderable
    where TSelf : IRenderer<TRenderItem, TSelf>
{
    /// <summary>
    ///     Maximum queue size of the renderer.
    /// </summary>
    static abstract uint MaxRenderQueueSize { get; }

    /// <summary>
    ///     Create a default instance of the renderer.
    /// </summary>
    /// <param name="device">Graphics device of the renderer's parent.</param>
    /// <returns>Default instance of the renderer.</returns>
    static abstract TSelf CreateDefault(GraphicsDevice device);

    /// <summary>
    ///     Enqueue a render item to the renderer's render queue.
    /// </summary>
    /// <param name="item">Item to render.</param>
    void Enqueue(TRenderItem item);
}

/// <summary>
///     Master renderer containing all the active renderers for the game.
/// </summary>
public sealed class MasterRenderer : IRenderer
{
    /// <summary>
    ///     Image renderer.
    /// </summary>
    private readonly ImageRenderer? _imageRenderer;

    /// <summary>
    ///     List of all the renderers.
    /// </summary>
    private readonly IRenderer[] _renderers;

    /// <summary>
    ///     Shape renderer.
    /// </summary>
    private readonly ShapeRenderer? _shapeRenderer;

    /// <summary>
    ///     Create a new primary renderer with the given renderers.
    /// </summary>
    /// <param name="renderers">List of all child renderers.</param>
    public MasterRenderer(params IRenderer[] renderers)
    {
        _renderers = renderers;

        foreach (IRenderer renderer in renderers)
        {
            switch (renderer)
            {
                case ImageRenderer imageRenderer:
                    _imageRenderer = imageRenderer;
                    break;

                case ShapeRenderer shapeRenderer:
                    _shapeRenderer = shapeRenderer;
                    break;
            }
        }
    }

    #region IRenderer Members

    public void Render(CommandList commandList, Size2D display)
    {
        foreach (IRenderer renderer in _renderers)
            renderer.Render(commandList, display);
    }

    public void Dispose()
    {
        foreach (IRenderer renderer in _renderers)
            renderer.Dispose();
    }

    #endregion

    /// <summary>
    ///     Create a default primary renderer with default instances of every renderer.
    /// </summary>
    /// <param name="device">Graphics device of the renderer's parent.</param>
    /// <returns>New master renderer.</returns>
    public static MasterRenderer CreateDefault(GraphicsDevice device) => new(
        ImageRenderer.CreateDefault(device),
        ShapeRenderer.CreateDefault(device)
    );

    /// <summary>
    ///     Attempt to enqueue a renderable item to the renderer's render queue by dispatching it to the relevant child
    ///     renderer if it exists.
    /// </summary>
    /// <param name="renderable">Render item to enqueue.</param>
    /// <returns><c>true</c> if the item could be added to the relevant renderer, otherwise <c>false</c>.</returns>
    public bool TryEnqueue(IRenderable renderable)
    {
        switch (renderable)
        {
            case Image image:
                _imageRenderer?.Enqueue(image);
                return true;

            case IShape shape:
                _shapeRenderer?.Enqueue(shape);
                return true;
        }

        return false;
    }
}

/// <summary>
///     Shape renderer that renders <see cref="IShape" />s.
/// </summary>
/// <param name="device">Graphics device of the renderer's parent.</param>
/// <param name="pipeline">Render pipeline to be followed.</param>
/// <param name="resourceLayout">Resource layout of the <c>pipeline</c>.</param>
/// <param name="transformBuffer">Transform object buffer to hold transform data.</param>
public sealed class ShapeRenderer(
    GraphicsDevice device,
    Pipeline pipeline,
    ResourceLayout resourceLayout,
    DeviceBuffer transformBuffer
) : IRenderer<IShape, ShapeRenderer>
{
    /// <summary>
    ///     Index object buffer to hold vertex orders of all the shapes, updated every render cycle.
    /// </summary>
    private readonly DeviceBuffer _dynamicIndexBuffer = device.ResourceFactory.CreateBuffer(new(
        sizeof(ushort) * MaxTotalIndices,
        BufferUsage.IndexBuffer | BufferUsage.Dynamic
    ));

    /// <summary>
    ///     Vertex object buffer to hold vertex positions of all the shapes, updated every render cycle.
    /// </summary>
    private readonly DeviceBuffer _dynamicVertexBuffer = device.ResourceFactory.CreateBuffer(new(
        sizeof(float) * (2 + 4) * MaxTotalVertices,
        BufferUsage.VertexBuffer | BufferUsage.Dynamic
    ));

    /// <summary>
    ///     Vertex orders of all the shapes to be rendered.
    /// </summary>
    private readonly ushort[] _indices = new ushort[MaxTotalIndices];

    /// <summary>
    ///     List of all shapes to be rendered sorted by their layers.
    /// </summary>
    private readonly List<IShape> _sortedShapes = new((int)MaxRenderQueueSize);

    /// <summary>
    ///     Vertices of all the shapes to be rendered.
    /// </summary>
    private readonly Vertex[] _vertices = new Vertex[MaxTotalVertices];

    /// <summary>
    ///     Reusable resource set for shape rendering to avoid allocation per frame.
    /// </summary>
    private ResourceSet? _resourceSet;

    /// <summary>
    ///     Initialize the cache of circle angles.
    /// </summary>
    static ShapeRenderer()
    {
        uint[] commonSegments = [3, 8, 16, 32, 64];
        foreach (uint segments in commonSegments)
        {
            var angles = new (float cos, float sin)[segments + 1];
            for (uint i = 0; i <= segments; i++)
            {
                float angle = 2 * MathF.PI * i / segments;
                angles[i] = (MathF.Cos(angle), MathF.Sin(angle));
            }

            CircleAngleCache[segments] = angles;
        }
    }

    /// <summary>
    ///     Maximum number of shape vertices that can be rendered at once.
    /// </summary>
    private static uint MaxTotalVertices => MaxCircleVertices + MaxRectangleVertices + MaxTriangleVertices;

    /// <summary>
    ///     Maximum shape indices corresponding to the vertices that can be rendered at once.
    /// </summary>
    private static uint MaxTotalIndices => MaxCircleIndices + MaxRectangleIndices + MaxTriangleIndices;

    #region IRenderer<IShape,ShapeRenderer> Members

    public static uint MaxRenderQueueSize =>
        MaxRectangleRenderQueueSize + MaxCircleRenderQueueSize + MaxTriangleRenderQueueSize;

    public static ShapeRenderer CreateDefault(GraphicsDevice device)
    {
        DeviceBuffer transformBuffer = device.ResourceFactory.CreateBuffer(new(
            sizeof(float) * 4 * 4, BufferUsage.UniformBuffer | BufferUsage.Dynamic
        ));

        ResourceLayout resourceLayout = device.ResourceFactory.CreateResourceLayout(new(
            new ResourceLayoutElementDescription("transform", ResourceKind.UniformBuffer, ShaderStages.Vertex)
        ));

        Shader vertexShader =
            RendererUtils.LoadShader(device, "Graphics/Shaders/shape.vert.hlsl", ShaderStages.Vertex);
        Shader fragmentShader =
            RendererUtils.LoadShader(device, "Graphics/Shaders/shape.frag.hlsl", ShaderStages.Fragment);

        var pipelineDescription = new GraphicsPipelineDescription
        {
            BlendState = BlendStateDescription.SingleAlphaBlend,
            DepthStencilState = DepthStencilStateDescription.Disabled,
            RasterizerState = RasterizerStateDescription.CullNone,
            PrimitiveTopology = PrimitiveTopology.TriangleList,
            ResourceLayouts = [resourceLayout],
            ShaderSet = new(
                [
                    new(
                        new VertexElementDescription(
                            "position", VertexElementSemantic.Position, VertexElementFormat.Float2
                        ),
                        new VertexElementDescription(
                            "color", VertexElementSemantic.Color, VertexElementFormat.Float4
                        )
                    )
                ],
                [vertexShader, fragmentShader]
            ),
            Outputs = device.MainSwapchain.Framebuffer.OutputDescription
        };

        Pipeline pipeline = device.ResourceFactory.CreateGraphicsPipeline(pipelineDescription);

        return new(device, pipeline, resourceLayout, transformBuffer);
    }

    public void Render(CommandList commandList, Size2D display)
    {
        bool hasShapes = _circleRenderQueue.Count > 0 || _rectangleRenderQueue.Count > 0 ||
                         _triangleRenderQueue.Count > 0;
        if (!hasShapes)
            return;

        commandList.SetPipeline(pipeline);

        Matrix4x4 screenToNdc = CreateTransform(display);
        commandList.UpdateBuffer(transformBuffer, 0, ref screenToNdc);

        _resourceSet ??= device.ResourceFactory.CreateResourceSet(new(resourceLayout, transformBuffer));
        commandList.SetGraphicsResourceSet(0, _resourceSet);

        _sortedShapes.Clear();

        while (_circleRenderQueue.Count > 0)
            _sortedShapes.Add(_circleRenderQueue.Dequeue());

        while (_rectangleRenderQueue.Count > 0)
            _sortedShapes.Add(_rectangleRenderQueue.Dequeue());

        while (_triangleRenderQueue.Count > 0)
            _sortedShapes.Add(_triangleRenderQueue.Dequeue());

        _sortedShapes.Sort((a, b) => a.Layer.CompareTo(b.Layer));

        var vertexCount = 0;
        var indexCount = 0;
        ushort vertexOffset = 0;

        foreach (IShape shape in _sortedShapes)
        {
            switch (shape)
            {
                case Circle circle:
                    RenderCircle(circle, ref vertexCount, ref indexCount, ref vertexOffset, display);
                    break;

                case Rectangle rectangle:
                    RenderRectangle(rectangle, ref vertexCount, ref indexCount, ref vertexOffset, display);
                    break;

                case Triangle triangle:
                    RenderTriangle(triangle, ref vertexCount, ref indexCount, ref vertexOffset, display);
                    break;
            }
        }

        if (indexCount > 0)
        {
            commandList.UpdateBuffer(_dynamicVertexBuffer, 0, _vertices.AsSpan(0, vertexCount));
            commandList.UpdateBuffer(_dynamicIndexBuffer, 0, _indices.AsSpan(0, indexCount));

            commandList.SetVertexBuffer(0, _dynamicVertexBuffer);
            commandList.SetIndexBuffer(_dynamicIndexBuffer, IndexFormat.UInt16);

            commandList.DrawIndexed((uint)indexCount, 1, 0, 0, 0);
        }
    }

    public void Enqueue(IShape item)
    {
        switch (item)
        {
            case Circle when _circleRenderQueue.Count >= MaxCircleRenderQueueSize:
                throw new InvalidOperationException("Circle render queue is full.");

            case Circle circle:
                _circleRenderQueue.Enqueue(circle);
                break;

            case Rectangle when _rectangleRenderQueue.Count >= MaxRectangleRenderQueueSize:
                throw new InvalidOperationException("Rectangle render queue is full.");

            case Rectangle rectangle:
                _rectangleRenderQueue.Enqueue(rectangle);
                break;

            case Triangle when _triangleRenderQueue.Count >= MaxTriangleRenderQueueSize:
                throw new InvalidOperationException("Triangle render queue is full.");

            case Triangle triangle:
                _triangleRenderQueue.Enqueue(triangle);
                break;
        }
    }

    public void Dispose()
    {
        pipeline.Dispose();
        resourceLayout.Dispose();

        _dynamicVertexBuffer.Dispose();
        _dynamicIndexBuffer.Dispose();

        transformBuffer.Dispose();

        _resourceSet?.Dispose();
    }

    #endregion

    /// <summary>
    ///     Calculate the transform matrix for a given <see cref="IShape" />.
    /// </summary>
    /// <param name="display">Size of the display to which the shape is rendered.</param>
    /// <returns>Transform matrix of the shape used in the fragment shader.</returns>
    private static Matrix4x4 CreateTransform(Size2D display) =>
        Matrix4x4.CreateScale(2F / display.Width, -2F / display.Height, 1)
        * Matrix4x4.CreateTranslation(-1, 1, 0);

    #region Nested type: Vertex

    /// <summary>
    ///     Vertex of each <see cref="IShape" /> rendered to the display.
    /// </summary>
    /// <param name="Position">Position of the vertex.</param>
    /// <param name="Color">Color of the vertex.</param>
    private readonly record struct Vertex([UsedImplicitly] Vector2 Position, Vector4 Color);

    #endregion

    #region Circle Pipeline

    /// <summary>
    ///     Queue of circles to be rendered.
    /// </summary>
    private readonly Queue<Circle> _circleRenderQueue = new();

    /// <summary>
    ///     Maximum queue size of the circle render queue.
    /// </summary>
    public static uint MaxCircleRenderQueueSize => 128;

    /// <summary>
    ///     Maximum circle vertices that can be rendered at once.
    /// </summary>
    private static uint MaxCircleVertices => MaxCircleRenderQueueSize * (Circle.MaxSegments + 2);

    /// <summary>
    ///     Maximum circle indices corresponding to the vertices that can be rendered at once.
    /// </summary>
    private static uint MaxCircleIndices => MaxCircleRenderQueueSize * Circle.MaxSegments * 3;

    /// <summary>
    ///     Cache of circle angles for a given number of segments.
    /// </summary>
    private static readonly Dictionary<uint, (float cos, float sin)[]> CircleAngleCache = [];

    /// <summary>
    ///     Get the cached circle angle values for a given number of segments. Update the cache if it doesn't already exist.
    /// </summary>
    /// <param name="segments">Number of circle segments to retrieve the angles for.</param>
    /// <returns>Get the angle values for the circle.</returns>
    private static (float cos, float sin)[] GetCircleAngles(uint segments)
    {
        if (CircleAngleCache.TryGetValue(segments, out (float cos, float sin)[]? cached))
            return cached;

        var angles = new (float cos, float sin)[segments + 1];
        for (uint i = 0; i <= segments; i++)
        {
            float angle = 2 * MathF.PI * i / segments;
            angles[i] = (MathF.Cos(angle), MathF.Sin(angle));
        }

        CircleAngleCache[segments] = angles;
        return angles;
    }


    /// <summary>
    ///     Render a circle.
    /// </summary>
    /// <param name="circle">Circle to render.</param>
    /// <param name="vertexCount">Current vertex count in the <c>_vertices</c> array.</param>
    /// <param name="indexCount">Current index count in the <c>_indices</c> array.</param>
    /// <param name="vertexOffset">Current vertex offset for the <c>_indices</c> array.</param>
    /// <param name="display">Size of the display to which the circle is rendered.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RenderCircle(
        Circle circle, ref int vertexCount, ref int indexCount, ref ushort vertexOffset, Size2D display
    )
    {
        if (!circle.IsVisible(display))
            return;

        var color = circle.Color.ToVector4();
        _vertices[vertexCount++] = new(circle.Center, color);

        (float cos, float sin)[] angles = GetCircleAngles(circle.Segments);
        for (uint i = 0; i <= circle.Segments; i++)
        {
            _vertices[vertexCount++] = new(
                new(
                    circle.Center.X + angles[i].cos * circle.Radius,
                    circle.Center.Y + angles[i].sin * circle.Radius
                ),
                color
            );
        }

        for (ushort i = 1; i <= circle.Segments; i++)
        {
            _indices[indexCount++] = vertexOffset;
            _indices[indexCount++] = (ushort)(vertexOffset + i);
            _indices[indexCount++] = (ushort)(vertexOffset + i + 1);
        }

        vertexOffset += (ushort)(circle.Segments + 2);
    }

    #endregion

    #region Rectangle Pipeline

    /// <summary>
    ///     Queue of rectangles to be rendered.
    /// </summary>
    private readonly Queue<Rectangle> _rectangleRenderQueue = new();

    /// <summary>
    ///     Maximum queue size of the rectangle render queue.
    /// </summary>
    public static uint MaxRectangleRenderQueueSize => 128;

    /// <summary>
    ///     Maximum rectangle vertices that can be rendered at once.
    /// </summary>
    private static uint MaxRectangleVertices => MaxRectangleRenderQueueSize * 4;

    /// <summary>
    ///     Maximum rectangle indices corresponding to the vertices that can be rendered at once.
    /// </summary>
    private static uint MaxRectangleIndices => MaxRectangleRenderQueueSize * 6;

    /// <summary>
    ///     Render a rectangle.
    /// </summary>
    /// <param name="rectangle">Rectangle to render.</param>
    /// <param name="vertexCount">Current vertex count in the <c>_vertices</c> array.</param>
    /// <param name="indexCount">Current index count in the <c>_indices</c> array.</param>
    /// <param name="vertexOffset">Current vertex offset for the <c>_indices</c> array.</param>
    /// <param name="display">Size of the display to which the rectangle is rendered.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RenderRectangle(
        Rectangle rectangle, ref int vertexCount, ref int indexCount, ref ushort vertexOffset, Size2D display
    )
    {
        if (!rectangle.IsVisible(display))
            return;

        var color = rectangle.Color.ToVector4();
        Vector2D[] corners = rectangle.Geometry.Corners;

        foreach (Vector2D corner in corners)
            _vertices[vertexCount++] = new(corner, color);

        _indices[indexCount++] = vertexOffset;
        _indices[indexCount++] = (ushort)(vertexOffset + 1);
        _indices[indexCount++] = (ushort)(vertexOffset + 2);

        _indices[indexCount++] = vertexOffset;
        _indices[indexCount++] = (ushort)(vertexOffset + 2);
        _indices[indexCount++] = (ushort)(vertexOffset + 3);

        vertexOffset += 4;
    }

    #endregion

    #region Triangle Pipeline

    /// <summary>
    ///     Queue of triangles to be rendered.
    /// </summary>
    private readonly Queue<Triangle> _triangleRenderQueue = new();

    /// <summary>
    ///     Maximum queue size of the triangle render queue.
    /// </summary>
    public static uint MaxTriangleRenderQueueSize => 128;

    /// <summary>
    ///     Maximum triangle vertices that can be rendered at once.
    /// </summary>
    private static uint MaxTriangleVertices => MaxTriangleRenderQueueSize * 3;

    /// <summary>
    ///     Maximum triangle indices corresponding to the vertices that can be rendered at once.
    /// </summary>
    private static uint MaxTriangleIndices => MaxTriangleRenderQueueSize * 3;

    /// <summary>
    ///     Render a triangle.
    /// </summary>
    /// <param name="triangle">Triangle to render.</param>
    /// <param name="vertexCount">Current vertex count in the <c>_vertices</c> array.</param>
    /// <param name="indexCount">Current index count in the <c>_indices</c> array.</param>
    /// <param name="vertexOffset">Current vertex offset for the <c>_indices</c> array.</param>
    /// <param name="display">Size of the display to which the triangle is rendered.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RenderTriangle(
        Triangle triangle, ref int vertexCount, ref int indexCount, ref ushort vertexOffset, Size2D display
    )
    {
        if (!triangle.IsVisible(display))
            return;

        var color = triangle.Color.ToVector4();
        Vector2D[] corners = triangle.Geometry.Corners;

        foreach (Vector2D corner in corners)
            _vertices[vertexCount++] = new(corner, color);

        _indices[indexCount++] = vertexOffset;
        _indices[indexCount++] = (ushort)(vertexOffset + 1);
        _indices[indexCount++] = (ushort)(vertexOffset + 2);

        vertexOffset += 3;
    }

    #endregion
}

/// <summary>
///     Image renderer that renders raw <see cref="Sprite" />s from <see cref="Image" />s.
/// </summary>
/// <param name="device">Graphics device of the renderer's parent.</param>
/// <param name="pipeline">Render pipeline to be followed.</param>
/// <param name="resourceLayout">Resource layout of the <c>pipeline</c>.</param>
/// <param name="sampler">Texture sampler of the renderer.</param>
/// <param name="vertexBuffer">Vertex object buffer to hold vertex positions.</param>
/// <param name="indexBuffer">Index object buffer to hold vertex order.</param>
/// <param name="transformBuffer">Transform object buffer to hold transform data.</param>
public sealed class ImageRenderer(
    in GraphicsDevice device,
    Pipeline pipeline,
    ResourceLayout resourceLayout,
    Sampler sampler,
    DeviceBuffer vertexBuffer,
    DeviceBuffer indexBuffer,
    DeviceBuffer transformBuffer
) : IRenderer<Image, ImageRenderer>
{
    /// <summary>
    ///     Queue of images to be rendered.
    /// </summary>
    private readonly Queue<Image> _renderQueue = new();

    /// <summary>
    ///     Cache of resource sets for each texture view.
    /// </summary>
    private readonly ResourceSetCache _resourceSetCache = new(device, sampler, resourceLayout, transformBuffer);

    /// <summary>
    ///     Cache of images for each texture view.
    /// </summary>
    private readonly Dictionary<TextureView, List<Image>> _textureGroup = [];

    /// <summary>
    ///     Transform matrices for each texture view.
    /// </summary>
    private readonly Matrix4x4[] _transformMatrices = new Matrix4x4[MaxRenderQueueSize];

    #region IRenderer<Image,ImageRenderer> Members

    public static uint MaxRenderQueueSize => 128;

    public static ImageRenderer CreateDefault(GraphicsDevice device)
    {
        Vertex[] vertices =
        [
            new(new(-1, -1), new(0, 1)),
            new(new(1, -1), new(1, 1)),
            new(new(1, 1), new(1, 0)),
            new(new(-1, 1), new(0, 0))
        ];

        DeviceBuffer vertexBuffer = device.ResourceFactory.CreateBuffer(new(
            (uint)(Unsafe.SizeOf<Vertex>() * vertices.Length),
            BufferUsage.VertexBuffer
        ));

        device.UpdateBuffer(vertexBuffer, 0, vertices);

        ushort[] indices = [0, 1, 2, 2, 3, 0];

        DeviceBuffer indexBuffer = device.ResourceFactory.CreateBuffer(new(
            (uint)(sizeof(ushort) * indices.Length),
            BufferUsage.IndexBuffer
        ));

        device.UpdateBuffer(indexBuffer, 0, indices);

        DeviceBuffer transformBuffer = device.ResourceFactory.CreateBuffer(new(
            sizeof(float) * 4 * 4 * MaxRenderQueueSize,
            BufferUsage.UniformBuffer | BufferUsage.Dynamic
        ));

        Sampler sampler = device.ResourceFactory.CreateSampler(new(
            SamplerAddressMode.Clamp, SamplerAddressMode.Clamp, SamplerAddressMode.Clamp,
            SamplerFilter.MinLinear_MagLinear_MipLinear, null, 1, 0, 0, 0, SamplerBorderColor.TransparentBlack
        ));

        ResourceLayout resourceLayout = device.ResourceFactory.CreateResourceLayout(new(
            new ResourceLayoutElementDescription("transform", ResourceKind.UniformBuffer, ShaderStages.Vertex),
            new ResourceLayoutElementDescription("texture2d", ResourceKind.TextureReadOnly, ShaderStages.Fragment),
            new ResourceLayoutElementDescription("current_sampler_state", ResourceKind.Sampler, ShaderStages.Fragment)
        ));

        Shader vertexShader = RendererUtils.LoadShader(
            device, "Graphics/Shaders/image.vert.hlsl", ShaderStages.Vertex
        );

        Shader fragmentShader = RendererUtils.LoadShader(
            device, "Graphics/Shaders/image.frag.hlsl", ShaderStages.Fragment
        );

        var pipelineDescription = new GraphicsPipelineDescription
        {
            BlendState = BlendStateDescription.SingleAlphaBlend,
            DepthStencilState = DepthStencilStateDescription.Disabled,
            RasterizerState = RasterizerStateDescription.CullNone,
            PrimitiveTopology = PrimitiveTopology.TriangleList,
            ResourceLayouts = [resourceLayout],
            ShaderSet = new(
                [
                    new(
                        new VertexElementDescription(
                            "position", VertexElementSemantic.Position, VertexElementFormat.Float2
                        ),
                        new VertexElementDescription(
                            "texture_coordinate", VertexElementSemantic.TextureCoordinate, VertexElementFormat.Float2
                        )
                    )
                ],
                [vertexShader, fragmentShader]
            ),
            Outputs = device.MainSwapchain.Framebuffer.OutputDescription
        };

        Pipeline pipeline = device.ResourceFactory.CreateGraphicsPipeline(pipelineDescription);

        return new(device, pipeline, resourceLayout, sampler, vertexBuffer, indexBuffer, transformBuffer);
    }

    public void Render(CommandList commandList, Size2D display)
    {
        if (_renderQueue.Count == 0)
            return;

        commandList.SetPipeline(pipeline);
        commandList.SetVertexBuffer(0, vertexBuffer);
        commandList.SetIndexBuffer(indexBuffer, IndexFormat.UInt16);

        foreach (List<Image> list in _textureGroup.Values)
            list.Clear();

        List<Image> sortedRenderQueue = _renderQueue.ToList();
        sortedRenderQueue.Sort((a, b) => a.Layer.CompareTo(b.Layer));
        _renderQueue.Clear();

        foreach (Image image in sortedRenderQueue)
        {
            TextureView textureView = image.Sprite.TextureView;

            if (!_textureGroup.TryGetValue(textureView, out List<Image>? images))
            {
                images = new(32);
                _textureGroup[textureView] = images;
            }

            images.Add(image);
        }

        foreach ((TextureView textureView, List<Image> images) in _textureGroup)
        {
            ResourceSet resourceSet = _resourceSetCache.GetOrCreate(textureView);
            commandList.SetGraphicsResourceSet(0, resourceSet);

            Parallel.For(
                0, images.Count,
                new()
                {
                    MaxDegreeOfParallelism = System.Math.Min(4, Environment.ProcessorCount)
                },
                i =>
                {
                    Image image = images[i];
                    Size2D size = image.Size;

                    Vector2D scale = new(
                        size.Width * (image.Scale.X < 0 ? -1 : 1),
                        size.Height * (image.Scale.Y < 0 ? -1 : 1)
                    );

                    _transformMatrices[i] = CreateImageTransform(image.Position, scale, display);
                }
            );

            commandList.UpdateBuffer(transformBuffer, 0, _transformMatrices.AsSpan(0, images.Count));
            commandList.DrawIndexed(6, (uint)images.Count, 0, 0, 0);
        }

        _resourceSetCache.CleanUp();
    }

    public void Enqueue(Image item)
    {
        if (_renderQueue.Count >= MaxRenderQueueSize)
            throw new InvalidOperationException("Image render queue is full.");

        _renderQueue.Enqueue(item);
    }

    public void Dispose()
    {
        pipeline.Dispose();
        resourceLayout.Dispose();
        _resourceSetCache.Dispose();
        sampler.Dispose();
        vertexBuffer.Dispose();
        indexBuffer.Dispose();
        transformBuffer.Dispose();
    }

    #endregion

    /// <summary>
    ///     Calculate the transform matrix for a given <see cref="Sprite" />.
    /// </summary>
    /// <param name="position">Position of the sprite on the display.</param>
    /// <param name="scale">Scale of the sprite.</param>
    /// <param name="display">Size of the display to which the sprite is rendered.</param>
    /// <returns>Transform matrix of the sprite used in the fragment shader.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Matrix4x4 CreateImageTransform(Vector2D position, Vector2D scale, Size2D display)
    {
        float scaleX = scale.X / display.Width;
        float scaleY = scale.Y / display.Height;

        float translationX = position.X / display.Width * 2 - 1 + scaleX;
        float translationY = 1 - position.Y / display.Height * 2 - scaleY;

        return new(
            scaleX, 0, 0, 0,
            0, scaleY, 0, 0,
            0, 0, 1, 0,
            translationX, translationY, 0, 1
        );
    }

    #region Nested type: Vertex

    /// <summary>
    ///     Vertex of each <see cref="Image" /> rendered to the display.
    /// </summary>
    /// <param name="Position">Position of the vertex.</param>
    /// <param name="TextureCoordinate">UV texture coordinate of the vertex.</param>
    private readonly record struct Vertex([UsedImplicitly] Vector2D Position, Vector2D TextureCoordinate);

    #endregion
}

/// <summary>
///     Collection of utility functions for rendering.
/// </summary>
file static class RendererUtils
{
    /// <summary>
    ///     Load an HLSL shader from a file.
    /// </summary>
    /// <param name="device">Graphics device to load the shader into.</param>
    /// <param name="sourcePath">Source path of the shader to load.</param>
    /// <param name="stage">Stage of the shader: vertex, fragment, compute, etc.</param>
    /// <param name="entryPoint">Execution entry point of the shader, usually the <c>main</c> function.</param>
    /// <returns>Loaded shader attached to the <c>device</c>.</returns>
    /// <exception cref="FileNotFoundException">The <c>sourcePath</c> must lead to a valid existing file.</exception>
    internal static Shader LoadShader(
        GraphicsDevice device, string sourcePath, ShaderStages stage, string entryPoint = "main"
    )
    {
        if (!File.Exists(sourcePath))
            throw new FileNotFoundException("Shader file not found.", sourcePath);

        string shaderSource = File.ReadAllText(sourcePath);
        return device.ResourceFactory.CreateShader(new(stage, Encoding.UTF8.GetBytes(shaderSource), entryPoint));
    }
}

/// <summary>
///     Cache for <see cref="ResourceSet" />s mapped to <see cref="TextureView" />s.
/// </summary>
/// <param name="device">Graphics device of the renderer.</param>
/// <param name="sampler">Texture sampler of the renderer.</param>
/// <param name="resourceLayout">Resource layout of the renderer's pipeline.</param>
/// <param name="transformBuffer">Transform buffer for the texture view.</param>
internal sealed class ResourceSetCache(
    GraphicsDevice device,
    Sampler sampler,
    ResourceLayout resourceLayout,
    DeviceBuffer transformBuffer
) : IDisposable
{
    /// <summary>
    ///     Mapping of texture views to resource sets and when they were last used.
    /// </summary>
    private readonly Dictionary<TextureView, (ResourceSet ResourceSet, int LastUsedFrame)> _cache = [];

    /// <summary>
    ///     Current game frame.
    /// </summary>
    private int _currentFrame;

    #region IDisposable Members

    public void Dispose()
    {
        foreach ((ResourceSet ResourceSet, int) cached in _cache.Values)
            cached.ResourceSet.Dispose();
        _cache.Clear();
    }

    #endregion

    /// <summary>
    ///     Try to retrieve the resource set for a given texture view from the cache. If the cache misses, it is created and
    ///     cached.
    /// </summary>
    /// <param name="textureView">Texture view whose given resource set it to be retrieved.</param>
    /// <returns>Resource set corresponding to the given texture view.</returns>
    public ResourceSet GetOrCreate(TextureView textureView)
    {
        _currentFrame++;

        if (_cache.TryGetValue(textureView, out (ResourceSet ResourceSet, int) cached))
        {
            _cache[textureView] = (cached.ResourceSet, _currentFrame);
            return cached.ResourceSet;
        }

        ResourceSet resourceSet = device.ResourceFactory.CreateResourceSet(new(
            resourceLayout,
            transformBuffer,
            textureView,
            sampler
        ));

        _cache[textureView] = (resourceSet, _currentFrame);
        return resourceSet;
    }

    /// <summary>
    ///     Clean up recently unused resource sets from the cache.
    /// </summary>
    /// <param name="framesUnseenThreshold">Number of frames before the cache entry is evicted.</param>
    /// <remarks>
    ///     Recently unused resource sets are those that have not been queried for in the last
    ///     <c>framesUnseenThreshold</c> frames.
    /// </remarks>
    public void CleanUp(int framesUnseenThreshold = 300)
    {
        List<TextureView> keysToRemove = [];
        keysToRemove.AddRange(
            from kvp in _cache
            where _currentFrame - kvp.Value.LastUsedFrame > framesUnseenThreshold
            select kvp.Key
        );

        foreach (TextureView key in keysToRemove)
        {
            _cache[key].ResourceSet.Dispose();
            _cache.Remove(key);
        }
    }
}