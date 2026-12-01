using System.IO;
using System.IO.Pipes;
using System.Text.Json;
namespace ApexDrive;
public sealed record LinkFrame(int Version, bool Ignition, bool EngineRunning, bool Reverse, bool ParkingBrake, bool DataValid, int SpeedMph, int Rpm, int BatteryPercent, double CoolantC, double BatteryVolts, double BoostPsi);
public static class LinkClient
{
 public static async Task RunAsync(Action<LinkFrame?> receive, CancellationToken token)
 {
  while (!token.IsCancellationRequested)
  {
   try {
    using var pipe = new NamedPipeClientStream(".", "ApexDrive.Link.v1", PipeDirection.In, PipeOptions.Asynchronous);
    await pipe.ConnectAsync(1000, token);
    using var reader = new StreamReader(pipe);
    while (!token.IsCancellationRequested) {
     using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
     timeout.CancelAfter(1000);
     var line = await reader.ReadLineAsync(timeout.Token);
     if (line == null) break;
     var f = JsonSerializer.Deserialize<LinkFrame>(line);
     receive(f is {Version:1, SpeedMph:>=0 and <=200, Rpm:>=0 and <=9000, BatteryPercent:>=0 and <=100} ? f : null);
    }
   } catch(Exception ex) when(ex is IOException or TimeoutException or OperationCanceledException or JsonException) {}
   receive(null);
   if (!token.IsCancellationRequested) await Task.Delay(300,token);
  }
 }
}