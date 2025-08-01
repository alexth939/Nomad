# Nomad.Collections

**Nomad.Collections** is a growing utility library that extends the capabilities of LINQ and `IEnumerable<T>`-based workflows with composable, expressive, and reusable tools.

This assembly is part of the `Nomad.*` ecosystem — modular, low-dependency utilities designed for scalable projects.

---

## ✨ Purpose

To provide general-purpose collection extensions and algorithms that:

- Fill gaps in standard LINQ behavior
- Enhance readability and intent
- Support real-world patterns in game development, UI, simulation, and data processing

---

## 📦 Included Types

### `EnumerableExtensions`

A static class containing custom extension methods for working with `IEnumerable<T>` sequences.

#### `AppendMissing<T>(...)`

Ensures a sequence contains a **fixed number of elements**, appending a specified value to reach the target count.

```csharp
var input = new[] { "A", "B" };
var padded = input.AppendMissing("-", 5);
// Result: "A", "B", "-", "-", "-"
```
