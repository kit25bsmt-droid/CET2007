using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.Models
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "DeviceType")]
    [JsonDerivedType(typeof(TemperatureSensor), "TemperatureSensor")]
    [JsonDerivedType(typeof(MotionSensor), "MotionSensor")]
    public class Device
    {
        public int DeviceId { get; set; }
        public string Name { get; set; } = "";
        public string IPAddress { get; set; } = "";
        public DeviceStatus Status { get; set; }
        public virtual string GetDeviceType()
        {
            return "General Device";
        }
    }
}
