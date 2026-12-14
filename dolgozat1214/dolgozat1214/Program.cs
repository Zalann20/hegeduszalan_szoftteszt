using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace dolgozat1214
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int vizsgaremek = 0;
            int szakmai = 0;
            int interaktiv = 0;
            int erdemjegy = 0;


            Console.WriteLine("Adja meg a vizsgaremek pontszámait: ");
            
            Console.WriteLine("Adja meg a szakmai pontszámait: ");
            
            Console.WriteLine("Adja meg az interaktiv pontszámait: ");

            if (vizsgaremek < 64)
            {
                erdemjegy = 1;
            }
            else if (vizsgaremek < 80)
            {
                erdemjegy = 2;
            }
            else if (vizsgaremek < 96)
            {
                erdemjegy = 3;
            }
            else if (vizsgaremek < 128)
            {
                erdemjegy = 4;
            }
            else
            {
                erdemjegy = 5;
            }




            if (interaktiv < 64)
            {
                erdemjegy = 1;
            }
            else if (interaktiv < 80)
            {
                erdemjegy = 2;
            }
            else if (interaktiv < 96)
            {
                erdemjegy = 3;
            }
            else if (interaktiv < 128)
            {
                erdemjegy = 4;
            }
            else
            {
                erdemjegy = 5;
            }




            if (szakmai < 64)
            {
                erdemjegy = 1;
            }
            else if (szakmai < 80)
            {
                erdemjegy = 2;
            }
            else if (szakmai < 96)
            {
                erdemjegy = 3;
            }
            else if (szakmai < 128)
            {
                erdemjegy = 4;
            }
            else
            {
                erdemjegy = 5;
            }


        }
    }
}
