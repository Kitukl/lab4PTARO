using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabWork4
{
    public class Ball() : BaseForm(nameof(Ball))
    {
        private int x = 0, y = 350, dx = 8;

        protected override void Condition()
        {
            x += dx;
            y -= dx;
            if (x > ClientSize.Height || x < 0) dx = -dx;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.FillEllipse(Brushes.LimeGreen, x, y, 30, 30);
        }

    }
}
