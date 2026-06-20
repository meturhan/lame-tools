# LameTools — Multi-Tab System Utility with Custom UI

**A C# WinForms multi-tab system utility featuring a skinnable custom title bar, drag-to-move support, and built-in process monitoring tools.**

![Language](https://img.shields.io/badge/language-C%23-blue)
![Platform](https://img.shields.io/badge/platform-.NET%20WinForms-green)
![IDE](https://img.shields.io/badge/IDE-Visual%20Studio%202008-9cf)

---

## Overview

LameTools is a university project from **February 2009** (Sakarya University, Computer Science) that combines multiple system utility tools into a single tabbed interface. It showcases **custom form styling** (non-rectangular window, skinnable title bar), **mouse-driven window dragging**, and a **built-in process monitor** similar to Procont.

The application demonstrates:
- Custom `Form` border removal and replacement with own UI
- `MouseDown`/`MouseMove`/`MouseUp` event handling for window dragging
- `TabControl` for organizing multiple tool panels
- Process management via `System.Diagnostics.Process`

---

## Features

### 🎨 Custom UI
- **Skinless form** — standard title bar removed, replaced with custom close/minimize buttons
- **Drag-to-move** — click and drag anywhere on the custom title area to reposition the window
- **Custom close button** (`Cikis`) — terminates the application
- **Custom minimize button** (`Simge`) — minimizes to taskbar
- **Hover effects** — buttons change appearance on mouse enter/leave

### 🖥️ Process Monitor (Procont Tab)
- Lists all running processes in a `CheckedListBox`
- Displays process name, main window title, and executable filename
- **Kill selected processes** — terminates checked processes via `Process.Kill()`
- **Run a program** — launch any executable by typing its path/name
- **Refresh button** — re-enumerate the process list

### 🔧 Additional Tabs
- Tabbed interface with multiple panels for extensibility (framework for adding more tools)

---

## How It Works

### Custom Window Dragging

```csharp
private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
{
    isMouseDown = true;
    Mx = e.Location.X;
    My = e.Location.Y;
}

private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
{
    if (isMouseDown == true)
    {
        LameTools.ActiveForm.Location = new Point(
            MousePosition.X - Mx, MousePosition.Y - My
        );
    }
}
```

The form's `FormBorderStyle` is set to `None`, removing the OS title bar. A PictureBox on the form acts as the drag handle.

### Process Management

- `Process.GetProcesses()` — retrieves all running processes
- Each process shown with its name, main window title, and executable filename
- Checked processes can be killed in bulk using `Process.Kill()`
- A "Run" text box allows starting new processes via `Process.Start()`

---

## Project Structure

```
LameTools/
├── LameTools/
│   ├── Form1.cs              # Main form (161 lines, all tool logic)
│   ├── Form1.Designer.cs     # WinForms designer code
│   ├── Form1.resx            # Form resources
│   ├── LameTools.csproj      # Project file
│   ├── Program.cs            # Application entry point
│   ├── Properties/           # Assembly info
│   └── Resources/            # Application resources (icons, images)
└── LameTools.sln             # Visual Studio solution file
```

---

## Building & Running

1. **Prerequisites**: .NET Framework 2.0+, Visual Studio 2008+
2. Open `LameTools.sln` in Visual Studio
3. Build and run (F5)

---

## Concepts Demonstrated

| Concept | Implementation |
|---------|---------------|
| **Custom Form UI** | `FormBorderStyle = None`, custom title bar with own buttons |
| **Window Dragging** | Mouse event handling to reposition form programmatically |
| **Skinnable Interface** | Non-rectangular, custom-drawn window chrome |
| **TabControl** | Multi-tab panel organization |
| **Process Management** | `Process.GetProcesses()`, `Process.Kill()`, `Process.Start()` |
| **Event-Driven UI** | Mouse enter/leave hover effects, click handlers |
| **CheckedListBox** | Multi-select process list with checkboxes |

---

## License

Academic project — provided as-is for educational purposes.
