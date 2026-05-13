# Motion AI Installer

This folder contains a ready-to-run Inno Setup script to build a Windows installer for the Motion AI WinForms app.

## Prerequisites
- .NET 8 SDK (already used for the app)
- Inno Setup 6 (add `iscc.exe` to PATH)

## Build steps
1) Publish the app (self-contained, single file) to a staging folder:
   ```powershell
   cd ..
   dotnet publish GestureControlUI.csproj -c Release -r win-x64 -p:PublishSingleFile=true -p:SelfContained=true -p:IncludeAllContentForSelfExtract=true -o bin\Release\publish\win-x64
   ```
2) Build the installer (from this `installer` folder):
   ```powershell
   cd installer
   .\build_installer.ps1
   ```

## Outputs
- Published binaries: `../bin/Release/publish/win-x64`
- Installer: `../dist/GestureControlUI-Setup.exe`

## Notes
- Default install path: `C:\Program Files\Motion AI`
- A Start Menu shortcut is created under `Motion AI`.
- Uninstall entry is added to Programs and Features.
