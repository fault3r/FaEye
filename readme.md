# FaEye
...

## Responsibilities
Project              What belongs here
Core              	Pure C# models, settings, states and rules
Application	         Controllers, use cases and interfaces
Infrastructure	      JSON storage, OS integration, Wayland
App	               Avalonia UI, controls, ViewModels and executable

Core
No Avalonia, no Linux APIs, no external dependencies.

Application
Controls application behavior, such as:
- When the circle becomes dimmed.
- When it becomes visible.
- When settings are loaded.
- When a window movement is requested.
It defines interfaces for external operations

Infrastructure
Implements those interfaces:
- JSON settings.
- Linux/Wayland-specific window operations.
- Later, Windows-specific integrations.
Keep platform-specific code in separate folders initially. If it grows, extract it into separate projects.

App
Contains all Avalonia-specific code:
- FloatingCircle control.
- XAML.
- Animations.
- Pointer events.
- ViewModels.
- MainWindow.

FaEye/
│
├── FaEye.sln
│
├── src/
│   │
│   ├── FaEye.Core/
│   │   ├── Eye/
│   │   │   ├── EyeSettings.cs
│   │   │   └── EyeState.cs
│   │   │
│   │   └── Common/
│   │
│   ├── FaEye.Application/
│   │   ├── Abstractions/
│   │   │   ├── ISettingsStore.cs
│   │   │   └── IWindowService.cs
│   │   │
│   │   └── Eye/
│   │       └── EyeApplication.cs  // instead EyeController with same code
│   │
│   ├── FaEye.Infrastructure/
│   │   ├── Settings/
│   │   │   └── JsonSettingsStore.cs
│   │   │
│   │   └── Platform/
│   │       └── Linux/
│   │           └── WaylandWindowService.cs
│   │
│   └── FaEye.App/
│       ├── Controls/
│       │   └── Eye/
│       │       ├── EyeControl.axaml
│       │       ├── EyeControl.axaml.cs
│       │       └── FEyeViewModel.cs
│       │
│       ├── Views/
│       │   └── MainWindow.axaml
│       │   └── MainWindow.axaml.cs
│       │
│       ├── ViewModels/
│       │   └── ViewModelBase.cs
│       │
│       ├── Assets/
│       ├── App.axaml
│       ├── App.axaml.cs
│       └── Program.cs
│
└── tests/
    ├── FaEye.Core.Tests/
    └── FaEye.Application.Tests/