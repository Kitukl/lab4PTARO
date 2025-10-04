using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabWork4
{
    public class Wave() : BaseForm(nameof(Wave))
    {
        private float ph = 0;

        protected override void Condition()
        {
            ph += 0.4f;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            for (int x = 0; x < ClientSize.Width; x++)
            {
                int y = (int)(150 + 50 * Math.Cos((-1 * x + ph) * 0.1));
                e.Graphics.FillRectangle(Brushes.Cyan, x, y, 10, 10);
            }
        }
    }
}
