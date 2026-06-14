using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21_4_Subat_uygulama2037
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Adiniz ve Soyadinizi girin: ");
            string adSoyad = Console.ReadLine();
            bool res = String.IsNullOrEmpty(adSoyad);
            if (res)
            {
                Console.WriteLine("Boş geçilemez");
            }
            bool durum = String.IsNullOrWhiteSpace(adSoyad);
            if (durum)
            {
                Console.WriteLine("Boş karakter");
            }
            string[] denetim = { "Emirhan", "Adil", "Mahmut", "Hasan", "Hüseyin" };
            string donus = String.Join(",", denetim);
            Console.WriteLine(adSoyad);
            Console.WriteLine(donus);

        }
    }
}
