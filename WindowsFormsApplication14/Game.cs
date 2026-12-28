namespace WindowsFormsApplication14;

class Game
{
    public const int Level_Width = 20;
    public const int Level_Height = 12;
    public const int Tile_Side_Length = 40;

    public int PlayerX { get; private set; } = 2;
    public int PlayerY => Level_Height - 2;

    public void LoadLevel()
    {
        Level.InitLevel();
        PlayerX = 2;
    }

    public void Move(int direction)
    {
        int x = PlayerX + direction;
        if (x < 0 || x >= Level_Width) return;
        if (Level.Blocks[x, PlayerY] == TextureID.Air)
            PlayerX = x;
    }
}

enum TextureID { Air, Dirt }
