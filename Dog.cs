using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    // abtract, interface
    public class Dog : Animal, IDamageable
    {
        private string EyeColor;

        public Dog(string name, bool sex, int age, float weight, string color) : base(name, sex, age, weight, color)
        {

        }

        public Dog(string name, bool sex, int age, float weight, string color, string eyeColor) : base(name, sex, age, weight, color)
        {
            Name = name;
            Sex = sex;
            Age = age;
            Weight = weight;
            Color = color;
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");
            Console.WriteLine("ditconmemeay");


            EyeColor = eyeColor;
        }

        public void Hited(int damage)
        {
            Console.WriteLine($"tao bi dam va mat {damage} mau");
        }

        public override void MakeSound()
        {
            base.MakeSound();
            Console.WriteLine("gau gau");
        }
    }
}
