using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceMonitor.Models
{
    public class MotionSensor : Device
    {
        public bool MotionDetected { get; set; }

        public override string GetDeviceType()
        {
            return "Motion Sensor";
        }
    }
}