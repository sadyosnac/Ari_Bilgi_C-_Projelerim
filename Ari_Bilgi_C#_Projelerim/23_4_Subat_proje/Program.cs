using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23_4_Subat_proje
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Birinci notu girin: ");
            int not1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ikinci notu girin: ");
            int not2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ucuncu notu girin: ");
            int not3 = Convert.ToInt32(Console.ReadLine());
            string gecme(int a, int b, int c)
            {
                string durum;
                int ortala = (a + b + c) / 3;
                if (ortala > 50)
                {
                    durum = "Geçti";
                }
                else
                {
                    durum = "Kaldı";
                }
                return durum;
            }

        }
    }
}
