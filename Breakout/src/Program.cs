using MoonWorks;

namespace Breakout;

internal class Program
{
    static void Main()
    {
        var windowCreateInfo = new WindowCreateInfo(
             "Breakout",
             Dimensions.GAME_WIDTH,
             Dimensions.GAME_HEIGHT,
             ScreenMode.Windowed
         );

        var framePacingSettings = FramePacingSettings.CreateLatencyOptimized(60, 60);

        var game = new BreakoutGame(
            new AppInfo("Breakout", "BreakoutGame"),
            windowCreateInfo,
            framePacingSettings);

        game.Run();
    }
}