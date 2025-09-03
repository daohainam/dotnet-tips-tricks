# .NET Performance Tips & Tricks

A comprehensive collection of C# performance optimization techniques and best practices for modern .NET development.

## 🚀 Overview

This repository demonstrates various performance optimization patterns, memory management techniques, and advanced C# features that can significantly improve application performance. Each example includes practical implementations with explanations of when and how to use these techniques effectively.

## 📋 Table of Contents

-   [Performance Techniques](#-performance-techniques)
-   [Memory Management](#-memory-management)
-   [Language Features](#-language-features)
-   [Async Programming](#-async-programming)
-   [Getting Started](#-getting-started)
-   [Requirements](#-requirements)
-   [Usage](#-usage)

## ⚡ Performance Techniques

### Boxing and Unboxing (`Boxing.cs`)

Demonstrates the performance implications of boxing value types and techniques to avoid unnecessary allocations.

```csharp
int number = 42;
object boxedNumber = number; // Boxing - allocates on heap
int unboxedNumber = (int)boxedNumber; // Unboxing
```

### String Interning (`StringIntern.cs`)

Shows how .NET's string intern pool works and when to use `string.Intern()` for memory optimization.

```csharp
string.Intern(dynamicString); // Manually intern strings
bool isInterned = string.IsInterned(value) != null;
```

## 🧠 Memory Management

### Span<T> Usage (`UsingSpan.cs`)

High-performance, stack-allocated memory views that eliminate heap allocations for temporary data processing.

```csharp
Span<int> numberSpan = numbers.AsSpan(1, 3); // Zero-copy slice
numberSpan.Reverse(); // In-place operations
```

### Memory<T> Operations (`UsingMemory.cs`)

Managed memory segments that work with both synchronous and asynchronous operations.

```csharp
Memory<int> numberMemory = numbers.AsMemory(1, 3);
ReadOnlyMemory<char> headerValue = await GetHeaderValueAsync(header);
```

### Stack Allocation (`UsingStackAlloc.cs`)

Demonstrates `stackalloc` for high-performance, stack-based memory allocation.

```csharp
Span<int> numbers = stackalloc int[1000]; // Allocated on stack
Span<byte> buffer = stackalloc byte[100];
```

### ReadOnlySequence<T> (`UsingReadOnlySequence.cs`)

Efficient handling of segmented data without copying, ideal for parsing scenarios.

```csharp
var sequence = new ReadOnlySequence<byte>(segment1, 0, segment3, length);
foreach (var segment in sequence) { /* process */ }
```

## 🔧 Language Features

### Pattern Matching (`PatternMatching.cs`)

Modern C# pattern matching techniques for cleaner, more performant code.

```csharp
return person switch
{
    null => null,
    _ => person.Name,
};
```

### Null-Safe Operations (`MyClass.cs`)

Demonstrates null-conditional operators and safe navigation patterns.

```csharp
return people?[index]?.Name; // Null-conditional chaining
```

### nameof Operator (`UsingNameOf.cs`)

Compile-time safe parameter names for exceptions and validation.

```csharp
throw new ArgumentNullException(nameof(str), "String cannot be null");
```

## ⚙️ Async Programming

### CancellationToken Best Practices (`CancellationTokenDemo.cs`)

Advanced cancellation patterns with linked tokens and timeout handling.

```csharp
CancellationTokenSource combined = CancellationTokenSource.CreateLinkedTokenSource(
    timeoutToken, keyPressToken);
```

## 🏁 Getting Started

### Requirements

-   .NET 9.0 or later
-   Visual Studio 2022 or compatible IDE

### Usage

1. Clone the repository:

```bash
git clone https://github.com/yourusername/dotnet-tips-tricks.git
cd dotnet-tips-tricks
```

2. Build and run:

```bash
dotnet build
dotnet run
```

3. Explore individual examples by examining the source files in the project directory.

## 🎯 When to Use These Techniques

| Technique        | Best For                           | Avoid When                         |
| ---------------- | ---------------------------------- | ---------------------------------- |
| `Span<T>`        | Hot paths, parsing, temporary data | Long-lived data, async methods     |
| `Memory<T>`      | Async operations, shared buffers   | Simple synchronous operations      |
| `stackalloc`     | Small, short-lived arrays          | Large allocations, recursive calls |
| String Interning | Repeated string comparisons        | Dynamic, short-lived strings       |
| Pattern Matching | Complex conditional logic          | Simple null checks                 |

## 🔍 Performance Impact

These techniques can provide significant performance improvements:

-   **Span<T>**: Up to 10x faster than substring operations
-   **stackalloc**: Eliminates GC pressure for small arrays
-   **String interning**: Reduces memory usage for repeated strings
-   **Pattern matching**: Cleaner code with comparable performance

## 📚 Additional Resources

-   [Microsoft .NET Performance Documentation](https://docs.microsoft.com/en-us/dotnet/standard/performance/)
-   [High-Performance .NET Guidelines](https://docs.microsoft.com/en-us/dotnet/standard/performance/performance-tips)
-   [Memory Management in .NET](https://docs.microsoft.com/en-us/dotnet/standard/garbage-collection/)
