using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabWork4
{
    public class Octagon() : BaseForm(nameof(Octagon))
    {
        private int ang = 0;

        protected override void Condition()
        {
            ang += 1;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Point[] pts = { new Point(-30, 75), new Point(30, 75),
                            new Point(75, 30), new Point(75, -30),
                            new Point(30, -75), new Point(-30, -75),
                            new Point(-75, -30), new Point(-75, 30),};
            base.OnPaint(e);
            e.Graphics.TranslateTransform(190, 150);
            e.Graphics.RotateTransform(ang);
            e.Graphics.FillPolygon(Brushes.Magenta, pts);
        }
    }
}
