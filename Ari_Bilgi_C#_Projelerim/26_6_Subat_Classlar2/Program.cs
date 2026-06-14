using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _26_6_Subat_Classlar2
{
    internal class Program
    {
        public abstract class photo
        {
            public string ad;
            public string name;
            public abstract int boyut { get; set; }
            public abstract void goster();
        }

        public class resim : photo
        {
            public override int boyut { get; set; }
            public override void goster()
            {
                throw new NotImplementedException();
            }

            public void yazdir(int t)
            {
                Console.WriteLine("Yazılan değer ", t);
            }
            public void yazdir(double g)
            {
                Console.WriteLine("Yazılan coklu", g);
            }
        }

        static void Main(string[] args)
        {
            resim yigit = new resim();
            yigit.name = "Yiğit";
            yigit.yazdir(50);
        }
    }
}
