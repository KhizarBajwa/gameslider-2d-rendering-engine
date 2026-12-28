namespace WindowsFormsApplication14;

public partial class GameWin : Form
{
    private readonly Game game = new Game();
    private readonly GEngine engine = new GEngine();

    public GameWin()
    {
        InitializeComponent();
        Text = "GameSlider 2015   |   Left / Right to move   |   R to reset";
        game.LoadLevel();
    }

    private void canvas_Paint(object sender, PaintEventArgs e)
    {
        engine.Render(e.Graphics, game, canvas.ClientSize);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Left: game.Move(-1); break;
            case Keys.Right: game.Move(1); break;
            case Keys.R: game.LoadLevel(); break;
            default: return base.ProcessCmdKey(ref msg, keyData);
        }
        canvas.Invalidate();
        return true;
    }
}

class GameCanvas : Panel
{
    public GameCanvas()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }
}
