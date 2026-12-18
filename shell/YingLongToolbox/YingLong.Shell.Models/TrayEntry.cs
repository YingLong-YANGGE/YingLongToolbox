using System;
using System.ComponentModel;

namespace YingLong.Shell.Models;

public sealed class TrayEntry : INotifyPropertyChanged
{
	private bool _visible;

	private bool _reverting;

	public ToolAction Action { get; }

	public bool Visible
	{
		get
		{
			return _visible;
		}
		set
		{
			if (_visible != value)
			{
				_visible = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Visible"));
				if (!_reverting)
				{
					ToggleRequested?.Invoke(this, value);
				}
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public event Action<TrayEntry, bool>? ToggleRequested;

	public TrayEntry(ToolAction action, bool visible)
	{
		Action = action;
		_visible = visible;
	}

	public void RevertVisible(bool value)
	{
		if (_visible != value)
		{
			_reverting = true;
			_visible = value;
			_reverting = false;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Visible"));
		}
	}
}
