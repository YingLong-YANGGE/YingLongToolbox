using System;

namespace YingLong.Shell.Services;

public sealed record HotkeyBinding(string ActionKey, int Modifiers, int VirtualKey, Action Callback);
