using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12_31_Ocak_sifreligiris
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool deger = true;
            while (true)
            {
                Console.WriteLine("Kullanıcı adini giriniz: ");
                string kul = Console.ReadLine();
                Console.WriteLine("Şifrenizi girin: ");
                string sifre = Console.ReadLine();
                if (kul == "Admin" && sifre == "1234")
                {
                    Console.WriteLine("Giriş onaylandı");
                    deger = false;
                }
                else
                {
                    Console.WriteLine("Tekrar giriş yapiniz");
                }
            }

        }
    }
}
