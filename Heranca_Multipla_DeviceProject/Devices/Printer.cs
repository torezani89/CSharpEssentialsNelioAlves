
using Heranca_Multipla_DeviceProject.Interfaces;

namespace Heranca_Multipla_DeviceProject.Devices
{
    class Printer : Device, IPrinter // herda de Device, implementa IPrinter
    {
        // Construtor que chama o construtor da classe base
        public Printer(int serialNumber) : base(serialNumber)
        {
        }

        public override void ProcessDoc(string document) // Device
        {
            Console.WriteLine("Printer processing: " + document);
        }
        public void Print(string document) // IPrinter
        {
            Console.WriteLine("Printer print: " + document);
        }
    }
}
