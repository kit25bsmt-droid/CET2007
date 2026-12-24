using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Utilities;
using System.Net;

DeviceService deviceService = new DeviceService();
FileLogger logger = FileLogger.Instance;
FileService fileService = new FileService();
Console.WriteLine("Log file location: " +
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "device_log.txt"));

List<Device> savedDevices = fileService.LoadDevices();

foreach (Device device in savedDevices)
{
    deviceService.AddDevice(device);
}

while (true)
{
    Console.WriteLine("\n=== IoT DEVICE MONITOR ===");
    Console.WriteLine("1. Add Device");
    Console.WriteLine("2. View All Devices");
    Console.WriteLine("3. Search Device");
    Console.WriteLine("4. Update Device Status");
    Console.WriteLine("5. Sort Devices");
    Console.WriteLine("6. Save Devices");
    Console.WriteLine("7. Exit");
    Console.WriteLine("===========================");
    Console.Write("Select an option: ");

    string choice = Console.ReadLine() ?? "";

    if (choice == "1")
    {
        try
        {
            Console.Write("Enter Device ID: ");
            int id;

            while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
            {
                Console.Write("Invalid ID. Enter a positive number: ");
            }

            Console.Write("Enter Device Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter IP Address: ");
            string ip = Console.ReadLine() ?? "";

            while (!IPAddress.TryParse(ip, out _))
            {
                Console.Write("Invalid IP address. Enter again: ");
                ip = Console.ReadLine() ?? "";
            }

            Console.WriteLine("Select Device Type:");
            Console.WriteLine("1. General Device");
            Console.WriteLine("2. Temperature Sensor");
            Console.WriteLine("3. Motion Sensor");
            Console.Write("Choice: ");

            string type = Console.ReadLine() ?? "";

            Device newDevice;

            if (type == "2")
                newDevice = new TemperatureSensor();
            else if (type == "3")
                newDevice = new MotionSensor();
            else
                newDevice = new Device();

            newDevice.DeviceId = id;
            newDevice.Name = name;
            newDevice.IPAddress = ip;
            newDevice.Status = DeviceStatus.Online;
            if (newDevice is TemperatureSensor temperatureSensor)
            {
                Console.Write("Enter temperature: ");
                double.TryParse(Console.ReadLine(), out double temperature);
                temperatureSensor.Temperature = temperature;
            }

            if (newDevice is MotionSensor motionSensor)
            {
                Console.Write("Motion detected? (true/false): ");
                bool.TryParse(Console.ReadLine(), out bool motion);
                motionSensor.MotionDetected = motion;
            }

            if (deviceService.SearchDevice(id) == null)
            {
                deviceService.AddDevice(newDevice);
                logger.Log("Device added: " + name);
                Console.WriteLine("Device added successfully!");
            }
            else
            {
                Console.WriteLine("Error: Device ID already exists.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error adding device: " + ex.Message);
        }
    }
    else if (choice == "2")
    {
        List<Device> allDevices = deviceService.GetAllDevices();

        if (allDevices.Count == 0)
        {
            Console.WriteLine("No devices found.");
        }
        else
        {
            foreach (Device device in allDevices)
            {
                Console.WriteLine("--------------------");
                Console.WriteLine("Device ID: " + device.DeviceId);
                Console.WriteLine("Name: " + device.Name);
                Console.WriteLine("IP Address: " + device.IPAddress);
                Console.WriteLine("Status: " + device.Status);
                Console.WriteLine("Device Type: " + device.GetDeviceType());
                if (device is TemperatureSensor tempSensor)
                {
                    Console.WriteLine("Temperature: " + tempSensor.Temperature);
                }

                if (device is MotionSensor motionSensor)
                {
                    Console.WriteLine("Motion Detected: " + motionSensor.MotionDetected);
                }
            }
        }
    }
    else if (choice == "3")
    {
        try
        {
            Console.Write("Enter Device ID to search: ");
            int searchId = Convert.ToInt32(Console.ReadLine());

            Device foundDevice = deviceService.SearchDevice(searchId);

            if (foundDevice != null)
            {
                Console.WriteLine("Device found!");
                Console.WriteLine("Device ID: " + foundDevice.DeviceId);
                Console.WriteLine("Name: " + foundDevice.Name);
                Console.WriteLine("IP Address: " + foundDevice.IPAddress);
                Console.WriteLine("Status: " + foundDevice.Status);
                Console.WriteLine("Device Type: " + foundDevice.GetDeviceType());
            }
            else
            {
                Console.WriteLine("Device not found.");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a valid device ID.");
        }
    }
    else if (choice == "4")
    {
        try
        {
            Console.Write("Enter Device ID: ");
            int updateId = Convert.ToInt32(Console.ReadLine());

            Device device = deviceService.SearchDevice(updateId);

            if (device != null)
            {
                Console.WriteLine("Select new status:");
                Console.WriteLine("1. Online");
                Console.WriteLine("2. Offline");
                Console.WriteLine("3. Maintenance");
                Console.Write("Enter status: ");

                string statusChoice = Console.ReadLine() ?? "";

                if (statusChoice == "1")
                    deviceService.UpdateDeviceStatus(updateId, DeviceStatus.Online);
                else if (statusChoice == "2")
                    deviceService.UpdateDeviceStatus(updateId, DeviceStatus.Offline);
                else if (statusChoice == "3")
                    deviceService.UpdateDeviceStatus(updateId, DeviceStatus.Maintenance);
                else
                    Console.WriteLine("Invalid status choice.");
            }
            else
            {
                Console.WriteLine("Device not found.");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a valid device ID.");
        }
    }
    else if (choice == "5")
    {
        List<Device> allDevices = deviceService.GetAllDevices();

        if (allDevices.Count == 0)
        {
            Console.WriteLine("No devices to sort.");
        }
        else
        {
            deviceService.BubbleSortDevices();

            Console.WriteLine("Devices sorted by ID:");

            foreach (Device device in allDevices)
            {
                Console.WriteLine("--------------------");
                Console.WriteLine("Device ID: " + device.DeviceId);
                Console.WriteLine("Name: " + device.Name);
                Console.WriteLine("IP Address: " + device.IPAddress);
                Console.WriteLine("Status: " + device.Status);
                Console.WriteLine("Device Type: " + device.GetDeviceType());
            }
        }
    }
    else if (choice == "6")
    {
        try
        {
            fileService.SaveDevices(deviceService.GetAllDevices());
            logger.Log("Device data saved to JSON file.");
            Console.WriteLine("Devices saved successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving devices: " + ex.Message);
        }
    }
    else if (choice == "7")
    {
        Console.WriteLine("Exiting application...");
        break;
    }
    else
    {
        Console.WriteLine("Invalid option. Please try again.");
    }
}

