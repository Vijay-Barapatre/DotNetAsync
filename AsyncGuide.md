# .NET Core Async/Await Complete Guide

A comprehensive guide to async programming in .NET Core with visual diagrams and best practices.

## Table of Contents
- [How Async/Await Works](#how-asyncawait-works)
- [The State Machine](#the-state-machine)
- [Use Case Overview](#use-case-overview)
- [Best Practices](#best-practices)
- [Common Pitfalls](#common-pitfalls)
- [Performance Guidelines](#performance-guidelines)

---

## How Async/Await Works

```mermaid
sequenceDiagram
    participant Caller
    participant AsyncMethod
    participant ThreadPool
    participant IO as I/O Operation
    
    Caller->>AsyncMethod: Call async method
    AsyncMethod->>IO: Start I/O operation
    AsyncMethod-->>Caller: Return Task (immediately)
    Note over ThreadPool: Thread released!
    IO-->>ThreadPool: I/O completes
    ThreadPool->>AsyncMethod: Resume execution
    AsyncMethod->>Caller: Task completes
```

### Key Points
- **Thread is NOT blocked** during `await`
- The method **returns a Task immediately**
- When I/O completes, execution **resumes** (possibly on different thread)
- Compiler generates a **state machine** to manage continuation

---

## The State Machine

When you write `async/await`, the compiler transforms your code:

```mermaid
stateDiagram-v2
    [*] --> State0: Method called
    State0 --> State1: First await
    State1 --> State2: Second await
    State2 --> [*]: Method completes
    
    note right of State0: Execute until first await
    note right of State1: Resume after first I/O
    note right of State2: Resume after second I/O
```

---

## Use Case Overview

| # | Pattern | Purpose | Key API |
|---|---------|---------|---------|
| 1 | Basic Async | Fundamental pattern | `async Task` |
| 2 | Return Values | Get result from async | `Task<T>` |
| 3 | Parallel | Run tasks simultaneously | `Task.WhenAll` |
| 4 | Racing | First wins | `Task.WhenAny` |
| 5 | Sequential | Ordered execution | `await` in sequence |
| 6 | Cancellation | Graceful termination | `CancellationToken` |
| 7 | Exceptions | Error handling | `try-catch` |
| 8 | Timeout | Time limits | `CancelAfter` |
| 9 | Streams | Async iteration | `IAsyncEnumerable` |
| 10 | Context | Thread control | `ConfigureAwait` |
| 11 | Progress | Status updates | `IProgress<T>` |
| 12 | Locking | Thread safety | `SemaphoreSlim` |
| 13 | ValueTask | Performance | `ValueTask<T>` |
| 14 | Init | Async construction | Factory pattern |

---

## Parallel vs Sequential

```mermaid
gantt
    title Execution Timeline Comparison
    dateFormat X
    axisFormat %s

    section Sequential
    Task A     :0, 1
    Task B     :1, 2
    Task C     :2, 3

    section Parallel
    Task A     :0, 1
    Task B     :0, 1
    Task C     :0, 1
```

**Sequential**: 3 seconds total  
**Parallel**: 1 second total (3x faster!)

---

## Best Practices

### ✅ DO
```csharp
// Return Task, not void
public async Task DoWorkAsync() { }

// Accept cancellation tokens
public async Task WorkAsync(CancellationToken ct) { }

// Use ConfigureAwait(false) in libraries
await Task.Delay(100).ConfigureAwait(false);

// Await all the way up
var result = await GetDataAsync();
```

### ❌ DON'T
```csharp
// Avoid async void (except event handlers)
public async void BadMethod() { }

// Don't block with .Result or .Wait()
var result = GetDataAsync().Result; // Deadlock risk!

// Don't ignore tasks
_ = SomeAsyncMethod(); // Fire and forget = lost exceptions
```

---

## Common Pitfalls

```mermaid
flowchart TB
    subgraph Pitfalls["🚫 Common Mistakes"]
        A["async void"] --> A1["Exceptions crash app"]
        B[".Result/.Wait()"] --> B1["Deadlocks"]
        C["Not awaiting"] --> C1["Lost exceptions"]
        D["lock + await"] --> D1["Compiler error"]
    end
    
    subgraph Solutions["✅ Solutions"]
        A2["Use async Task"]
        B2["Await properly"]
        C2["Always await or handle"]
        D2["Use SemaphoreSlim"]
    end
    
    A1 --> A2
    B1 --> B2
    C1 --> C2
    D1 --> D2
```

---

## Performance Guidelines

| Scenario | Recommendation |
|----------|---------------|
| I/O-bound work | Use async/await ✓ |
| CPU-bound work | Use `Task.Run` |
| Hot path, often sync | Use `ValueTask<T>` |
| Library code | Use `ConfigureAwait(false)` |
| Need progress | Use `IProgress<T>` |
| Large data sets | Use `IAsyncEnumerable<T>` |

---

## Quick Reference Card

```
┌─────────────────────────────────────────────────────────────────┐
│                    ASYNC/AWAIT CHEAT SHEET                      │
├─────────────────────────────────────────────────────────────────┤
│ Task           → No return value                                │
│ Task<T>        → Returns value of type T                        │
│ ValueTask<T>   → Optimization for often-sync methods            │
│ WhenAll        → Wait for ALL tasks (parallel)                  │
│ WhenAny        → Wait for FIRST task (racing)                   │
│ CancellationToken → Graceful cancellation                       │
│ IAsyncEnumerable → Stream items one by one                      │
│ ConfigureAwait(false) → Don't capture context (for libs)        │
│ SemaphoreSlim  → Async-compatible lock                          │
├─────────────────────────────────────────────────────────────────┤
│ GOLDEN RULES:                                                   │
│ 1. async all the way up                                         │
│ 2. Never use async void (except event handlers)                 │
│ 3. Never block with .Result or .Wait()                          │
│ 4. Always pass CancellationToken                                │
│ 5. Use ConfigureAwait(false) in libraries                       │
└─────────────────────────────────────────────────────────────────┘
```

---

## Running the Examples

```bash
cd d:\MyPOC\dotNet\AsyncPatterns
dotnet build
dotnet run
```

The interactive menu lets you explore each pattern individually!
