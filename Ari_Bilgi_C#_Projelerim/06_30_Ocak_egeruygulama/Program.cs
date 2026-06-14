using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06_30_Ocak_egeruygulama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double normal = 30;
            double ogrenci = 10;
            double indirimli = 15;
            double bakiye = 0;
            int tip, bilet;
            double para = 0;


            Console.WriteLine("Para tutarını giriniz: ");
            para = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Bilet Tipi: 1.Normal 2.Ogrenci 3.İndirimli");
            tip = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Kaç bilet alıcaksınız");
            bilet = Convert.ToInt32(Console.ReadLine());

            if (tip == 1)
            {
                bakiye = normal * bilet;
            }
            else if (tip == 2)
            {
                bakiye = ogrenci * bilet;
            }
            else if (tip == 3)
            {
                bakiye = indirimli * bilet;
            }
            else
            {
                Console.WriteLine("Hatalı Seçim");
            }
            if (para < bakiye)
            {
                Console.WriteLine("Yetersiz Bakiye");
            }
            else
            {
                double kalan = para - bakiye;

                Console.WriteLine("Girin Para: {0} Alinan Bilet {1} Bilet Tutarı {2} Geriye Odenen {3}", para, bilet, bakiye, kalan);
            }
        }
    }
}
