---
paths:
  - "**/*.cs"
---
- Target Godot 4 APIs. If unsure an API exists in this version, check the docs; don't guess.
- Node classes are `partial`, and the file name matches the class name.
- Signals: `[Signal] public delegate void XxxEventHandler();`. Prefer signals up, method calls down.
- Cache node references in _Ready. Prefer [Export] references over long GetNode paths.
- Unsubscribe from C# events on longer-lived objects in _ExitTree.
- Movement and physics in _PhysicsProcess; visuals in _Process.
