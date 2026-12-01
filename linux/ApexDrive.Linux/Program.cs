using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Themes.Fluent;
using System.Diagnostics;

namespace ApexDrive.Linux;
internal static class Program
{
 [STAThread] public static void Main(string[] args) => AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
}
public sealed class App : Application
{
 public override void Initialize() { Styles.Add(new FluentTheme()); RequestedThemeVariant=Avalonia.Styling.ThemeVariant.Dark; }
 public override void OnFrameworkInitializationCompleted()
 {
  if(ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) desktop.MainWindow=new Dashboard();
  base.OnFrameworkInitializationCompleted();
 }
}
public sealed class Dashboard : Window
{
 readonly TextBlock status=new(){FontSize=22,TextWrapping=TextWrapping.Wrap};
 readonly TextBlock gauges=new(){FontSize=32};
 readonly TextBlock message=new(){TextWrapping=TextWrapping.Wrap};
 readonly StackPanel games=new(){Spacing=8};
 readonly Button pc=new(){Content="PC MODE"};
 readonly Button gaming=new(){Content="GAMING MODE"};
 readonly Button steam=new(){Content="Steam Big Picture"};
 readonly Button heroic=new(){Content="Heroic"};
 readonly Button lutris=new(){Content="Lutris"};
 bool parked=false;
 bool valid=false;
 int speed=0,rpm=0,battery=85;
 public Dashboard()
 {
  Title="ApexDrive OS — developer preview"; Width=1100; Height=700;
  var root=new StackPanel{Margin=new Thickness(24),Spacing=16};
  root.Children.Add(new TextBlock{Text="APEXDRIVE OS",FontSize=38,FontWeight=FontWeight.Bold,Foreground=Brushes.DodgerBlue});
  root.Children.Add(new TextBlock{Text="SIMULATION ONLY — not for road use"});
  root.Children.Add(status);root.Children.Add(gauges);
  var modes=new WrapPanel();
  modes.Children.Add(Make("CAR MODE",()=>{games.IsVisible=false;message.Text="Car dashboard";}));
  modes.Children.Add(gaming);modes.Children.Add(pc);
  gaming.Click+=(_,_)=>{if(parked&&valid)games.IsVisible=true;};
  pc.Click+=(_,_)=>{if(parked&&valid)WindowState=WindowState.Minimized;};
  root.Children.Add(modes);
  games.Children.Add(steam);games.Children.Add(heroic);games.Children.Add(lutris);
  steam.Click+=(_,_)=>Launch("steam","-bigpicture");
  heroic.Click+=(_,_)=>Launch("flatpak","run","com.heroicgameslauncher.hgl");
  lutris.Click+=(_,_)=>Launch("flatpak","run","net.lutris.Lutris");
  root.Children.Add(games);
  var controls=new WrapPanel();
  controls.Children.Add(Make("Simulate parked",()=>{valid=true;parked=true;speed=0;rpm=850;Refresh();}));
  controls.Children.Add(Make("Simulate driving",()=>{valid=true;parked=false;speed=35;rpm=2100;Refresh();}));
  controls.Children.Add(Make("Signal lost",()=>{valid=false;parked=false;Refresh();}));
  controls.Children.Add(Make("Low battery",()=>{battery=10;Refresh();}));
  root.Children.Add(controls);root.Children.Add(message);
  Content=new ScrollViewer{Content=root};Refresh();
 }
 Button Make(string label,Action action){var b=new Button{Content=label,Margin=new Thickness(4),Padding=new Thickness(16)};b.Click+=(_,_)=>action();return b;}
 void Refresh(){bool allowed=valid&&parked;status.Text=!valid?"SIGNAL LOST — RESTRICTED":parked?"PARKED (SIMULATED)":"DRIVING (SIMULATED)";gauges.Text=valid?$"{speed} mph     {rpm} RPM     {battery}% battery":"Vehicle data unavailable";gaming.IsEnabled=pc.IsEnabled=allowed;if(!allowed){games.IsVisible=false;WindowState=WindowState.Normal;}message.Text=battery<=15?"Simulated low battery — no shutdown action":"";}
 void Launch(string executable,params string[] args){if(!valid||!parked)return;try{var p=new ProcessStartInfo(executable){UseShellExecute=false};foreach(var arg in args)p.ArgumentList.Add(arg);Process.Start(p);message.Text="Launcher requested";}catch(Exception e){message.Text=e.Message;}}
}
