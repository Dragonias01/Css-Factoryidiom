using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Klausurvorbereitung
{
    abstract class Rechteck
    {
        protected double posx;
        protected double posy;
        protected Rectangle spielfigur;
        public Rechteck() 
        {
            posx = 100;
            posy = 100;
        }

        //Get Wichtig
        public Rectangle GetSpielfigur()
        {
        return spielfigur;
        }
        //Abstracte methode
        public abstract void Zeichnen();
    }
}
