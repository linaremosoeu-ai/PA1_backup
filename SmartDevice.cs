namespace PA1
{
    public abstract class SmartDevice
    {
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
        public Manufacturer Manufacturer { get; set; }
        public bool IsOn { get; set; }

        public SmartDevice() { }

        public SmartDevice(string deviceId, string deviceName, Manufacturer manufacturer)
        {
            DeviceId = deviceId;
            DeviceName = deviceName;
            Manufacturer = manufacturer;
        }

        public void TurnOn() => IsOn = true;
        public void TurnOff() => IsOn = false;

        public string GetPowerStatus()
        {
            return IsOn ? "On" : "Off";
        }

        public abstract string GetStatus();

        public override string ToString()
        {
            return $"{GetType().Name} | ID: {DeviceId}, Name: {DeviceName}, Manufacturer: {Manufacturer?.Name}, Power: {GetPowerStatus()}";
        }
    }
}