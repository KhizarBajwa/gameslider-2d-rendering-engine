namespace WindowsFormsApplication14;

class GEngine
{
    public void Render(Graphics graphics, Game game, Size size)
    {
        graphics.Clear(Color.LightSkyBlue);
        int tile = Game.Tile_Side_Length;
        float scale = Math.Min((float)size.Width / (Game.Level_Width * tile),
                               (float)size.Height / (Game.Level_Height * tile));
        if (scale <= 0) return;

        // Keep the original grid square and place it at the bottom of the window.
        var state = graphics.Save();
        graphics.TranslateTransform((size.Width - Game.Level_Width * tile * scale) / 2,
                                     size.Height - Game.Level_Height * tile * scale);
        graphics.ScaleTransform(scale, scale);
        for (int x = 0; x < Game.Level_Width; x++)
        {
            for (int y = 0; y < Game.Level_Height; y++)
            {
                if (Level.Blocks[x, y] == TextureID.Dirt)
                    DrawGround(graphics, x * tile, y * tile);
            }
        }

        DrawPlayer(graphics, game.PlayerX * tile, game.PlayerY * tile);
        graphics.Restore(state);
    }

    private static void DrawGround(Graphics g, int x, int y)
    {
        g.FillRectangle(Brushes.SaddleBrown, x, y, 40, 40);
        g.FillRectangle(Brushes.SeaGreen, x, y, 40, 10);
        g.FillRectangle(Brushes.YellowGreen, x, y, 40, 5);
        g.FillRectangle(Brushes.Peru, x + 6, y + 16, 8, 5);
        g.FillRectangle(Brushes.Sienna, x + 24, y + 27, 10, 6);
    }

    private static void DrawPlayer(Graphics g, int x, int y)
    {
        // A small robot drawn with rectangles keeps the demo self-contained.
        g.FillRectangle(Brushes.MidnightBlue, x + 7, y + 34, 10, 6);
        g.FillRectangle(Brushes.MidnightBlue, x + 23, y + 34, 10, 6);
        g.FillRectangle(Brushes.DarkOrange, x + 9, y + 20, 22, 15);
        g.FillRectangle(Brushes.Gold, x + 4, y + 4, 32, 19);
        g.FillRectangle(Brushes.MidnightBlue, x + 8, y + 9, 24, 10);
        g.FillRectangle(Brushes.Aquamarine, x + 12, y + 12, 4, 4);
        g.FillRectangle(Brushes.Aquamarine, x + 24, y + 12, 4, 4);
    }
}
