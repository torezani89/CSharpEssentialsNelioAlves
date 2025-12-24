
using Heranca_Multipla_DeviceProject.Interfaces;

namespace Heranca_Multipla_DeviceProject.Devices
{
    class Scanner : Device, IScanner // herda de Device, implementa IScanner
    {
        // Construtor que chama o construtor da classe base
        public Scanner(int serialNumber) : base(serialNumber)
        {
        }

        public override void ProcessDoc(string document) // Device
        {
            Console.WriteLine("Scanner processing: " + document);
        }
        public void Scan(string document) // IScanner
        {
            Console.WriteLine("Scan result: " + document);
        }
    }
}
