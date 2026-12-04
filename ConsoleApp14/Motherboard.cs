using System;

namespace ConsoleApp14
{
    internal class Motherboard : ComputerComponent
    {
        public override string ToString()
        {

            return base.ToString() + $", CPU: {SlotCPU}, \nGPU: {SlotGPU}, \nRAM Slots: {SlotRAM.Length}, \nSSD Slots: {SlotSSD.Length}";
        }
        public Motherboard(string name, int cost,int ramCount,int ssdCount) : base(name, cost)
        {
            SlotRAM = new RAM[ramCount];
            SlotSSD = new SSD[ssdCount];
        }
        public CPU SlotCPU { get; set; }
        public GPU SlotGPU { get; set; }
        public RAM[] SlotRAM { get; set; }
        public SSD[] SlotSSD { get; set; }
    }
}
