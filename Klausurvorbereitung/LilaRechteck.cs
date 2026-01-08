using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Klausurvorbereitung
{
    internal class LilaRechteck : Rechteck
    {
        public LilaRechteck() : base()
        {
            spielfigur = new Rectangle
            {
                Width = 100,
                Height = 100,
                Fill = Brushes.Purple
            };
        }

        public override void Zeichnen()
        {
            Canvas.SetLeft(spielfigur, posx);
            Canvas.SetTop(spielfigur, posy);
        }

    }
}
