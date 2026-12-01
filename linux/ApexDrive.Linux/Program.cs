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
 readonly StackPanel page=new(){Spacing=16};
 static IBrush Tone(string hex)=>new SolidColorBrush(Color.Parse(hex));
 static TextBlock Label(string text,double size,string color="#E2E5E9")=>new(){Text=text,FontSize=size,Foreground=Tone(color),TextWrapping=TextWrapping.Wrap};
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
  Title="ApexDrive OS — developer preview";Width=1100;Height=700;MinWidth=640;MinHeight=420;Background=Tone("#090B0E");
  try{if(File.Exists(config)){var saved=File.ReadAllText(config).Trim();if(new[]{"Home","Car","Gaming","PC"}.Contains(saved))startup=saved;}}catch{}
  var root=new StackPanel{Margin=new Thickness(24),Spacing=16};
  var header=new Grid{ColumnDefinitions=new ColumnDefinitions("*,Auto")};
  var brand=new StackPanel{Spacing=5};
  brand.Children.Add(Label("A P E X D R I V E",25));
  brand.Children.Add(Label("A U T O M O T I V E   O S",10,"#89929E"));
  header.Children.Add(brand);
  status.FontSize=13;status.VerticalAlignment=VerticalAlignment.Center;Grid.SetColumn(status,1);header.Children.Add(status);
  root.Children.Add(header);
  root.Children.Add(new Border{Height=1,Background=Tone("#30353C")});
  root.Children.Add(page);
  message.Foreground=Tone("#A0A8B4");message.FontSize=13;root.Children.Add(message);
  var dev=new StackPanel{Spacing=4};
  var controls=new WrapPanel();
  controls.Children.Add(Make("Simulate parked",()=>{valid=true;parked=true;speed=0;rpm=850;if(pendingStartup){pendingStartup=false;if(startup=="Gaming"||startup=="PC")mode=startup;}Render();}));
  controls.Children.Add(Make("Simulate driving",()=>{valid=true;parked=false;speed=35;rpm=2100;pendingStartup=false;Render();}));
  controls.Children.Add(Make("Signal lost",()=>{valid=false;parked=false;pendingStartup=false;Render();}));
  controls.Children.Add(Make("Low battery",()=>{battery=10;Render();}));
  dev.Children.Add(controls);
  root.Children.Add(new Expander{Header="Developer simulator · not for road use",Content=dev});
  Content=new ScrollViewer{Content=root};
  if(startup=="Car"||startup=="Gaming"||startup=="PC")mode="Car";
  Render();
  var dashboard=Content;
  var wordmark=new TextBlock{Text="A P E X D R I V E",FontSize=38,FontWeight=FontWeight.Medium,Foreground=new SolidColorBrush(Color.Parse("#E2E5E9")),HorizontalAlignment=HorizontalAlignment.Center};
  var line=new Border{Width=240,Height=1,Background=new SolidColorBrush(Color.Parse("#A0A8B4")),HorizontalAlignment=HorizontalAlignment.Center};
  var subtitle=new TextBlock{Text="A U T O M O T I V E   O S",FontSize=11,Foreground=new SolidColorBrush(Color.Parse("#89929E")),HorizontalAlignment=HorizontalAlignment.Center};
  var progress=new ProgressBar{Minimum=0,Maximum=100,Width=180,Height=2,HorizontalAlignment=HorizontalAlignment.Center,Foreground=new SolidColorBrush(Color.Parse("#A0A8B4"))};
  var splash=new StackPanel{Spacing=16,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Opacity=0};
  splash.Children.Add(wordmark);splash.Children.Add(line);splash.Children.Add(subtitle);splash.Children.Add(progress);
  var screen=new Border{Background=new SolidColorBrush(Color.Parse("#090B0E")),Child=splash};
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
 Button Make(string label,Action action){var b=new Button{Content=label,Margin=new Thickness(3),Padding=new Thickness(18,12),FontSize=16,MinHeight=48,Background=Tone("#171B21"),Foreground=Tone("#E2E5E9"),BorderBrush=Tone("#353B44"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(6),HorizontalAlignment=HorizontalAlignment.Stretch,HorizontalContentAlignment=HorizontalAlignment.Left};b.Click+=(_,_)=>action();return b;}
 Button ModeTile(string title,string description,string number,Action action,bool enabled)
 {
  var b=Make(title,action);b.IsEnabled=enabled;b.MinHeight=190;b.HorizontalContentAlignment=HorizontalAlignment.Stretch;
  var stack=new StackPanel{Spacing=14};
  stack.Children.Add(Label(number,12,"#8297B0"));
  stack.Children.Add(new Border{Height=1,Background=Tone("#444B55")});
  stack.Children.Add(Label(title,25));
  stack.Children.Add(Label(description,13,"#A0A8B4"));
  stack.Children.Add(Label(enabled?"ENTER  →":"PARKED ONLY",11,"#8297B0"));
  b.Content=stack;return b;
 }
 Border Gauge(string value,string unit,string name)
 {
  var s=new StackPanel{Spacing=5};s.Children.Add(Label(name,12,"#89929E"));s.Children.Add(Label(value,36));s.Children.Add(Label(unit,13,"#A0A8B4"));
  return new Border{Background=Tone("#13171C"),BorderBrush=Tone("#30353C"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(6),Padding=new Thickness(18),Margin=new Thickness(3),Child=s};
 }
 void Go(string target){pendingStartup=false;mode=target;message.Text="";Render();}
 readonly List<Button> cards=new();
 Button Hero(string label,Action action)
 {
  var button=Make(label,action);button.MinHeight=122;button.HorizontalContentAlignment=HorizontalAlignment.Stretch;
  var art=new Avalonia.Controls.Shapes.Path{Data=Geometry.Parse(label switch {
   "Navigation"=>"M 8,32 L 30,4 L 23,28 L 15,24 Z",
   "Music & media"=>"M 12,28 L 12,8 L 30,4 L 30,24 L 24,30 L 18,26 L 24,21 L 24,12 L 18,14 L 18,29 L 12,34 L 6,30 Z",
   "Phone & contacts"=>"M 8,4 L 16,4 L 19,13 L 14,17 L 22,25 L 27,20 L 35,24 L 35,32 L 28,36 L 15,30 L 6,18 Z",
   _=>"M 5,8 L 35,8 L 35,29 L 5,29 Z M 15,34 L 25,34 L 25,37 L 15,37 Z"
  }),Fill=Tone("#899EB6"),Width=42,Height=42,Stretch=Stretch.Uniform,HorizontalAlignment=HorizontalAlignment.Right,Opacity=0.75};
  var panel=new StackPanel{Spacing=12};panel.Children.Add(art);panel.Children.Add(Label(label,18));
  button.Content=panel;return button;
 }
 void Add(string label,Action action){if(label=="← Mode selection")page.Children.Add(Make(label,action));else cards.Add(Hero(label,action));}
 void Placeholder(string label)=>Add(label,()=>message.Text=label+" — planned, not implemented");
 void FlushCards()
 {
  var grid=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,*")};
  for(int i=0;i<cards.Count;i++){if(i%3==0)grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));Grid.SetRow(cards[i],i/3);Grid.SetColumn(cards[i],i%3);grid.Children.Add(cards[i]);}
  page.Children.Add(grid);cards.Clear();
 }
 void Render()
 {
  if(!Allowed&&(mode=="Gaming"||mode=="PC")){mode="Car";WindowState=WindowState.Normal;}
  status.Text=(!valid?"SIGNAL LOST — RESTRICTED":parked?"PARKED (SIMULATED)":"DRIVING (SIMULATED)")+(battery<=15?" | LOW BATTERY":"");
  status.Foreground=Tone(!valid||battery<=15?"#E6B46A":"#A0A8B4");
  page.Children.Clear();cards.Clear();
  if(mode=="Home"){
   page.Children.Add(Label("Select your mode",28));
   page.Children.Add(Label("One system. Three experiences.",14,"#89929E"));
   var tiles=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,*")};
   var car=ModeTile("CAR","Infotainment & vehicle","01",()=>Go("Car"),true);
   var game=ModeTile("GAMING","Games & entertainment","02",()=>Go("Gaming"),Allowed);
   var pc=ModeTile("PC","Desktop & applications","03",()=>Go("PC"),Allowed);
   Grid.SetColumn(game,1);Grid.SetColumn(pc,2);tiles.Children.Add(car);tiles.Children.Add(game);tiles.Children.Add(pc);page.Children.Add(tiles);
   return;
  }
  Add("← Mode selection",()=>Go("Home"));
  page.Children.Add(Label(mode.ToUpperInvariant()+" MODE",28));
  if(mode=="Car"){
   var metrics=new Grid{ColumnDefinitions=new ColumnDefinitions("*,*,*")};
   var a=Gauge(valid?speed.ToString():"—","mph","SPEED");var b=Gauge(valid?rpm.ToString():"—","rpm","ENGINE");var d=Gauge(valid?battery.ToString():"—","%","AUX BATTERY");Grid.SetColumn(b,1);Grid.SetColumn(d,2);metrics.Children.Add(a);metrics.Children.Add(b);metrics.Children.Add(d);page.Children.Add(metrics);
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
  FlushCards();
  var settings=new StackPanel{Spacing=10};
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
