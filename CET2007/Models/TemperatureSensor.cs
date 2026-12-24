using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Models
{
    public class TemperatureSensor : Device
    {
        public double Temperature { get; set; }

        public override string GetDeviceType()
        {
            return "Temperature Sensor";
        }
    }
}