using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25_6_subat_classlar
{
    internal class Program
    {
        public static class hiz
        {
            public static int beygir;
            public static int tork;
            public static void devir()
            {
                Console.WriteLine(beygir * tork);
            }
        }
        //miras verirken bir class diğer : üste atarak miras
        public class bmw : araba
        {
            private int Pilot;
            //constructor
            public bmw(int otopilot)
            {
                Pilot = otopilot;
                Console.WriteLine("Otomatik çalışır");
            }

            public bmw()
            {
            }

            public string model;
        }
        public class araba
        {
            public string renk;
            public string marka;
            private int fiyat = 3000;
            private int Teker;
            public void fiyatyaz()
            {
                Console.WriteLine($"Aracın fiyatı: {this.fiyat}");
            }
            //kapsülleme Teker gizli ve onun içerisine dışarıdan veri atayabiliyorum
            public int teker
            {
                get
                {
                    return Teker;
                }
                set
                {
                    if (value != 4)
                    {
                        Teker = 4;
                    }
                    else
                    {
                        Teker = value;
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            araba araba = new araba();
            araba.renk = "Kırmızı";
            araba.marka = "Fiat";
            araba.fiyatyaz();

            araba yigit = new araba();
            yigit.renk = "Mavi";
            yigit.marka = "Toyota";
            yigit.fiyatyaz();

            araba emir = new araba();
            emir.renk = "BordoMavi";
            emir.marka = "Tofaş";
            emir.fiyatyaz();
            emir.teker = 5;

            Console.WriteLine($"Emirin arabasının Teker sayısı: {emir.teker}");

            Console.WriteLine(yigit.renk);
            Console.WriteLine(yigit.marka);

            bmw ekin = new bmw();
            ekin.teker = 5;
            ekin.renk = "Turuncu";
            ekin.model = "5.20";
            hiz.beygir = 3000;
            hiz.tork = 20;
            hiz.devir();
        }
    }
}
