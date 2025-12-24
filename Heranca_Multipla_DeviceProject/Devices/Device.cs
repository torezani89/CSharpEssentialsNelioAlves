
namespace Heranca_Multipla_DeviceProject.Devices
{
    abstract class Device // Classe Abstrata
    {
        public int SerialNumber { get; set; }

        protected Device(int serialNumber)
        {
            SerialNumber = serialNumber;
        }

        public abstract void ProcessDoc(string document);
    }
}
