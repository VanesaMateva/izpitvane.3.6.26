using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Phone p1 = new Phone("Apple", "Iphone  air", 1500);        
            Phone p2 = new Phone("Samsung", "S6", 1600);
            Console.Write("Enter marka: ");
            string marka = Console.ReadLine();
            Console.Write("Enter model: ");
            string model = Console.ReadLine();
            Console.Write("Enter price: ");
            int price = int.Parse(Console.ReadLine());
            Phone p3 = new Phone(marka, model, price);
            List<Phone> store = new List<Phone>();
            store.Add(p1);
            store.Add(p2);
            store.Add(p3);
            for (int i = 0; i < store.Count; i++)
            {
                store[i].PrintInfo();
                store[i].CheckPrice();
                Console.WriteLine();
            }
            Console.WriteLine($"The number of phones: {Phone.Counter}");
        }
    }
}
