using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _09_30_Ocak_EnBuyukSayi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sayi = 0;
            int sayi1 = 0;
            Console.WriteLine("Birinci sayiyi girin: ");
            sayi = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ikinci sayiyi girin: ");
            sayi1 = Convert.ToInt32(Console.ReadLine());

            if (sayi > sayi1)
            {
                Console.WriteLine("Girilen Birinci Değer En Büyüktür");
            }
            else if (sayi == sayi1)
            {
                Console.WriteLine("Birinci Sayi Ikinciye Eşit");
            }
            else
            {
                Console.WriteLine("İkinci Sayi Büyüktür");
            }

        }
    }
}
