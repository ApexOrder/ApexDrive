using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Win32;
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
    private CancellationTokenSource? _link;
    private bool _linkMode;
    private Window? _returnWindow;
    private bool _pcMode;
    private readonly MediaPlayer _music = new();
    private string? _game;
    private string GameConfig => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ApexDrive", "game.txt");
    private string _page = "Home";

    public MainWindow()
    {
        InitializeComponent();
        _ready = true;
        _music.Volume = 0.5;
        _music.MediaFailed += (_, e) => ModuleStatus.Text = e.ErrorException.Message;
        _music.MediaEnded += (_, _) => { _music.Stop(); ModuleStatus.Text = "Track finished"; };
        try { if (File.Exists(GameConfig)) _game = File.ReadAllText(GameConfig); } catch (IOException) { }
        Closed += (_, _) => { _returnWindow?.Close(); _link?.Cancel(); _clock.Stop(); _music.Close(); };
        _clock.Tick += (_, _) => Render();
        _clock.Start();
        Render();
    }

    private void SimulatorChanged(object sender, RoutedEventArgs e)
    {
        if (!_ready || _linkMode) return;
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

    private void LinkChanged(object sender, RoutedEventArgs e)
    {
        if (!_ready) return;
        _link?.Cancel();
        _linkMode = ExternalLink.IsChecked == true;
        ManualControls.IsEnabled = !_linkMode;
        if (!_linkMode) { LinkDetails.Text=""; SimulatorChanged(this,new RoutedEventArgs()); return; }
        _vehicle.DataValid=false;
        _page="Home";
        Render();
        var source=new CancellationTokenSource();
        _link=source;
        _=Task.Run(async ()=>{
            try { await LinkClient.RunAsync(f => Dispatcher.BeginInvoke(new Action(()=>{
                if (!_linkMode || source.IsCancellationRequested) return;
                _vehicle.DataValid=f?.DataValid==true;
                if(f!=null){
                    _vehicle.Ignition=f.Ignition; _vehicle.EngineRunning=f.EngineRunning;
                    _vehicle.Reverse=f.Reverse; _vehicle.ParkingBrake=f.ParkingBrake;
                    _vehicle.SpeedMph=f.SpeedMph; _vehicle.Rpm=f.Rpm; _vehicle.BatteryPercent=f.BatteryPercent;
                    _vehicle.CoolantC=f.CoolantC; _vehicle.BatteryVolts=f.BatteryVolts;
                    LinkDetails.Text=$"Coolant {f.CoolantC:F1} °C | Boost {f.BoostPsi:F1} psi | {f.BatteryVolts:F1} V";
                }
                if(!_vehicle.DataValid) LinkDetails.Text="External link signal lost";
                if(!_vehicle.IsParked && (_page=="Gaming" || _page=="Desktop")) _page="Home";
                Render();
            })),source.Token); } catch(OperationCanceledException){}
        });
    }

    private void Render()
    {
        if (!_ready) return;
        if (_pcMode && !_vehicle.IsParked) ReturnToCar();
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
        ReverseOverlay.Visibility = _vehicle.DataValid && _vehicle.Reverse ? Visibility.Visible : Visibility.Collapsed;
        MusicPanel.Visibility = _page == "Music" ? Visibility.Visible : Visibility.Collapsed;
        GamePanel.Visibility = _page == "Gaming" && _vehicle.IsParked ? Visibility.Visible : Visibility.Collapsed;
        ModulePanel.Visibility = MusicPanel.Visibility == Visibility.Visible || GamePanel.Visibility == Visibility.Visible ? Visibility.Visible : Visibility.Collapsed;
        Tiles.Visibility = ModulePanel.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
        InformationText.Text = _vehicle.IsLowBattery
            ? "LOW AUXILIARY BATTERY: below 15%. Shutdown is simulated; no host power action."
            : !_vehicle.DataValid
            ? "Vehicle signal unavailable: restricted mode enforced."
            : _page == "Home"
            ? "Select a module. Music and gaming are available in this developer preview."
            : $"{_page} selected.";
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
    private void Desktop_Click(object sender, RoutedEventArgs e)
    {
        if (!_vehicle.IsParked || _pcMode) return;
        _pcMode=true;
        _page="Desktop";
        var button=new Button { Content="RETURN TO APEXDRIVE", Padding=new Thickness(12), FontSize=16 };
        button.Click += (_,_) => ReturnToCar();
        _returnWindow=new Window { Title="ApexDrive return", Content=button, SizeToContent=SizeToContent.WidthAndHeight, WindowStyle=WindowStyle.None, ResizeMode=ResizeMode.NoResize, Topmost=true, ShowInTaskbar=false, WindowStartupLocation=WindowStartupLocation.Manual };
        _returnWindow.Left=SystemParameters.WorkArea.Right-260;
        _returnWindow.Top=SystemParameters.WorkArea.Top+12;
        _returnWindow.Show();
        Hide();
    }

    private void ReturnToCar()
    {
        _pcMode=false;
        _returnWindow?.Close();
        _returnWindow=null;
        _page="Home";
        Show();
        WindowState=WindowState.Maximized;
        Activate();
        Render();
    }

    private void Home_Click(object sender, RoutedEventArgs e) => OpenPage("Home");
    private void ChooseMusic_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Audio|*.mp3;*.wav;*.wma;*.m4a;*.aac|All files|*.*" };
        if (dialog.ShowDialog() != true) return;
        _music.Open(new Uri(dialog.FileName)); _music.Play(); ModuleStatus.Text = Path.GetFileName(dialog.FileName);
    }
    private void Play_Click(object sender, RoutedEventArgs e) => _music.Play();
    private void Pause_Click(object sender, RoutedEventArgs e) => _music.Pause();
    private void VolumeChanged(object sender, RoutedPropertyChangedEventArgs<double> e) { if (_ready) _music.Volume = e.NewValue; }
    private void ChooseGame_Click(object sender, RoutedEventArgs e)
    {
        if (!_vehicle.IsParked) return;
        var dialog = new OpenFileDialog { Filter = "Windows executable|*.exe" };
        if (dialog.ShowDialog() != true) return;
        _game = dialog.FileName;
        try { Directory.CreateDirectory(Path.GetDirectoryName(GameConfig)!); File.WriteAllText(GameConfig, _game); ModuleStatus.Text = Path.GetFileName(_game); } catch (Exception ex) { ModuleStatus.Text = ex.Message; }
    }
    private void LaunchGame_Click(object sender, RoutedEventArgs e)
    {
        if (!_vehicle.IsParked || _game == null || !File.Exists(_game)) { ModuleStatus.Text = "Select a valid game while parked."; return; }
        try { Process.Start(new ProcessStartInfo(_game) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(_game)! }); ModuleStatus.Text = "Game launched. Desktop testing only."; } catch (Exception ex) { ModuleStatus.Text = ex.Message; }
    }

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
