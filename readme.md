FaEye.App/
├── SDL/
│   ├── SdlWindow.cs
│   ├── SdlRenderer.cs
│   └── SdlEventLoop.cs
│
├── Eye/
│   ├── EyeRenderer.cs
│   ├── EyeInput.cs
│   └── EyeAnimation.cs
│
├── Assets/
│   └── fa-eye.png
│
├── Program.cs
└── FaEye.App.csproj


Why separate these classes?
Class	Responsibility
SdlWindow	Create, configure and destroy the SDL window
SdlRenderer	Manage the SDL rendering context
SdlEventLoop	Process SDL events and control the application loop
EyeRenderer	Draw the eye
EyeInput	Handle mouse interaction
EyeAnimation	Handle rotation, scaling and opacity