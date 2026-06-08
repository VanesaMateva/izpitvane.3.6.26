using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha
{
    internal class Phone
    {
        static private int counter;
        static public int Counter
        {
            get { return counter; }
        }
        private string marka;
        public string Marka
        {
            get { return marka; }
            set { marka = value; }
        }
        private string model;
        public string Model
        {
            get { return model; }
            set { model = value; }
        }
        private int price;
        public int Price
        {
            set 
            { 
                if (value < 0)
                {
                     throw new ArgumentException("The price cannot be negative!!");
                }
                price = value;        
            }    
            get { return price; }
        }
        public Phone()
        {
            this.Marka = "Unknown";
            this.Model = "Unknown";
            this.Price = 0;
            counter++;
        }
        public Phone(string marka, string model, int price)
        {
            this.Marka = marka;
            this.Model = model;
            this.Price = price;
            counter++;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Marka: {this.Marka}\nModel: {this.Model}\nPrice: {this.Price}");
        }
        public void CheckPrice()
        {
            if (this.Price > 1000)
            {
                Console.WriteLine("This phone is expensive");
            }
            else
            {
                Console.WriteLine("This phone isn't expensive");
            }
        }
    }
}
