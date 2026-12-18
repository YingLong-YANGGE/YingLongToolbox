using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace YingLong.Shell.Models;

public sealed class StartupItem : INotifyPropertyChanged
{
	private bool _enabled;

	private bool _persisted;

	private bool _busy;

	private bool _reverting;

	private bool _showInitial;

	private ImageSource? _icon;

	public string Id { get; }

	public string Name { get; }

	public string Command { get; }

	public string Source { get; }

	public string Group { get; }

	public bool IsTask { get; }

	public bool IsOnce { get; }

	public bool Toggleable { get; }

	public string ResolvedPath { get; }

	public bool IsMissing { get; }

	public string IconPath { get; }

	public string Publisher { get; }

	public string Initial
	{
		get
		{
			if (Name.Length != 0)
			{
				return Name.Substring(0, 1).ToUpperInvariant();
			}
			return "?";
		}
	}

	public Visibility OnceVisibility
	{
		get
		{
			if (!IsOnce)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility InitialVisibility
	{
		get
		{
			if (!_showInitial)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility PublisherVisibility
	{
		get
		{
			if (Publisher.Length <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility IconVisibility
	{
		get
		{
			if (!IsMissing)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public bool CanOpenLocation
	{
		get
		{
			if (!IsMissing && ResolvedPath.Length > 0)
			{
				return File.Exists(ResolvedPath);
			}
			return false;
		}
	}

	public bool CanCopy => Command.Length > 0;

	public ImageSource? Icon
	{
		get
		{
			return _icon;
		}
		set
		{
			_icon = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Icon"));
		}
	}

	public bool Enabled
	{
		get
		{
			return _enabled;
		}
		set
		{
			if (_enabled != value)
			{
				_enabled = value;
				Raise("Enabled");
				if (!_reverting)
				{
					ToggleRequested?.Invoke(this, value);
				}
			}
		}
	}

	public bool Busy
	{
		get
		{
			return _busy;
		}
		set
		{
			if (_busy != value)
			{
				_busy = value;
				Raise("Busy");
				Raise("CanToggle");
			}
		}
	}

	public bool CanToggle
	{
		get
		{
			if (Toggleable)
			{
				return !_busy;
			}
			return false;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public event Action<StartupItem, bool>? ToggleRequested;

	public StartupItem(string id, string name, string command, string path, string file, string source, string group, bool enabled, bool toggleable, bool task, bool once)
	{
		Id = id;
		Name = StripExtension(name, path, task);
		Command = command;
		Source = source;
		Group = group;
		IsTask = task;
		IsOnce = once;
		Toggleable = toggleable;
		ResolvedPath = ResolvePath(path, file, command);
		IsMissing = ResolvedPath.Length > 0 && !File.Exists(ResolvedPath);
		IconPath = (IsMissing ? string.Empty : ResolvedPath);
		Publisher = TryReadPublisher(IconPath);
		_enabled = enabled;
		_persisted = enabled;
	}

	public bool Matches(string keyword)
	{
		if (!Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) && !Command.Contains(keyword, StringComparison.OrdinalIgnoreCase) && !Publisher.Contains(keyword, StringComparison.OrdinalIgnoreCase))
		{
			return Source.Contains(keyword, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public void MarkInitialOnly()
	{
		if (!_showInitial)
		{
			_showInitial = true;
			Raise("InitialVisibility");
		}
	}

	public void AcceptEnabled()
	{
		_persisted = _enabled;
	}

	public void RevertEnabled()
	{
		if (_enabled != _persisted)
		{
			_reverting = true;
			_enabled = _persisted;
			_reverting = false;
			Raise("Enabled");
		}
	}

	private void Raise(string property)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
	}

	private static string StripExtension(string name, string path, bool task)
	{
		if (task || path.Length == 0)
		{
			return name;
		}
		int num = name.LastIndexOf('.');
		if (num <= 0)
		{
			return name;
		}
		return name.Substring(0, num);
	}

	private static string ResolvePath(string path, string file, string command)
	{
		if (path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
		{
			string text = ResolveShortcutTarget(path);
			if (text.Length <= 0)
			{
				return path;
			}
			return text;
		}
		if (file.Length > 0)
		{
			return file;
		}
		if (path.Length > 0)
		{
			return path;
		}
		return ExtractExecutable(command);
	}

	private static string ExtractExecutable(string command)
	{
		string text = command.Trim();
		if (text.Length == 0)
		{
			return string.Empty;
		}
		string text2;
		if (text.StartsWith('"'))
		{
			int num = text.IndexOf('"', 1);
			text2 = ((num > 1) ? text.Substring(1, num - 1) : text.Trim('"'));
		}
		else
		{
			text2 = text.Split(' ')[0];
		}
		return Environment.ExpandEnvironmentVariables(text2.Trim().Trim('"'));
	}

	private static string TryReadPublisher(string path)
	{
		if (path.Length == 0)
		{
			return string.Empty;
		}
		try
		{
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(path);
			string text = versionInfo.CompanyName?.Trim() ?? string.Empty;
			if (text.Length == 0)
			{
				text = versionInfo.FileDescription?.Trim() ?? string.Empty;
			}
			return (text.Length > 40) ? text.Substring(0, 40) : text;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static string ResolveShortcutTarget(string linkPath)
	{
		object obj = null;
		try
		{
			Type typeFromProgID = Type.GetTypeFromProgID("WScript.Shell");
			if ((object)typeFromProgID == null)
			{
				return string.Empty;
			}
			obj = Activator.CreateInstance(typeFromProgID);
			object obj2 = typeFromProgID.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, obj, new object[1] { linkPath });
			if (obj2 == null)
			{
				return string.Empty;
			}
			return ((obj2.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, obj2, null) as string) ?? string.Empty).Trim();
		}
		catch
		{
			return string.Empty;
		}
		finally
		{
			if (obj != null && Marshal.IsComObject(obj))
			{
				Marshal.ReleaseComObject(obj);
			}
		}
	}
}
