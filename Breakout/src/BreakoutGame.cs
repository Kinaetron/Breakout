using MoonWorks;
using MoonWorks.Graphics;
using Spelunk.Components;
using Spelunk.Graphics;
using System.Numerics;

using CommandBuffer = MoonWorks.Graphics.CommandBuffer;

namespace Breakout;

public class BreakoutGame : Game
{
    private readonly SpriteBatch _spriteBatch;
    private readonly Texture _paddles;

    public BreakoutGame(
        AppInfo appInfo,
        WindowCreateInfo windowCreateInfo,
        FramePacingSettings framePacingSettings
        ) : base(
            appInfo,
            windowCreateInfo,
            framePacingSettings,
            ShaderFormat.SPIRV | ShaderFormat.DXIL | ShaderFormat.MSL | ShaderFormat.DXBC)
    {
        _spriteBatch = new SpriteBatch(
            GraphicsDevice, 
            RootTitleStorage, 
            MainWindow.SwapchainFormat);

        _paddles = CreateTexture("Paddle.png");
    }

    protected override void Update(TimeSpan delta) { }

    protected override void Draw(double alpha)
    {
        CommandBuffer cmdbuf = GraphicsDevice.AcquireCommandBuffer();
        Texture swapchainTexture = cmdbuf.AcquireSwapchainTexture(MainWindow);
        if (swapchainTexture != null)
        {
            var renderPass = cmdbuf.BeginRenderPass(
                new ColorTargetInfo(swapchainTexture, Color.CornflowerBlue)
            );

            _spriteBatch.Begin(GameUtils.GetProjectionMatrix());
            //_spriteBatch.Draw(_paddles, new Rectangle(0, 0, 36, 36));
            _spriteBatch.Draw(_paddles, Vector2.Zero);
            _spriteBatch.End(cmdbuf, swapchainTexture, renderPass);

            cmdbuf.EndRenderPass(renderPass);
        }
        GraphicsDevice.Submit(cmdbuf);
    }

    protected override void Step()
    {
    }

    public Texture CreateTexture(string path)
    {
        var texturePath = GameUtils.GetTexturePath(path);

        using var uploader = new ResourceUploader(GraphicsDevice);
        var texture = uploader.CreateTexture2DFromCompressed(RootTitleStorage, texturePath, TextureUsageFlags.Sampler)
            ?? throw new FileNotFoundException($"Could not load texture '{texturePath}'");

        uploader.Upload();
        return texture;
    }
}
