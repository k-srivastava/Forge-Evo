using ForgeEvo.Core.Graphics;
using ForgeEvo.Core.Math;
using Veldrid;
using Veldrid.Sdl2;
using Veldrid.StartupUtilities;

namespace ForgeEvo.Core.Engine;

/// <summary>
///     Core display class for the game.
/// </summary>
public class Display : IDisposable
{
    /// <summary>
    ///     Veldrid command list.
    /// </summary>
    private readonly CommandList _commandList;

    /// <summary>
    ///     Veldrid graphics device.
    /// </summary>
    internal readonly GraphicsDevice Device;

    /// <summary>
    /// Master renderer used by the display.
    /// </summary>
    public readonly MasterRenderer Renderer;

    /// <summary>
    ///     Create a new display using the SLD2 window.
    /// </summary>
    /// <param name="width">Width of the display in pixels.</param>
    /// <param name="height">Height of the display in pixels.</param>
    /// <param name="title">Title of the display.</param>
    /// <param name="resizable">Whether the display is resizable.</param>
    internal Display(uint width = 800, uint height = 600, string title = "Forge Evo", bool resizable = true)
    {
        if (Instance != null)
            throw new InvalidOperationException("Cannot create multiple displays. One display already exists.");

        VeldridStartup.CreateWindowAndGraphicsDevice(
            new(50, 50, (int)width, (int)height, WindowState.Normal, title),
            new(),
            out Sdl2Window window,
            out GraphicsDevice device
        );

        Window = window;
        Device = device;

        _commandList = device.ResourceFactory.CreateCommandList();

        Renderer = MasterRenderer.CreateDefault(device);

        Window.Resizable = resizable;
        
        Window.Resized += () =>
        {
            if (
                Device.MainSwapchain.Framebuffer.Width != window.Width ||
                Device.MainSwapchain.Framebuffer.Height != window.Height
            )
                Device.ResizeMainWindow((uint)Window.Width, (uint)Window.Height);

            EventBus.GetByName(InternalEvent.DisplayResized.ToName()).Post();
        };

        Instance = this;
    }

    /// <summary>
    ///     Singleton display instance.
    /// </summary>
    public static Display Instance { get; private set; } = null!;

    /// <summary>
    ///     Raw SDL2 window for the display.
    /// </summary>
    internal Sdl2Window Window { get; }

    /// <summary>
    ///     Size of the internal game display in pixels.
    /// </summary>
    public Size2D Size => new(Window.Width, Window.Height);

    #region IDisposable Members

    public void Dispose()
    {
        // Renderer.Dispose();
        Renderer.Dispose();

        _commandList.Dispose();
        Device.Dispose();

        SpriteRegistry.CleanUp();

        GC.SuppressFinalize(this);

        if (ReferenceEquals(Instance, this))
            Instance = null!;
    }

    #endregion

    /// <summary>
    ///     Clears the display to the specified background color and renders all the renderers.
    /// </summary>
    /// <param name="color">The color used to clear the display.</param>
    public void Render(Color color)
    {
        _commandList.Begin();

        _commandList.SetFramebuffer(Device.MainSwapchain.Framebuffer);
        _commandList.ClearColorTarget(0, color.ToRgbaFloat());

        Renderer.Render(_commandList, Size);

        _commandList.End();

        Device.SubmitCommands(_commandList);
        Device.SwapBuffers(Device.MainSwapchain);
    }
}