using Xunit;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using System.IO;
using IoTDeviceMonitor.Utilities;

namespace IoTDeviceMonitor.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void AddDevice_ShouldAddDevice()
        {
            DeviceService service = new DeviceService();
            Device device = new Device { DeviceId = 1, Name = "Smart Light" };

            service.AddDevice(device);

            Assert.Single(service.GetAllDevices());
        }

        [Fact]
        public void AddDevice_ShouldNotAddDuplicate()
        {
            DeviceService service = new DeviceService();
            Device device = new Device { DeviceId = 1 };

            service.AddDevice(device);
            service.AddDevice(device);

            Assert.Single(service.GetAllDevices());
        }

        [Fact]
        public void SearchDevice_ShouldFindDevice()
        {
            DeviceService service = new DeviceService();
            Device device = new Device { DeviceId = 1 };

            service.AddDevice(device);

            Assert.NotNull(service.SearchDevice(1));
        }

        [Fact]
        public void UpdateDeviceStatus_ShouldUpdateStatus()
        {
            DeviceService service = new DeviceService();
            Device device = new Device { DeviceId = 1 };

            service.AddDevice(device);
            service.UpdateDeviceStatus(1, DeviceStatus.Offline);

            Assert.Equal(DeviceStatus.Offline, device.Status);
        }

        [Fact]
        public void BubbleSort_ShouldSortDevicesById()
        {
            DeviceService service = new DeviceService();

            service.AddDevice(new Device { DeviceId = 3 });
            service.AddDevice(new Device { DeviceId = 1 });
            service.AddDevice(new Device { DeviceId = 2 });

            service.BubbleSortDevices();

            Assert.Equal(1, service.GetAllDevices()[0].DeviceId);
            Assert.Equal(2, service.GetAllDevices()[1].DeviceId);
            Assert.Equal(3, service.GetAllDevices()[2].DeviceId);
        }

        [Fact]
        public void SaveAndLoad_ShouldPreserveTemperatureSensor()
        {
            string testFile = "test_devices.json";

            try
            {
                List<Device> devices = new List<Device>
        {
            new TemperatureSensor
            {
                DeviceId = 10,
                Name = "Temperature Test",
                Temperature = 26.5
            }
        };

                string json = System.Text.Json.JsonSerializer.Serialize(devices,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText(testFile, json);

                string savedJson = File.ReadAllText(testFile);

                List<Device> loadedDevices =
                    System.Text.Json.JsonSerializer.Deserialize<List<Device>>(savedJson)
                    ?? new List<Device>();

                TemperatureSensor sensor =
                    Assert.IsType<TemperatureSensor>(loadedDevices[0]);

                Assert.Equal(26.5, sensor.Temperature);
            }
            finally
            {
                if (File.Exists(testFile))
                    File.Delete(testFile);
            }
        }

        [Fact]
        public void SaveAndLoad_ShouldPreserveMotionSensor()
        {
            string testFile = "test_devices.json";

            try
            {
                List<Device> devices = new List<Device>
        {
            new MotionSensor
            {
                DeviceId = 11,
                Name = "Motion Test",
                MotionDetected = true
            }
        };

                string json = System.Text.Json.JsonSerializer.Serialize(devices,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText(testFile, json);

                string savedJson = File.ReadAllText(testFile);

                List<Device> loadedDevices =
                    System.Text.Json.JsonSerializer.Deserialize<List<Device>>(savedJson)
                    ?? new List<Device>();

                MotionSensor sensor =
                    Assert.IsType<MotionSensor>(loadedDevices[0]);

                Assert.True(sensor.MotionDetected);
            }
            finally
            {
                if (File.Exists(testFile))
                    File.Delete(testFile);
            }
        }
    }
}

    