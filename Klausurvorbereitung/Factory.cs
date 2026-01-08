using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klausurvorbereitung
{
    internal class Factory
    {
        public Factory() 
        {
        
        }
        public Rechteck ErzeugeRechteck(string typ)
        {
            switch (typ)
            {
                case "lila":
                    return new LilaRechteck();
                case "schwarz":
                    return new SchwarzesRechteck();
                default:
                    return new SchwarzesRechteck();
            }
        }
    }
}
