using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22_4_subat_methodlar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 10;
            int b = 30;
            int toplam = a + b;
            selam();
            selam();
            topla(50, 100);
            topla(70, 100);
            double geri = kdv(1000);
            Console.WriteLine(geri.ToString());
            double kdv(double rakam)
            {
                return (rakam * 0.20);
            }
            void topla(int x, int y)
            {
                Console.WriteLine(x + y);
            }
            void selam()
            {
                Console.WriteLine("Selamlar");
            }
        }
    }
}
