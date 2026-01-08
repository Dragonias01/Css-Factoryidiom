using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Klausurvorbereitung
{
    internal class SchwarzesRechteck : Rechteck
    {
        public  SchwarzesRechteck() : base()
        {
            //spielfigur erstellen
            spielfigur = new Rectangle
            {
                Width = 100,
                Height = 100,
                Fill = Brushes.Black,
            };
        }
        public override void Zeichnen()
        {
            Canvas.SetLeft(spielfigur, posx + 120); //Positionierung der Spielfigur
            Canvas.SetTop(spielfigur, posy);
        }
    }
}
