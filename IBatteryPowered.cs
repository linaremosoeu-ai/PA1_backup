namespace PA1
{
    public interface IBatteryPowered
    {
        int BatteryLevel { get; }
        string Charge();
    }
}