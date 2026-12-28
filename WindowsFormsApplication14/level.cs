namespace WindowsFormsApplication14;

static class Level
{
    public static TextureID[,] Blocks { get; } = new TextureID[Game.Level_Width, Game.Level_Height];

    public static void InitLevel()
    {
        for (int x = 0; x < Game.Level_Width; x++)
        {
            for (int y = 0; y < Game.Level_Height; y++)
            {
                Blocks[x, y] = y == Game.Level_Height - 1 ? TextureID.Dirt : TextureID.Air;
            }
        }
    }
}
