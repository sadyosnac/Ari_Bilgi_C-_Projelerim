using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20_4_Subat_uygulama1912_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Adınızı girin: ");
            string ad = Console.ReadLine();
            Console.WriteLine("Soyadinizi girin: ");
            string soyad = Console.ReadLine();
            Console.WriteLine("Tc kimlik numaranizi girin: ");
            int tc = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Şifrenizi girin: ");
            string sifre = Console.ReadLine();
            Console.WriteLine("Şifrenizi tekrar girin: ");
            string sifre2 = Console.ReadLine();
            int karsilastir = String.Compare(sifre, sifre2);
            if (karsilastir != 0)
            {
                Console.WriteLine("Şifreler Uyumsuz");
            }
            string birles = String.Concat(ad, soyad, tc, sifre);
            Console.WriteLine(birles);
            Console.WriteLine("Email adresi girin: ");
            string email = Console.ReadLine();
            bool dogru = email.Contains("@");
            if (dogru == false)
            {
                Console.WriteLine("Email adresi hatali");
            }
            bool son = soyad.EndsWith("k");
            if (son == false)
            {
                Console.WriteLine("Son harfinde k bulunmamaktadir");
            }
            bool basHarf = ad.StartsWith("Ca");
            if (basHarf == false)
            {
                Console.WriteLine("Baş harfi Ca değil");
            }
            bool kontrol = String.Equals(sifre, sifre2);
            Console.Write(
                kontrol == true ? "Birbirinin ayni" : "Ayni değil"
                );

            int a = 10;
            int b = 20;
            string sonuc = String.Format("İki sayi toplami {0} + {1} = {2}", a, b, (a + b));
            Console.WriteLine(sonuc);
            string hava = "     Bu gün hava sıcak     ";
            string yeniHava = hava.Replace("sıcak", "soğuk");
            Console.WriteLine(yeniHava.ToUpper());//ToLower();
            string temizle = yeniHava.Trim();
            string adSoyad = ad + soyad;
            Console.WriteLine(temizle);
            string kisalt = adSoyad.Substring(0, 6);
            Console.WriteLine(kisalt);
            string kelime = "Ali-Veli-Hasan-Hüseyin";
            string[] bol = kelime.Split('-');
            //Console.WriteLine(bol.Length);
            foreach (string s in bol)
            {
                Console.WriteLine(s);
            }
            string tarih = "04.02.2025";
            string[] bolum = tarih.Split('.');
            foreach (string t in bolum)
            {
                Console.WriteLine(t);
            }

        }
    }
}
