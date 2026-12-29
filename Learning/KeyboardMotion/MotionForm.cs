using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KeyboardMotion
{
    public partial class MotionForm : Form
    {
        public MotionForm()
        {
            InitializeComponent();
            Text = "Keyboard motion";
            new Setting();
            var keys = new Inputs();
            var dot = new Circle { x = 32, y = 32 };
            pictureBox1.BackColor = Color.MidnightBlue;
            pictureBox1.Paint += (s, e) => e.Graphics.FillEllipse(Brushes.Turquoise, dot.x, dot.y, Setting.Weight, Setting.Height);
            label1.Text = "Arrow keys";
            KeyPreview = true;
            KeyDown += (s, e) => {
                keys.ChangeState(e.KeyCode, true);
                int dx = (Inputs.KeyPressed(Keys.Right) ? 1 : 0) - (Inputs.KeyPressed(Keys.Left) ? 1 : 0);
                int dy = (Inputs.KeyPressed(Keys.Down) ? 1 : 0) - (Inputs.KeyPressed(Keys.Up) ? 1 : 0);
                dot.x = Math.Max(0, Math.Min(pictureBox1.Width - Setting.Weight, dot.x + dx * Setting.Speed));
                dot.y = Math.Max(0, Math.Min(pictureBox1.Height - Setting.Height, dot.y + dy * Setting.Speed));
                pictureBox1.Invalidate();
                label1.Text = "X " + dot.x + "  Y " + dot.y;
            };
            KeyUp += (s, e) => keys.ChangeState(e.KeyCode, false);
            Deactivate += (s, e) => {
                foreach (Keys key in new[] { Keys.Left, Keys.Right, Keys.Up, Keys.Down }) keys.ChangeState(key, false);
            };
        }
    }
}
