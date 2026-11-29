namespace ApexDrive;
public sealed class VehicleState
{
    public bool Ignition { get; set; } = true;
    public bool EngineRunning { get; set; } = true;
    public bool Reverse { get; set; }
    public bool ParkingBrake { get; set; } = true;
    public bool DataValid { get; set; } = true;
    public int SpeedMph { get; set; }
    public int Rpm { get; set; } = 850;
    public int BatteryPercent { get; set; } = 85;
    public double CoolantC { get; set; } = 90;
    public double BatteryVolts { get; set; } = 13.8;
    public bool IsParked => DataValid && SpeedMph == 0 && ParkingBrake && !Reverse;
    public bool IsLowBattery => BatteryPercent <= 15;
}
