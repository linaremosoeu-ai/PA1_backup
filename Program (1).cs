namespace PA1
{
    internal class Program
    {
        static void Main(string[] args)
    
        {
            List<SmartDevice> devices = new List<SmartDevice>();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== SMART DEVICE SYSTEM =====");
                Console.WriteLine("1. Add Device");
                Console.WriteLine("2. View Devices");
                Console.WriteLine("3. Remove Device");
                Console.WriteLine("4. Update Device");
                Console.WriteLine("5. Exit");
                Console.Write("Choose option: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        AddDevice(devices);
                        break;

                    case "2":
                        ViewDevices(devices);
                        break;

                    case "3":
                        RemoveDevice(devices);
                        break;

                   
                    case "4":
                        UpdateDevice(devices);
                        break;

                    case "5":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
        static void AddDevice(List<SmartDevice> devices)    
        {
            Console.WriteLine("\nChoose Device Type:");
            Console.WriteLine("1. Smart Light");
            Console.WriteLine("2. Smart Door Lock");
            Console.WriteLine("3. Smart Thermostat");

            string type = Console.ReadLine();

            Console.Write("Device ID: ");
            string id = Console.ReadLine();

            Console.Write("Device Name: ");
            string name = Console.ReadLine();

            Console.Write("Manufacturer Name: ");
            string mName = Console.ReadLine();

            Console.Write("Manufacturer Country: ");
            string mCountry = Console.ReadLine();

            Manufacturer manufacturer = new Manufacturer(mName, mCountry);

            SmartDevice device = null;

            switch (type)
            {
                case "1":
                    Console.Write("Brightness: ");
                    int brightness = Convert.ToInt32(Console.ReadLine());

                    device = new SmartLight(id, name, manufacturer, brightness);
                    break;

                case "2":
                    Console.Write("Battery Level: ");
                    int battery = Convert.ToInt32(Console.ReadLine());

                    device = new SmartDoorLock(id, name, manufacturer, battery);
                    break;

                case "3":
                    Console.Write("Temperature: ");
                    double temp = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Battery Level: ");
                    int batt = Convert.ToInt32(Console.ReadLine());

                    device = new SmartThermostat(id, name, manufacturer, temp, batt);
                    break;
            }

            if (device != null)
            {
                devices.Add(device);
                Console.WriteLine("Device added successfully!");
            }
        }

        static void ViewDevices(List<SmartDevice> devices)
        {
            Console.WriteLine("\n===== DEVICE LIST =====");

            if (devices.Count == 0)
            {
                Console.WriteLine("No devices found.");
                return;
            }

            foreach (SmartDevice device in devices)
            {
                Console.WriteLine(device);              // ToString()
                Console.WriteLine(device.GetStatus());  // Polymorphism
                Console.WriteLine("----------------------");
            }
        }

        static void RemoveDevice(List<SmartDevice> devices)

        {
            Console.Write("Enter Device ID to remove: ");
            string id = Console.ReadLine();

            SmartDevice found = devices.Find(d => d.DeviceId == id);

            if (found != null)
            {
                devices.Remove(found);
                Console.WriteLine("Device removed.");
            }
            else
            {
                Console.WriteLine("Device not found.");
            }
        }

        static void UpdateDevice(List<SmartDevice> devices)
        
        {
            Console.Write("Enter Device ID to update: ");
            string id = Console.ReadLine();

            SmartDevice device = devices.Find(d => d.DeviceId == id);

            if (device == null)
            {
                Console.WriteLine("Device not found.");
                return;
            }

            Console.Write("New Device Name: ");
            string name = Console.ReadLine();

            if (!string.IsNullOrEmpty(name))
            {
                device.DeviceName = name;
            }


            if (device is SmartLight light)
            {
                Console.Write("New Brightness: ");
                string input = Console.ReadLine();

                if (!string.IsNullOrEmpty(input))
                {
                        light.Brightness = Convert.ToInt32(input);
                }
            }   


            else if (device is SmartDoorLock lockDevice)
            {
                Console.Write("Toggle lock? (y/n): ");
                string toggle = Console.ReadLine();

                if (toggle.ToLower() == "y")
                {
                    lockDevice.IsLocked = !lockDevice.IsLocked;
                }

                Console.Write("New Battery Level: ");
                string battery = Console.ReadLine();

                if (!string.IsNullOrEmpty(battery))
                {
                    lockDevice.BatteryLevel = Convert.ToInt32(battery);
                }
            }

            else if (device is SmartThermostat thermo)
            {
                Console.Write("New Temperature: ");
                string temp = Console.ReadLine();

                if (!string.IsNullOrEmpty(temp))
                {
                    thermo.Temperature = Convert.ToDouble(temp);
                }

                Console.Write("New Battery Level: ");
                string battery = Console.ReadLine();

                if (!string.IsNullOrEmpty(battery))
                {
                    thermo.BatteryLevel = Convert.ToInt32(battery);
                }
            }

            Console.WriteLine("\nDevice found:");
            Console.WriteLine(device);

            Console.WriteLine("\nLeave blank to keep current value.");
                    
                Console.WriteLine("Device updated successfully!");

        }
    }
}