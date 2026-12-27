using MoonWorks;

namespace Breakout;

internal class Program
{
    static void Main()
    {
        var windowCreateInfo = new WindowCreateInfo(
             "Breakout",
             1280,
             720,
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