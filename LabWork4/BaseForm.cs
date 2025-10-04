using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabWork4
{
    public class BaseForm : Form
    {
        private Thread th;
        private Button pause, play, stop;
        private bool paused = false, stopped = false;

        public BaseForm(string text)
        {
            Text = text;
            Size = new Size(400, 400);
            BackColor = Color.Blue;
            DoubleBuffered = true;

            pause = new Button { Text = "Pause", Location = new Point(30, 280), BackColor = Color.White };
            play = new Button { Text = "Play", Location = new Point(30, 320), BackColor = Color.White };
            stop = new Button { Text = "Stop", Location = new Point(300, 320), BackColor = Color.White };

            pause.Click += (s, e) => paused = true;
            play.Click += (s, e) => paused = false;
            stop.Click += (s, e) => stopped = true;

            Controls.AddRange(new[] { pause, play, stop });

            th = new Thread(Run);
            th.Start();
        }
        virtual protected void Run()
        {
            while (!stopped)
            {
                if (!paused)
                {
                    Condition();
                    Invalidate();
                }
                Thread.Sleep(10);
            }
        }

        virtual protected void Condition() { }
        protected override void OnPaint(PaintEventArgs e) { }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            stopped = true;
            th.Join();
            base.OnFormClosing(e);
        }
    }
}
