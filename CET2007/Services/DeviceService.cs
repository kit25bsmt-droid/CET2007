using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
using System.Collections.Generic;

namespace IoTDeviceMonitor.Services
{
    public class DeviceService : IDeviceService
    {
        private List<Device> devices = new List<Device>();

        public void AddDevice(Device device)
        {
            if (SearchDevice(device.DeviceId) == null)
            {
                devices.Add(device);
            }
        }

        public void UpdateDeviceStatus(int deviceId, DeviceStatus status)
        {
            Device device = SearchDevice(deviceId);

            if (device != null)
            {
                device.Status = status;
            }
        }

        public Device SearchDevice(int deviceId)
        {
            foreach (Device device in devices)
            {
                if (device.DeviceId == deviceId)
                {
                    return device;
                }
            }

            return null!;
        }

        public List<Device> GetAllDevices()
        {
            return new List<Device>(devices);
        }

        public void BubbleSortDevices()
        {
            for (int i = 0; i < devices.Count - 1; i++)
            {
                for (int j = 0; j < devices.Count - i - 1; j++)
                {
                    if (devices[j].DeviceId > devices[j + 1].DeviceId)
                    {
                        Device temp = devices[j];
                        devices[j] = devices[j + 1];
                        devices[j + 1] = temp;
                    }
                }
            }
        }
    }
}
