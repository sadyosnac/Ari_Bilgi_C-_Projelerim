using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _19_4_Subat_uygulama1912_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Şifrenizi girin");
            string sifre = Console.ReadLine();
            Console.WriteLine("Şifrenizi tekrar girin");
            string sifre2 = Console.ReadLine();
            int karsilastir = String.Compare(sifre, sifre2);
            if (karsilastir != 0)
            {
                Console.WriteLine("Şireler uyumsuz");
            }
            else
            {
                Console.WriteLine("Şifreler uyumlu");
            }

        }
    }
}
