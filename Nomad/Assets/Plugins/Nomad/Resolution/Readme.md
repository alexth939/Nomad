# Nomad.Resolution

**Nomad.Resolution** is a small, focused library providing types that help with conditional value resolution and fallback behavior.

This assembly is part of the `Nomad.*` ecosystem — modular, low-dependency utilities designed to be reusable across projects.

---

## ✨ Purpose

To provide general-purpose types that support **dynamic value resolution**, such as values that:

- Can be temporarily overridden
- Fallback to persistent defaults
- Expose their current resolved state in a simple, consistent way

---

## 📦 Included Types

### `FallbackValue<T>`

A generic value holder that tracks a main value with a persistent fallback.

```csharp
var text = new FallbackValue<string>("Loading...");
text.Value = "Ready!";
text.Clear(); // back to fallback
```
