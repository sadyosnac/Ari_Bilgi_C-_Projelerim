using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24_6_Subat_Enums
{
    internal class Program
    {
        enum gunler { Pazartesi, Salı, Çarşamba, Perşembe, Cuma, Cumartesi, Pazar };
        struct ogrenci
        {
            public int numara;
            public string okul;
            public string isim;
            public int yas;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(gunler.Pazar);
            Console.WriteLine(gunler.Çarşamba);
            int gun = (int)gunler.Cuma;
            Console.WriteLine(gun);
            ogrenci mesut;
            mesut.numara = 10;
            mesut.isim = "Ekin";
            mesut.yas = 25;
            mesut.okul = "Mehmet Akif Ersoy";
            ogrenci alev;
            alev.numara = 12;
            alev.isim = "Leyla";
            alev.yas = 27;
            alev.okul = "Pendik Lisesi";
            Console.WriteLine(mesut);
            Console.WriteLine(mesut.yas);

        }
    }
}
