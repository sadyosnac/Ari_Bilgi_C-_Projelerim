using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11_31_Ocak_Random2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random a = new Random();
            //Console.WriteLine(a.Next(6));
            //Console.WriteLine(a.Next(1,12));
            //1 ile 39 arasındaki rasgele 6 tane sayıyı ekrana yazdıran program
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine(a.Next(1, 40));
            }
            int b = 20;
            while (b < 50)
            {
                Console.WriteLine("İşlem devam ediyor");
                b++;
            }

        }
    }
}
