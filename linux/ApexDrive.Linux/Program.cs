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
 readonly StackPanel page=new(){Spacing=12};
 readonly TextBlock status=new(){FontSize=18,TextWrapping=TextWrapping.Wrap};
 readonly TextBlock message=new(){TextWrapping=TextWrapping.Wrap};
 readonly string config=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ApexDrive","startup-mode");
 string mode="Home", startup="Home";
 bool parked=false,valid=false;
 int speed=0,rpm=0,battery=85;
 bool pendingStartup=true;
 bool Allowed=>valid&&parked;
 public Dashboard()
 {
  Title="ApexDrive OS — developer preview";Width=1100;Height=700;
  try{if(File.Exists(config)){var saved=File.ReadAllText(config).Trim();if(new[]{"Home","Car","Gaming","PC"}.Contains(saved))startup=saved;}}catch{}
  var root=new StackPanel{Margin=new Thickness(24),Spacing=16};
  root.Children.Add(new TextBlock{Text="APEXDRIVE OS",FontSize=38,FontWeight=FontWeight.Bold,Foreground=Brushes.DodgerBlue});
  root.Children.Add(new TextBlock{Text="SIMULATION ONLY — not for road use"});
  root.Children.Add(status);root.Children.Add(page);root.Children.Add(message);
  var dev=new StackPanel{Spacing=4};
  var controls=new WrapPanel();
  controls.Children.Add(Make("Simulate parked",()=>{valid=true;parked=true;speed=0;rpm=850;if(pendingStartup){pendingStartup=false;if(startup=="Gaming"||startup=="PC")mode=startup;}Render();}));
  controls.Children.Add(Make("Simulate driving",()=>{valid=true;parked=false;speed=35;rpm=2100;pendingStartup=false;Render();}));
  controls.Children.Add(Make("Signal lost",()=>{valid=false;parked=false;pendingStartup=false;Render();}));
  controls.Children.Add(Make("Low battery",()=>{battery=10;Render();}));
  dev.Children.Add(controls);
  root.Children.Add(new Expander{Header="Developer simulator",Content=dev});
  Content=new ScrollViewer{Content=root};
  if(startup=="Car"||startup=="Gaming"||startup=="PC")mode="Car";
  Render();
  var dashboard=Content;
  var logo=new Avalonia.Controls.Shapes.Path
  {
   Data=Geometry.Parse("M 8,100 L 65,8 L 122,100 L 96,100 L 65,47 L 34,100 Z M 48,82 L 82,82 L 91,98 L 39,98 Z"),
   Fill=Brushes.DodgerBlue,Width=130,Height=110,Stretch=Stretch.Uniform,
   HorizontalAlignment=HorizontalAlignment.Center
  };
  var wordmark=new TextBlock{Text="APEXDRIVE",FontSize=48,FontWeight=FontWeight.Bold,Foreground=Brushes.White,HorizontalAlignment=HorizontalAlignment.Center};
  var subtitle=new TextBlock{Text="A U T O M O T I V E   O S",FontSize=13,Foreground=Brushes.LightSteelBlue,HorizontalAlignment=HorizontalAlignment.Center};
  var progress=new ProgressBar{Minimum=0,Maximum=100,Width=240,Height=4,HorizontalAlignment=HorizontalAlignment.Center};
  var splash=new StackPanel{Spacing=18,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Opacity=0};
  splash.Children.Add(logo);splash.Children.Add(wordmark);splash.Children.Add(subtitle);splash.Children.Add(progress);
  var screen=new Border{Background=new SolidColorBrush(Color.Parse("#080F19")),Child=splash};
  Content=screen;
  var clock=Stopwatch.StartNew();
  var timer=new Avalonia.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(16)};
  timer.Tick+=(_,_)=>{
   double t=clock.Elapsed.TotalSeconds;
   splash.Opacity=Math.Clamp(Math.Min(t/0.55,(2.5-t)/0.35),0,1);
   progress.Value=Math.Clamp((t-0.25)/1.9*100,0,100);
   if(t>=2.5){timer.Stop();Content=dashboard;}
  };
  Closed+=(_,_)=>timer.Stop();
  Opened+=(_,_)=>{clock.Restart();timer.Start();};
 }
 Button Make(string label,Action action){var b=new Button{Content=label,Margin=new Thickness(4),Padding=new Thickness(18),FontSize=18};b.Click+=(_,_)=>action();return b;}
 void Go(string target){pendingStartup=false;mode=target;message.Text="";Render();}
 void Add(string label,Action action)=>page.Children.Add(Make(label,action));
 void Placeholder(string label)=>Add(label,()=>message.Text=label+" — planned, not implemented");
 void Render()
 {
  if(!Allowed&&(mode=="Gaming"||mode=="PC")){mode="Car";WindowState=WindowState.Normal;}
  status.Text=(!valid?"SIGNAL LOST — RESTRICTED":parked?"PARKED (SIMULATED)":"DRIVING (SIMULATED)")+(battery<=15?" | LOW BATTERY":"");
  page.Children.Clear();
  if(mode=="Home"){
   Add("CAR MODE",()=>Go("Car"));
   var g=Make("GAMING MODE",()=>Go("Gaming"));g.IsEnabled=Allowed;page.Children.Add(g);
   var p=Make("PC MODE",()=>Go("PC"));p.IsEnabled=Allowed;page.Children.Add(p);
   return;
  }
  Add("← Mode selection",()=>Go("Home"));
  page.Children.Add(new TextBlock{Text=mode.ToUpperInvariant()+" MODE",FontSize=28});
  if(mode=="Car"){
   page.Children.Add(new TextBlock{Text=valid?$"{speed} mph     {rpm} RPM     {battery}% battery":"Vehicle data unavailable",FontSize=28});
   foreach(var item in new[]{"Navigation","Music & media","Phone & contacts","Vehicle gauges","Diagnostics","Parking assistance"})Placeholder(item);
  }else if(mode=="Gaming"){
   Add("Steam Big Picture",()=>Launch("steam","-bigpicture"));
   Add("Heroic — Epic / GOG / Amazon",()=>Launch("flatpak","run","com.heroicgameslauncher.hgl"));
   Add("Lutris — other libraries",()=>Launch("flatpak","run","net.lutris.Lutris"));
   Placeholder("My games");Placeholder("Controller settings");
  }else if(mode=="PC"){
   Add("Linux desktop",()=>{if(Allowed)WindowState=WindowState.Minimized;});
   foreach(var item in new[]{"Web browser","File manager","App store","Installed apps","Terminal"})Placeholder(item);
  }
  var settings=new StackPanel{Spacing=6};
  settings.Children.Add(new TextBlock{Text="Default startup mode"});
  var choices=new[]{"Home","Car","Gaming","PC"};
  var selector=new ComboBox{ItemsSource=choices,SelectedItem=startup};
  selector.SelectionChanged+=(_,_)=>{if(selector.SelectedItem is string choice){try{Directory.CreateDirectory(System.IO.Path.GetDirectoryName(config)!);File.WriteAllText(config,choice);startup=choice;message.Text="Startup preference saved";}catch(Exception e){message.Text=e.Message;}}};
  settings.Children.Add(selector);
  settings.Children.Add(new TextBlock{Text="Gaming and PC require valid parked status. Bluetooth, Wi-Fi, audio and brightness controls are planned.",TextWrapping=TextWrapping.Wrap});
  page.Children.Add(new Expander{Header="Settings",Content=settings});
 }
 void Launch(string executable,params string[] args){if(!Allowed)return;try{var p=new ProcessStartInfo(executable){UseShellExecute=false};foreach(var arg in args)p.ArgumentList.Add(arg);Process.Start(p);message.Text="Launcher requested";}catch(Exception e){message.Text=e.Message;}}
}
