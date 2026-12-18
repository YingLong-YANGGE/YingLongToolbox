using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using YingLong.Shell.Services;

namespace YingLong.Shell.Models;

public sealed class ServiceEntry : INotifyPropertyChanged
{
	private static UiLanguage? _optionLanguage;

	private static IReadOnlyList<string> _optionCache = Array.Empty<string>();

	private string _state = "stopped";

	private int _startType = 3;

	private bool _busy;

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("display")]
	public string Display { get; set; } = string.Empty;

	[JsonPropertyName("third")]
	public bool ThirdParty { get; set; }

	[JsonPropertyName("state")]
	public string State
	{
		get
		{
			return _state;
		}
		set
		{
			if (!(_state == value))
			{
				_state = value;
				Raise("State");
				Raise("StateText");
				Raise("IsRunning");
				Raise("ActionText");
			}
		}
	}

	[JsonPropertyName("start")]
	public int StartType
	{
		get
		{
			return _startType;
		}
		set
		{
			if (_startType != value)
			{
				_startType = value;
				Raise("StartType");
				Raise("StartIndex");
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
				Raise("CanAct");
			}
		}
	}

	public bool CanAct => !_busy;

	public bool IsRunning => _state == "running";

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(Display))
			{
				return Display;
			}
			return Name;
		}
	}

	public string StateText => _state switch
	{
		"running" => Localization.T("运行中"), 
		"stopped" => Localization.T("已停止"), 
		"starting" => Localization.T("正在启动"), 
		"stopping" => Localization.T("正在停止"), 
		"paused" => Localization.T("已暂停"), 
		_ => Localization.T("切换中"), 
	};

	public string ActionText
	{
		get
		{
			if (!IsRunning)
			{
				return Localization.T("启动");
			}
			return Localization.T("停止");
		}
	}

	public int StartIndex
	{
		get
		{
			return _startType switch
			{
				2 => 0, 
				3 => 1, 
				4 => 2, 
				_ => -1, 
			};
		}
		set
		{
			int num = StartTypeOf(value);
			if (num >= 0 && num != _startType)
			{
				StartTypeRequested?.Invoke(this, num);
			}
		}
	}

	public IReadOnlyList<string> StartOptions
	{
		get
		{
			if (_optionLanguage != Localization.Current)
			{
				_optionLanguage = Localization.Current;
				_optionCache = new string[3]
				{
					Localization.T("自动"),
					Localization.T("手动"),
					Localization.T("禁用")
				};
			}
			return _optionCache;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public event Func<ServiceEntry, int, Task>? StartTypeRequested;

	public void ResetStartIndex()
	{
		Raise("StartIndex");
	}

	public static int StartTypeOf(int index)
	{
		return index switch
		{
			0 => 2, 
			1 => 3, 
			2 => 4, 
			_ => -1, 
		};
	}

	private void Raise(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
