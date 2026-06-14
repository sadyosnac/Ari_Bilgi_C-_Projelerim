using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_30_Ocak_karorani
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double Afiyat = 0;
            int oran = 0;
            double Sfiyat = 0;

            Console.WriteLine("Alış fiyatı girin: ");
            Afiyat = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Kar orani girin: ");
            oran = Convert.ToInt32(Console.ReadLine());

            Sfiyat = ((Afiyat * oran) / 100) + Afiyat;

            Console.WriteLine("Fiyat {0} Kar Oranı {1} Sonuç {2}", Afiyat, oran, Sfiyat);

        }
    }
}
