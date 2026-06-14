using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18_4_Subat_uygulama1912
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("İsim Soyisim giriniz: ");
            string adSoyad = Console.ReadLine();
            //Console.WriteLine(adSoyad.Length);
            int karakter = Convert.ToInt16(adSoyad.Length);
            if (karakter <= 2)
            {
                Console.WriteLine("2 Karakterden az Giriş Yapamaz!!!");
            }
            Console.WriteLine("Tc kimlik numarası girin: ");
            string tc = Console.ReadLine();
            int tcNo = Convert.ToInt16(tc.Length);
            if (tcNo < 11)
            {
                Console.WriteLine("Tc no 11 den küçük olamaz");
            }
            else if (tcNo > 11)
            {
                Console.WriteLine("Tc no 11 den büyük olamaz");
            }



        }
    }
}
