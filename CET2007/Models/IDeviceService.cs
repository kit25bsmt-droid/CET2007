using System.Collections.Generic;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Interfaces
{
    public interface IDeviceService
    {
        void AddDevice(Device device);

        void UpdateDeviceStatus(int deviceId, DeviceStatus status);

        Device SearchDevice(int deviceId);

        List<Device> GetAllDevices();
    }
}