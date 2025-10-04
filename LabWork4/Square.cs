using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabWork4
{
    public class Square() : BaseForm(nameof(Square))
    {
        private int x = 150, y = 120, w = 50, h = 50, d = 3;

        protected override void Condition()
        {
            w += d;
            h += d;
            x -= d / 2;
            y -= d / 2;

            if (w > 175 || w < 50) d = -d;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.FillRectangle(Brushes.Yellow, x, y, w, h);
        }
    }
}
