using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_31_Ocak_diziler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] arabalar = new string[5] { "Renault", "Mercedes", "Bmw", "Honda", "Toyota" };
            Console.WriteLine(arabalar[3]);
            Console.WriteLine(arabalar[0]);
            int[] sayi = { 1, 2, 3, 4, 5 };
            Console.WriteLine(sayi[2]);
            Console.WriteLine(sayi[3]);
            int[] rakam = new int[5];
            rakam[0] = 10;
            rakam[1] = 20;
            rakam[2] = 30;
            rakam[3] = 50;
            rakam[4] = 60;
            Console.WriteLine("Arabanin içinde kaç değişken var: " + arabalar.Length);
            Console.WriteLine("Sayi içinde kaç adet değişken var: " + sayi.Length);
            Console.WriteLine("Rakam içinde kaç adet değişken var: " + rakam.Length);
            for (int i = 0; i < arabalar.Length; i++)
            {
                Console.WriteLine(arabalar[i]);
            }
            for (int i = 0; i < sayi.Length; i++)
            {
                Console.WriteLine(sayi[i]);
            }

        }
    }
}
