using System;

namespace ConsoleApp14
{
    internal class ComputerComponent
    {
        public ComputerComponent(string name, int cost)
        {
            Name = name;
            Cost = cost;
        }
        public string Name { get; set; }
        public int Cost { get; set; }
        public override string ToString()
        {
            return $"Name: {Name}, Cost: {Cost}";
        }
    }
}

    

