# Ayar / GestureControlUI

GestureControlUI is the WinForms frontend for the Python gesture engine in this repository.

## Run locally

1. Install the .NET 8 SDK.
2. Make sure a Python 3.11+ interpreter is available, or update `GestureControlUI/appsettings.json` from the UI.
3. Start the frontend from the repository root:

```bash
dotnet run --project GestureControlUI/GestureControlUI.csproj
```

## Project layout

- `GestureControlUI/` - WinForms frontend, API client, and UI models.
- `main.py` - Python engine launched by the frontend.
- `assets/` - Shared icons and images.
- `screenshots/` - Example captures.

## Notes

- Build outputs, virtual environments, generated history files, and local logs are ignored through `.gitignore`.
- The frontend now loads assets from the application base directory, so it works both with `dotnet run` and with published output.
