namespace PA1
{
    public class SmartDoorLock : SmartDevice, IBatteryPowered
    {
        public bool IsLocked { get; set; }
        public int BatteryLevel { get; set; }

        public SmartDoorLock() { }

        public SmartDoorLock(string deviceId, string name, Manufacturer manufacturer, int batteryLevel)
            : base(deviceId, name, manufacturer)
        {
            BatteryLevel = batteryLevel;
        }

        public string Charge()
        {
            BatteryLevel = 100;
            return "Door lock fully charged.";
        }

        public override string GetStatus()
        {
            return $"Locked: {IsLocked} | Battery: {BatteryLevel}% | Power: {GetPowerStatus()}";
        }
    }
}