using System;

namespace ConsoleApp14
{
    internal class Computer
    {
        public Motherboard Motherboard { get; set; }
        public PowerSupply PowerSupply { get; set; }

        public Computer(Motherboard motherboard, PowerSupply powerSupply)
        {
            Motherboard = motherboard;
            PowerSupply = powerSupply;
        }
        public override string ToString()
        {
            string ramInfo = "";
            foreach (var ram in Motherboard.SlotRAM)
            {
                if (ram != null)
                {
                    ramInfo += ram.ToString() + "; ";
                }
            }
            string ssdInfo = "";
            foreach (var ssd in Motherboard.SlotSSD)
            {
                if (ssd != null)
                {
                    ssdInfo += ssd.ToString() + "; ";
                }
            }
            return $"\nMotherboard: {Motherboard}, \nPower Supply: {PowerSupply}\nRAM: {ramInfo}\nSSD: {ssdInfo}";
        }

        public void AddedComponent(ComputerComponent component)
        {
            if (component is CPU cpu)
            {
                if(Motherboard.SlotCPU == null)
                {
                    Motherboard.SlotCPU = cpu;

                }
                else
                {
                    Console.WriteLine("CPU slot is already occupied");
                }
            }
            else if (component is GPU gpu)
            {
                if (Motherboard.SlotGPU == null)
                {
                    Motherboard.SlotGPU = gpu;
                }
                else
                {
                    Console.WriteLine("GPU slot is already occupied");
                }
            }
            else if (component is RAM ram)
            {
                for (int i = 0; i < Motherboard.SlotRAM.Length; i++)
                {
                    if (Motherboard.SlotRAM[i] == null)
                    {
                        Motherboard.SlotRAM[i] = ram;
                        break;
                    }
                    if (i == Motherboard.SlotRAM.Length - 1)
                    {
                        Console.WriteLine("No free RAM slots available");
                    }
                }
            }
            else if (component is SSD ssd)
            {
                for (int i = 0; i < Motherboard.SlotSSD.Length; i++)
                {
                    if (Motherboard.SlotSSD[i] == null)
                    {
                        Motherboard.SlotSSD[i] = ssd;
                        break;
                    }
                    if (i == Motherboard.SlotSSD.Length - 1)
                    {
                        Console.WriteLine("No free SSD slots available");
                    }
                }
            }
            else if (component is PowerSupply powerSupply)
            {
                PowerSupply = powerSupply;
            }
        }
    }
}
