using System;

namespace ConsoleApp14
{
    internal class CPU : ComputerComponent
    {
        public CPU(string name, int cost, int frequency) : base(name, cost)
        {
            Frequency = frequency;
        }
        public int Frequency { get; set; }
        public override string ToString()
        {
            return base.ToString() + $", Frequency: {Frequency} GHz";
        }
    }   
    internal class GPU : ComputerComponent
    {
        public GPU(string name, int cost, int amount) : base(name, cost)
        {
            Amount = amount;
        }
        public int Amount { get; set; }
        public override string ToString()
        {
            return base.ToString() + $", Video Memory: {Amount} GB";
        }
    }
    internal class PowerSupply : ComputerComponent
    {
        public PowerSupply (string name, int cost, int power) : base(name, cost)
        {
            Power = power;
        }
        public int Power { get; set; }
        public override string ToString()
        {
            return base.ToString() + $", Power: {Power} Wt";
        }

    }
    internal class RAM : ComputerComponent
    {
        public RAM(string name, int cost, int amount) : base(name, cost)
        {
            Amount = amount;
        }
        public int Amount { get; set; }
        public override string ToString()
        {
            return base.ToString() + $", RAM Capacity: {Amount} GB";
        }

    }
    internal class SSD : ComputerComponent
    {
        public SSD(string name, int cost, int amount) : base(name, cost)
        {
            Amount = amount;
        }
        public int Amount { get; set; }
        public override string ToString()
        {
            return base.ToString() + $", SSD Capacity: {Amount} TB";
        }
    }   
}
