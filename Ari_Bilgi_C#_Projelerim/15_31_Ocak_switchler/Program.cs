using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_31_Ocak_switchler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1.Normal 2.Öğrenci 3.İndirimli");
            int secim = Convert.ToInt16(Console.ReadLine());
            switch (secim)
            {
                case 1:
                    Console.WriteLine("Normal Seçildi");
                    break;
                case 2:
                    Console.WriteLine("Öğrenci Seçildi");
                    break;
                case 3:
                    Console.WriteLine("İndirimli Seçildi");
                    break;
                default:
                    Console.WriteLine("Hatalı Seçim");
                    break;
            }

        }
    }
}
