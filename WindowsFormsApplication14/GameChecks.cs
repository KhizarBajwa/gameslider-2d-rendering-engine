namespace WindowsFormsApplication14;

static class GameChecks
{
    public static void Run()
    {
        var game = new Game();
        game.LoadLevel();
        if (Level.Blocks.Cast<TextureID>().Count(tile => tile == TextureID.Dirt) != 20)
            throw new Exception("Expected one ground row.");

        for (int i = 0; i < 25; i++) game.Move(-1);
        if (game.PlayerX != 0) throw new Exception("Left boundary failed.");
        for (int i = 0; i < 25; i++) game.Move(1);
        if (game.PlayerX != 19) throw new Exception("Right boundary failed.");
        game.LoadLevel();
        if (game.PlayerX != 2) throw new Exception("Reset failed.");

        using var frame = new Bitmap(800, 480);
        using var graphics = Graphics.FromImage(frame);
        var engine = new GEngine();
        engine.Render(graphics, game, frame.Size);
        if (frame.GetPixel(10, 10).ToArgb() != Color.LightSkyBlue.ToArgb() ||
            frame.GetPixel(10, 442).ToArgb() != Color.YellowGreen.ToArgb() ||
            frame.GetPixel(100, 407).ToArgb() != Color.Gold.ToArgb())
            throw new Exception("Unexpected sky, ground or player color.");
        game.Move(1);
        engine.Render(graphics, game, frame.Size);
        if (frame.GetPixel(100, 407).ToArgb() != Color.LightSkyBlue.ToArgb() ||
            frame.GetPixel(140, 407).ToArgb() != Color.Gold.ToArgb())
            throw new Exception("Player did not move.");
        Console.WriteLine("Passed: tile map, boundaries, reset, movement and two rendered frames.");
    }
}
