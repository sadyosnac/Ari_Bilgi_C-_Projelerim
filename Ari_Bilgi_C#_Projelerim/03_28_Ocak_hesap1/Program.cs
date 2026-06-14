using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_28_Ocak_hesap1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bir sayi girin: ");
            int sayi = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("2.sayiyi girin: ");
            int sayi2 = Convert.ToInt16(Console.ReadLine());
            //+ - * / % kalansız bölme
            int topla = sayi + sayi2;
            int cikar = sayi - sayi2;
            int carp = sayi * sayi2;
            int bol = sayi / sayi2;
            Console.WriteLine("Toplami: " + topla);
            Console.WriteLine("Farki: " + cikar);
            Console.WriteLine("Carpimi: " + carp);
            Console.WriteLine("Bolumu: " + bol);
            //>buyuk <kucuk <=ke >=be !=eşit değil ==eşit ++bir ekle --bir eksilt
            // && ve operatörü || veya operatörü

        }
    }
}
