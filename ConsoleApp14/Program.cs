using System;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computer computer = new Computer(new Motherboard("Asus", 125, 4, 2), new PowerSupply("CoolerMaster", 50, 500));
            GPU gpu1 = new GPU("Nvidia", 200, 8);
            CPU cpu = new CPU("Intel", 150, 3);
            RAM ram1 = new RAM("Kingston", 75, 16);
            RAM ram2 = new RAM("Kingston", 75, 16);
            SSD ssd = new SSD("Samsung", 100, 1);
            SSD ssd1 = new SSD("Samsung", 150, 2);
            computer.AddedComponent(gpu1);
            computer.AddedComponent(cpu);
            computer.AddedComponent(ram1);
            computer.AddedComponent(ram2);
            computer.AddedComponent(ssd);
            computer.AddedComponent(ssd1);
            Console.WriteLine(computer);
            



        }
    }
}
