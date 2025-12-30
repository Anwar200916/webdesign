using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oef10
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //declaratie
            int enter;
            int hoeveelenter;
            string uitvoer;
            int aantalgetallen;
            //innitiallisatie
 
            uitvoer = null;
            aantalgetallen = 10;
            enter = 0;
            hoeveelenter = 1;
            //verwerking
            for(int i = 1; i <=aantalgetallen; i++) {
                uitvoer = uitvoer + " " + i;
                enter++;


                if(enter == hoeveelenter)
                {
                    uitvoer = uitvoer + "\r\n";
                    hoeveelenter++;
                    enter = 0;

                }
                
                
            }
            Console.WriteLine(uitvoer);

        }
    }
}
