namespace PA1
{
    public class SmartLight : SmartDevice
    {
        public int Brightness { get; set; }

        public SmartLight() { }

        public SmartLight(string deviceId, string name, Manufacturer manufacturer, int brightness)
            : base(deviceId, name, manufacturer)
        {
            Brightness = brightness;
        }

        public override string GetStatus()
        {
            return $"Brightness: {Brightness}% | Power: {GetPowerStatus()}";
        }
    }
}