using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace ApexDrive;

public partial class MainWindow : Window
{
    private readonly VehicleState _vehicle = new();
    private readonly DispatcherTimer _clock = new() { Interval = TimeSpan.FromSeconds(1) };
    private bool _ready;
    private string _page = "Home";

    public MainWindow()
    {
        InitializeComponent();
        _ready = true;
        _clock.Tick += (_, _) => Render();
        _clock.Start();
        Render();
    }

    private void SimulatorChanged(object sender, RoutedEventArgs e)
    {
        if (!_ready) return;
        _vehicle.Ignition = IgnitionCheck.IsChecked == true;
        _vehicle.EngineRunning = EngineCheck.IsChecked == true;
        _vehicle.Reverse = ReverseCheck.IsChecked == true;
        _vehicle.ParkingBrake = BrakeCheck.IsChecked == true;
        _vehicle.DataValid = ValidCheck.IsChecked == true;
        _vehicle.SpeedMph = (int)SpeedSlider.Value;
        _vehicle.Rpm = (int)RpmSlider.Value;
        _vehicle.BatteryPercent = (int)BatterySlider.Value;
        if (!_vehicle.IsParked && (_page == "Gaming" || _page == "Desktop"))
            _page = "Home";
        Render();
    }

    private void Render()
    {
        if (!_ready) return;
        HeaderStatus.Text = $"{DateTime.Now:HH:mm}   •   {(_vehicle.DataValid ? "VEHICLE CONNECTED" : "SIGNAL LOST")}   •   {(_vehicle.Ignition ? "IGN ON" : "IGN OFF")}";
        ModeText.Text = _vehicle.IsParked ? "PARKED MODE" : "DRIVING MODE";
        ModeText.Foreground = new SolidColorBrush(_vehicle.IsParked ? Color.FromRgb(91, 215, 159) : Color.FromRgb(255, 177, 85));
        ModeDescription.Text = $"Viewing: {_page}";
        SpeedText.Text = _vehicle.SpeedMph.ToString();
        RpmText.Text = _vehicle.Rpm.ToString();
        BatteryText.Text = $"{_vehicle.BatteryPercent}%";
        SpeedSliderLabel.Text = $"Speed: {_vehicle.SpeedMph} mph";
        RpmSliderLabel.Text = $"RPM: {_vehicle.Rpm}";
        BatterySliderLabel.Text = $"Aux battery: {_vehicle.BatteryPercent}%";
        GamingButton.IsEnabled = _vehicle.IsParked;
        DesktopButton.IsEnabled = _vehicle.IsParked;
        GamingButton.Opacity = _vehicle.IsParked ? 1 : .45;
        DesktopButton.Opacity = _vehicle.IsParked ? 1 : .45;
        ReverseOverlay.Visibility = _vehicle.Reverse ? Visibility.Visible : Visibility.Collapsed;
        InformationText.Text = _vehicle.IsLowBattery
            ? "LOW AUXILIARY BATTERY: below 15%. Shutdown is simulated; no host power action."
            : !_vehicle.DataValid
            ? "Vehicle signal unavailable: restricted mode enforced."
            : _page == "Home"
            ? "Select a module. This v0.1 prototype demonstrates screen logic; modules are not yet connected."
            : $"{_page} module selected. Functional integration is scheduled for a future version.";
    }

    private void OpenPage(string page)
    {
        if ((page == "Gaming" || page == "Desktop") && !_vehicle.IsParked) return;
        _page = page;
        Render();
    }

    private void Navigation_Click(object sender, RoutedEventArgs e) => OpenPage("Navigation");
    private void Music_Click(object sender, RoutedEventArgs e) => OpenPage("Music");
    private void Phone_Click(object sender, RoutedEventArgs e) => OpenPage("Phone");
    private void Gaming_Click(object sender, RoutedEventArgs e) => OpenPage("Gaming");
    private void Vehicle_Click(object sender, RoutedEventArgs e) => OpenPage("Vehicle");
    private void Desktop_Click(object sender, RoutedEventArgs e) => OpenPage("Desktop");

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        IgnitionCheck.IsChecked = true;
        EngineCheck.IsChecked = true;
        ReverseCheck.IsChecked = false;
        BrakeCheck.IsChecked = true;
        ValidCheck.IsChecked = true;
        SpeedSlider.Value = 0;
        RpmSlider.Value = 850;
        BatterySlider.Value = 85;
        _page = "Home";
        SimulatorChanged(this, new RoutedEventArgs());
    }
}
