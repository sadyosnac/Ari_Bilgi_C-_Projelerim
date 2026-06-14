using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _07_30_Ocak_egeruygulama3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double tutar;
            double ucret = 150;
            Console.WriteLine("Saat Girin: ");
            double saat = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Araç Tipi 1.Otomobil 2.Minibüs 3.Otobüs 4.Motorsiklet");
            int tipi = Convert.ToInt32(Console.ReadLine());

            if (tipi == 1)
            {
                ucret = 150;
            }
            else if (tipi == 2)
            {
                ucret = 300;
            }
            else if (tipi == 3)
            {
                ucret = 450;
            }
            else if (tipi == 4)
            {
                //ucret /=2;
                ucret = ucret / 2;
            }


            if (saat > 0 && saat <= 1)
            {
                tutar = ucret * saat;
            }
            else if (saat > 1 && saat <= 2)
            {
                tutar = (ucret * 1.20) * saat;
            }
            else if (saat > 2 && saat <= 4)
            {
                tutar = (ucret * 1.22) * saat;
            }
            else if (saat > 4 && saat <= 8)
            {
                tutar = (ucret * 1.25) * saat;
            }
            else if (saat > 8 && saat <= 12)
            {
                tutar = (ucret * 1.30) * saat;
            }
            else
            {
                //tam gün
                tutar = (ucret * 1.33) * saat;
            }

            Console.WriteLine("Araç tipi {0} Saat {1} Ücret {2}", tipi, saat, ucret);
        }
    }
}
