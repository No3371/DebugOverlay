# DebugOverlay

The package provides a easy api to setup buttons, labels, sliders, toggles, etc. to a docked panel for debug purpose.

**Example**
```csharp
DebugOverlay.Instance?.GetOrAddItem<DebugNamedLabel>("HAxis").Setup("HAxis", horizontalRotateAxis.ToString());
```

<img width="1169" height="1026" alt="image" src="https://github.com/user-attachments/assets/7d230353-5b2b-40f6-bd03-0723e89f7af4" />
