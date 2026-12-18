using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Microsoft.UI.Xaml;
using YingLong.Shell.Services;

namespace YingLong.Shell.Models;

public sealed class ScheduledTaskEntry : INotifyPropertyChanged
{
	private bool _enabled;

	private bool _persisted;

	private bool _busy;

	private bool _reverting;

	public string Path { get; }

	public string Name { get; }

	public string Folder { get; }

	public string Trigger { get; }

	public string Author { get; }

	public string LastRun { get; }

	public string NextRun { get; }

	public int LastResult { get; }

	public int State { get; }

	public string LastRunText
	{
		get
		{
			if (LastRun.Length != 0)
			{
				return Localization.Fmt("上次 {0}", LastRun);
			}
			return Localization.T("从未运行");
		}
	}

	public string NextRunText
	{
		get
		{
			if (NextRun.Length != 0)
			{
				return Localization.Fmt("下次 {0}", NextRun);
			}
			return Localization.T("无下次计划");
		}
	}

	public string ResultText => LastResult switch
	{
		0 => Localization.T("上次结果 成功"), 
		267009 => Localization.T("上次结果 正在运行"), 
		267011 => Localization.T("上次结果 尚未运行"), 
		_ => Localization.Fmt("上次结果 0x{0}", $"{LastResult:X8}"), 
	};

	public string StateText => State switch
	{
		1 => Localization.T("已禁用"), 
		2 => Localization.T("排队中"), 
		3 => Localization.T("就绪"), 
		4 => Localization.T("运行中"), 
		_ => Localization.T("未知"), 
	};

	public string TriggerText
	{
		get
		{
			if (Trigger.Length == 0)
			{
				return Localization.T("未设置触发器");
			}
			string separator = ((Localization.Current == UiLanguage.Simplified || Localization.Current == UiLanguage.Traditional) ? "、" : ", ");
			IEnumerable<string> values = from part in Trigger.Split("、", StringSplitOptions.RemoveEmptyEntries)
				select Localization.T(part.Trim());
			return string.Join(separator, values);
		}
	}

	public string AuthorText
	{
		get
		{
			if (Author.Length != 0)
			{
				return Folder + " · " + Author;
			}
			return Folder;
		}
	}

	public Visibility DisabledVisibility
	{
		get
		{
			if (!_enabled)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility RunningVisibility
	{
		get
		{
			if (State != 4)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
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
				Raise("DisabledVisibility");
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

	public bool CanToggle => !_busy;

	public event PropertyChangedEventHandler? PropertyChanged;

	public event Action<ScheduledTaskEntry, bool>? ToggleRequested;

	public ScheduledTaskEntry(string path, string name, string folder, string trigger, string author, string last, string next, int result, int state, bool enabled)
	{
		Path = path;
		Name = name;
		Folder = folder;
		Trigger = (string.IsNullOrWhiteSpace(trigger) ? Localization.T("未设置触发器") : trigger);
		Author = author;
		LastRun = last;
		NextRun = next;
		LastResult = result;
		State = state;
		_enabled = enabled;
		_persisted = enabled;
	}

	public bool Matches(string keyword)
	{
		if (!Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) && !Folder.Contains(keyword, StringComparison.OrdinalIgnoreCase) && !Trigger.Contains(keyword, StringComparison.OrdinalIgnoreCase))
		{
			return Author.Contains(keyword, StringComparison.OrdinalIgnoreCase);
		}
		return true;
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
			Raise("DisabledVisibility");
		}
	}

	private void Raise(string property)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
	}
}
