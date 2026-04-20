# MediaAwareSleepBlocker

Prevents Windows from sleeping or dimming the screen while 
Spotify or Windows Media Player (Movies & TV) is actively playing. 
Reverts to normal power behavior the moment playback stops or pauses.

## How it works
Polls every 5 seconds. If playback is detected, asserts `ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED` 
via `SetThreadExecutionState`. Releases immediately on pause or stop.

## Requirements
- Windows 10 build 19041 or later
- .NET 8.0 runtime

## Setup
1. Download and run `MediaAwareSleepBlocker.exe`
2. The app appears in your system tray
3. To auto-start with Windows: `Win+R` → `shell:startup` → drop a shortcut there

## Tray menu
- Status line — shows current playback state
- Enable / Disable — toggle without exiting
- Exit — clean shutdown, wake lock released

## Supported sources
- Spotify (process title detection)
- Windows Media Player
- Movies & TV

## Safety
Uses only `SetThreadExecutionState` — a standard Win32 API. All state is process-scoped and 
automatically released by Windows if the app exits for any reason. No registry changes, no drivers, no persistence.