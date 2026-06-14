using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10_30_Ocak_donguler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int tek = 0;
            for (int i = 0; i <= 50; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine("Rakam Çift Sayidir: {0}", i);
                }
                else
                {
                    Console.WriteLine("Rakam Tek Sayidir: {0}", i);
                }
            }

        }
    }
}
