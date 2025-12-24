using Heranca_Multipla_DeviceProject.Devices;

string letter = "My letter";
Printer printer = new Printer(1080);
printer.ProcessDoc(letter);
printer.Print(letter);

Scanner scanner = new Scanner(2003);
scanner.ProcessDoc(letter);
scanner.Scan(letter);

ComboDevice comboDevice = new ComboDevice(3001);
comboDevice.ProcessDoc(letter);
comboDevice.Scan(letter);
comboDevice.Print(letter);
