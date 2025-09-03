using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Autos
{
    public class Auto
    {   
        //Instanzvariable
        private string modell;
        public int baujahr;

        //static Variable Klassenvariable
        public static int autoAnzahl = 0 ;

        public Auto(string m, int bauj) {
            //Inisialisieren Instanzvariable
            modell = m;
            baujahr = bauj;

            //static / klassenvariable
            autoAnzahl++;
        
        }

        public void autoAnzeigen()
        {
            Console.WriteLine("Auto Modell: " + modell);
            Console.WriteLine("Auto Baujahr: " + baujahr);

        }


    }
}
