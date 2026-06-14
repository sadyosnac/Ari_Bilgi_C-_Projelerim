using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_28_Ocak_uygulama13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kullanici Adini Girin");
            string kul = Console.ReadLine();
            Console.WriteLine("Şifrenizi Girin");
            string sifre = Console.ReadLine();
            //kul==admin sifre==1234
            if (kul == "admin" && sifre == "1234")
            {
                Console.WriteLine("Hoşgeldiniz");
            }
            else if (kul == "admin" && sifre == "4566")
            {
                Console.WriteLine("Hoşgeldiniz");
            }
            else
            {
                Console.WriteLine("Hatalı Giriş Yaptınız");
            }

        }
    }
}
