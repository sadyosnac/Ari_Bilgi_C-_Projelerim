using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17_31_Ocak_ogrenciortalama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] ad = new string[3];
            int[] not1 = new int[3];
            int[] not2 = new int[3];
            int[] not3 = new int[3];
            int[] ortalama = new int[3];

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Adinizi Girin: ");
                ad[i] = Console.ReadLine();
                Console.WriteLine("Birinci notu girin:");
                not1[i] = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Ikinci notu girin:");
                not2[i] = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Ucuncu notu girin:");
                not3[i] = Convert.ToInt32(Console.ReadLine());
                ortalama[i] = (not1[i] + not2[i] + not3[i]) / 3;
            }
            Console.WriteLine("Kişinin Adi:\tNot1\tNot2\tNot3\tOrtalama");
            Console.WriteLine("----------------------------------------");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(ad[i] + "\t\t" + not1[i] + "\t" + not2[i] + "\t" + not3[i] + "\t" + ortalama[i]);
            }

        }
    }
}
