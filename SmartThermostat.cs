namespace PA1
{
    public class SmartThermostat : SmartDevice, IBatteryPowered
    {
        public double Temperature { get; set; }
        public int BatteryLevel { get; set; }

        public SmartThermostat() { }

        public SmartThermostat(string deviceId, string name, Manufacturer manufacturer, double temperature, int batteryLevel)
            : base(deviceId, name, manufacturer)
        {
            Temperature = temperature;
            BatteryLevel = batteryLevel;
        }

        public string Charge()
        {
            BatteryLevel = 100;
            return "Thermostat fully charged.";
        }

        public override string GetStatus()
        {
            return $"Temperature: {Temperature}°C | Battery: {BatteryLevel}% | Power: {GetPowerStatus()}";
        }
    }
}