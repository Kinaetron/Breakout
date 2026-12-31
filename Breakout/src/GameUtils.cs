using System.Numerics;

namespace Breakout;

public static class Dimensions
{
    public const int GAME_WIDTH = 1280;
    public const int GAME_HEIGHT = 720;
}

public static class GameUtils
{
    public static string GetTexturePath(string textureName) =>
        $"Content/Textures/{textureName}";

    public static string GetFontPath(string textureName) =>
        $"Content/Fonts/{textureName}";

    public static string GetSoundPath(string soundName) =>
        $"Content/Sounds/{soundName}";

    public static Matrix4x4 GetProjectionMatrix()
    {
        return Matrix4x4.CreateOrthographicOffCenter(
            0,
            Dimensions.GAME_WIDTH,
            Dimensions.GAME_HEIGHT,
            0,
            0.01f,
            1000
        );
    }
}
