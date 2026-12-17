# WebView2 drag test

This WPF application opens `index.html` to test native drag-and-drop events.

## Requirements

- Windows
- .NET 10 SDK and the x86 .NET 10 Windows Desktop Runtime
- Microsoft Edge WebView2 Runtime
- Access to NuGet to restore the WebView2 package

## Build and run

Open PowerShell in this folder and run:

```powershell
dotnet build -c Release -o .\bin\DragTest
.\RunDragTest.cmd
```

The application targets x86. Close it before rebuilding.

Drag the item onto the target. The target sets `dropEffect` to `none`. The page
logs drag events, including `dragend`, below the zones and in DevTools. Press F12
to open DevTools.
