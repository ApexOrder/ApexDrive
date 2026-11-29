# Building and testing ApexDrive

## Download a Windows build

Go to the GitHub repository, select **Actions**, open the latest successful **Build ApexDrive for Windows** workflow run, then download the **ApexDrive-v0.1-win-x64** artifact ZIP.

Extract the entire ZIP, then run ApexDrive.exe. It is a self-contained .NET 10 Windows x64 build.

Windows SmartScreen may warn about unsigned development applications. Inspect the repository and confirm you trust the build before choosing to run it.

## Building locally

On Windows 11, install the .NET 10 SDK and run:

```powershell
dotnet restore ApexDrive.sln
dotnet run --project src/ApexDrive/ApexDrive.csproj
```

## Try the simulator

- Set speed above zero and confirm Gaming and Desktop become unavailable.
- Engage reverse and confirm the reverse-camera placeholder overrides the interface.
- Disable vehicle data and confirm restricted mode.
- Drop auxiliary battery below 15% and confirm a warning.
- With speed zero, parking brake engaged, valid data and reverse disengaged, confirm Parked Mode.

This initial preview does not launch games or integrate with vehicle electronics; it is intended to validate window rendering, driver restrictions, and simulator interactions.
