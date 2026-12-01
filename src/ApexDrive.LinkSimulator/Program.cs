using System.IO.Pipes;
using System.Text.Json;
using ApexDrive;
var frame=new LinkFrame(1,true,true,false,true,true,0,850,85,90,13.8,0);
bool transmit=true;
Console.WriteLine("P parked | D drive | R reverse | I ignition | B battery | L signal loss | Q quit");
using var cancel=new CancellationTokenSource();
var server=Task.Run(async ()=>{
 while(!cancel.IsCancellationRequested){
  try{
   using var pipe=new NamedPipeServerStream("ApexDrive.Link.v1",PipeDirection.Out,1,PipeTransmissionMode.Byte,PipeOptions.Asynchronous|PipeOptions.CurrentUserOnly);
   await pipe.WaitForConnectionAsync(cancel.Token);
   using var writer=new StreamWriter(pipe){AutoFlush=true};
   while(!cancel.IsCancellationRequested){
    if(Volatile.Read(ref transmit)) await writer.WriteLineAsync(JsonSerializer.Serialize(Volatile.Read(ref frame)));
    await Task.Delay(100,cancel.Token);
   }
  }catch(IOException){}catch(OperationCanceledException){break;}
 }
});
while(true){
 var key=Console.ReadKey(true).Key;
 if(key==ConsoleKey.Q)break;
 var f=Volatile.Read(ref frame);
 switch(key){
 case ConsoleKey.P:f=f with{SpeedMph=0,Rpm=850,ParkingBrake=true,Reverse=false,BoostPsi=0};break;
 case ConsoleKey.D:f=f with{SpeedMph=35,Rpm=2100,ParkingBrake=false,Reverse=false,Ignition=true,EngineRunning=true,BoostPsi=12};break;
 case ConsoleKey.R:f=f with{SpeedMph=2,Rpm=950,ParkingBrake=false,Reverse=true,Ignition=true,EngineRunning=true};break;
 case ConsoleKey.I:f=f with{Ignition=!f.Ignition,EngineRunning=!f.Ignition,SpeedMph=0,Rpm=f.Ignition?0:850,ParkingBrake=true,Reverse=false};break;
 case ConsoleKey.B:f=f with{BatteryPercent=f.BatteryPercent==10?85:10};break;
 case ConsoleKey.L:Volatile.Write(ref transmit,!Volatile.Read(ref transmit));break;
 }
 Volatile.Write(ref frame,f);
 Console.WriteLine(JsonSerializer.Serialize(f)+" transmitting="+transmit);
}
cancel.Cancel();
await server;