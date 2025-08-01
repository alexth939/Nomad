# Nomad Framework

Nomad is a modular, lightweight utility framework designed for Unity developers who want to streamline common tasks across collections, math, reflection, GUI, resolution, and infrastructure patterns.

The philosophy behind Nomad is **practical minimalism**: no bloated code, no unnecessary abstractions — just simple, reusable utilities that solve real problems across projects.

---

## 📦 Package Structure

Nomad is split into several isolated, purpose-driven packages. You can import only what you need.

### `Collections/`

Extensions and helpers for enumerable types and general-purpose collection manipulation.

- `EnumerableExtensions.cs` – Additional LINQ-style utilities.
- `EnumeratingOrder.cs` – Enumeration helpers.

### `Functional/`

Functional-style helpers to enhance readability and reduce boilerplate.

- Lazy evaluation utilities
- Generic extensions

### `IMGUI/`

Convenience wrappers around Unity's Immediate Mode GUI system.

- `MoreGUI.cs` / `MoreGUILayout.cs` – Concise and readable IMGUI helpers.
- `SliderArguments.cs` – Typed arguments for GUI elements.

### `Infrastructure/`

Core runtime and editor-side utilities for dependency injection and service location.

- `ServiceLocator.cs` – Runtime locator pattern
- `GameServicesManipulator.cs` – Setup and example flow
- `ServiceInstallerBehaviour.cs` – MonoBehaviour-based registration

### `Math/`

Numerical and vector extensions.

- `Vector3Extensions.cs` – Common vector operations

### `Reflection/`

Access and manipulate types and members via reflection.

- `FriendlyTypeNameAttribute.cs` – For displaying human-readable names in the editor

### `Resolution/`

Generic fallback/value resolution mechanisms.

- `FallbackValue.cs` – Pattern for providing layered value resolution

---

## 🔧 Usage

Each module has its own `.asmdef`, so you can enable or disable parts of the framework per assembly. Simply reference the `Nomad.X` assembly you need.

---

## 🚀 Getting Started

1. Drop the `Nomad` folder into your `Assets/Plugins/` directory.

2. Use only the parts you need – everything is modular.

3. Read the `Readme.md` files inside each module for further details.

---

## 🛠️ Contributing

If you're extending the core modules or writing new ones, follow these principles:

- Keep it **clean and focused**.

- Avoid dependencies between modules unless absolutely necessary.

- Prefer **expressiveness over cleverness**.

---

## 📁 Naming Convention

All modules are prefixed with `Nomad.` to make cross-project references clean and predictable. Example:

```
Nomad.Collections
Nomad.Math
Nomad.Infrastructure.Runtime
```

---

## 📝 License

MIT License (or insert your own licensing terms here).
