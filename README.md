# MyTime

A small C# console project that implements a simple `MyTime` type (hours/minutes/seconds) with helpers to move the time forward/backward by one second/minute/hour.

## Requirements

- .NET SDK 9.x (this project targets `net9.0`)

## Build

From the project folder:

```bash
dotnet build
```

## Run

```bash
dotnet run
```

The entry point is `TestMyTime.Main` in [TestMyTime.cs](TestMyTime.cs).

## Notes

- `MyTime` validates values:
  - hours: 0–23
  - minutes: 0–59
  - seconds: 0–59
- If any value is out of range, `SetTime`/`SetHours`/`SetMinutes`/`SetSeconds` throws `ArgumentException`.

If you run the app as-is and it crashes immediately, it’s because the sample code currently creates an invalid time:

```csharp
new MyTime(25, 50, 28)
```

Change it to a valid hour (e.g. `23`) to proceed.

## API (quick)

The main class lives in [MyTime.cs](MyTime.cs):

- `MyTime(int hours, int minutes, int seconds)`
- `SetTime(hours, minutes, seconds)`
- `SetHours(hours)`, `SetMinutes(minutes)`, `SetSeconds(seconds)`
- `GetHours()`, `GetMinutes()`, `GetSeconds()`
- `NextSecond()`, `PreviousSecond()`
- `NextMinute()`, `PreviousMinute()`
- `NextHour()`, `PreviousHour()`
- `ToString()` → `HH:MM:SS`
