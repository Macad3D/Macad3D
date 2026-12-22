# Formatting uses a global, immutable settings snapshot in Macad.Common

The formatter and parser for lengths, angles and other quantities live in `Macad.Common`. They work on an immutable snapshot of the effective settings: model and original length units and resolutions, angle resolution, Scale and display mode. `Macad.Common` also holds a static `Current` snapshot and a `CurrentChanged` event. One class in `Macad.Core` builds a new snapshot whenever the active document, its document settings, the `Units` preferences or the workspace display mode change.

The formatter has to be in `Macad.Common` because `Macad.Presentation`, where `ValueEditBox` lives, references only `Macad.Common`, and `Macad.Core` needs formatting for drawing dimensions. A static current snapshot is deliberate global state: a displayed value depends on the active document, and passing that context through every binding and HUD would touch hundreds of call sites. Because the snapshot is immutable, a value is never formatted with half-updated settings, and the formatter can be tested without a document.

## Consequences

- Controls subscribe to `CurrentChanged` on `Loaded` and unsubscribe on `Unloaded`, so the static event does not keep closed panels alive.
- Code that formats for something other than the active document, such as a document that is not open, passes its own snapshot instead of using `Current`.
