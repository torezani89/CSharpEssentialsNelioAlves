
using Heranca_Multipla_DeviceProject.Interfaces;

namespace Heranca_Multipla_DeviceProject.Devices
{
    //class ComboDevice : Scanner, Printer // não pode herdar de mais de uma classe.
    //Mas, pode implementar mais de uma interface
    // solucao: herda da classe abstrata Device e implementa as interfaces IScanner e IPrinter
    class ComboDevice : Device, IScanner, IPrinter
    {
        public ComboDevice(int serialNumber) : base(serialNumber)
        {
        }

        public override void ProcessDoc(string document) // Device
        {
            Console.WriteLine("ComboDevice processing: " + document);
        }

        public void Print(string document) // IPrinter
        {
            Console.WriteLine("ComboDevice print: " + document);
        }

        public void Scan(string document) // IScanner
        {
            Console.WriteLine("ComboDevice result: " + document);
        }
    }
}
