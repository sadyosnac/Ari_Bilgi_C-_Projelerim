using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_28_Ocak_murat1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Adınızı Girin");
            string ad = Console.ReadLine();
            //Console.WriteLine(ad);
            Console.WriteLine("Yaşınızı Girin");
            int yas = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine("İsmim " + ad + " ve " + yas + " yaşındayım");

        }
    }
}
