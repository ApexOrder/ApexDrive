# ApexDrive OS — Linux development plan

Preserve Windows WPF application. Build a separate Avalonia desktop frontend targeting .NET 10, with shared telemetry records and transport extracted from current Windows code. Do not claim automotive safety certification.

## Base system
Ubuntu 24.04 LTS minimal installation with lightweight Xfce desktop and normal user session. Validate Pascal-compatible proprietary NVIDIA driver (580 branch candidate), Vulkan 32/64-bit, HDMI and USB touchscreen on MSI before choosing driver. Keep Windows recovery path. VM tests only validate UI, not GPU or vehicle hardware.

## Gaming providers
- Steam: native client; discover installed manifests from libraryfolders.vdf and appmanifest files; launch via steam://rungameid/<id>.
- Heroic: Epic, GOG, Amazon; use upstream login/install UI; import local installed game records via versioned adapters, use verified upstream launch commands.
- Lutris: Battle.net, EA, Ubisoft, custom Windows games; delegate setup to upstream; import installed entries and verify launch command per version.
- itch.io, native apps and custom games: desktop entries or user-selected executable, arguments stored separately without shell interpolation.
- RetroArch: optional emulator integration; user supplies lawful game files.
- Xbox Cloud Gaming: browser URL; no local PC Game Pass installations.
- Compatibility links: ProtonDB and Are We Anti-Cheat Yet; mark unknown by default, never imply automatic compatibility.
- First test games: WoW Forever, DayZ, Arma Reforger, Project Zomboid.

## App management
Use Flatpak/Flathub for supported GUI apps, distro packages for system drivers. Explicit approval for installs, no stored game account credentials, no arbitrary privileged commands.

## Milestones
1. Cross-platform UI and simulator; test in Linux VM.
2. Steam installed-game discovery and launching, then Heroic and Lutris adapters.
3. Controller navigation, PC mode with return control, session supervision.
4. Hardware tests including thermals, idle draw, Vulkan, sleep and HDMI.
5. Read-only vehicle integration and independent camera/power safety design.
6. Only then build reproducible installer image and recovery procedure.

Gaming and desktop access are parked-only. Simulated data must never be accepted as real vehicle data in production. Window focus is not a safety interlock. No full-screen override or physical vehicle integration has been validated.
