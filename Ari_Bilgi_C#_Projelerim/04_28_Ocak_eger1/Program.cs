using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_28_Ocak_eger1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Yaşınızı Girin: ");
            int yas = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("Sigara Durumu 1.İçiyor 2.İçmiyor");
            int durum = Convert.ToInt16(Console.ReadLine());
            if (yas >= 18 || durum == 1)
            {
                //dogru
                Console.WriteLine("Ehliyet Alabilir");
            }
            else
            {
                //yanlış
                Console.WriteLine("Ehliyet Alamaz");
            }
        }
    }
}
