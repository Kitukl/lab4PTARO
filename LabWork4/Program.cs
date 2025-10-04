using LabWork4;
using Program;
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Program
{
    public class Menu : Form
    {
        private Button wave, octa, square, ball;

        public Menu()
        {
            Text = "Menu";
            Size = new Size(200, 300);
            BackColor = Color.Black;

            wave = new Button { Text = "Wave", Location = new Point(55, 50), BackColor = Color.White };
            octa = new Button { Text = "Octagon", Location = new Point(55, 100), BackColor = Color.White };
            square = new Button { Text = "Square", Location = new Point(55, 150), BackColor = Color.White };
            ball = new Button { Text = "Ball", Location = new Point(55, 200), BackColor = Color.White };

            wave.Click += (s, e) => new Wave().Show();
            octa.Click += (s, e) => new Octagon().Show();
            square.Click += (s, e) => new Square().Show();
            ball.Click += (s, e) => new Ball().Show();

            Controls.AddRange(new[] { wave, octa, square, ball });
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Menu());
        }
    }
}