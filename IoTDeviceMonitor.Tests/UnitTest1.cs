using Xunit;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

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
    }
}