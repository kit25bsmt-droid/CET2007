using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services
{
    public class FileService
    {
        private readonly string filePath = "devices.json";

        public void SaveDevices(List<Device> devices)
        {
            try
            {
                string json = JsonSerializer.Serialize(devices, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(filePath, json);

                Console.WriteLine("Devices saved successfully!");
            }
            catch (IOException)
            {
                Console.WriteLine("Error: Unable to save the devices file.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Error: You do not have permission to save the file.");
            }
        }
        
        public List<Device> LoadDevices()
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return new List<Device>();
                }

                string json = File.ReadAllText(filePath);

                return JsonSerializer.Deserialize<List<Device>>(json,
           new JsonSerializerOptions
           {
               WriteIndented = true
           })
       ?? new List<Device>();
            }
            catch (JsonException)
            {
                Console.WriteLine("Error: The JSON file contains invalid data.");
                return new List<Device>();
            }
            catch (IOException)
            {
                Console.WriteLine("Error: Unable to read the devices file.");
                return new List<Device>();
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Error: You do not have permission to read the file.");
                return new List<Device>();
            }
        }
    }
}
        
       