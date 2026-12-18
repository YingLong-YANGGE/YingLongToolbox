using System;
using System.Threading;
using System.Threading.Tasks;

namespace YingLong.Service;

internal static class Countdown
{
	private static readonly object Gate = new object();

	private static Timer? _timer;

	private static string _state = "idle";

	private static string _key = string.Empty;

	private static string _message = string.Empty;

	private static int _total;

	private static DateTime _deadline;

	private static DateTime _startedAt;

	public static string State
	{
		get
		{
			lock (Gate)
			{
				return _state;
			}
		}
	}

	public static TimeSpan Age
	{
		get
		{
			lock (Gate)
			{
				return (_startedAt == default(DateTime)) ? TimeSpan.Zero : (DateTime.UtcNow - _startedAt);
			}
		}
	}

	public static void Start(string key, int seconds)
	{
		lock (Gate)
		{
			_key = key;
			_total = Math.Max(1, seconds);
			_deadline = DateTime.UtcNow.AddSeconds(_total);
			_startedAt = DateTime.UtcNow;
			_state = "running";
			_message = string.Empty;
		}
		EnsureTimer();
		Log.Write($"倒计时开始：{key} · {seconds} 秒");
	}

	public static void Cancel(string reason, bool notifyUi = true)
	{
		lock (Gate)
		{
			string state = _state;
			if (!(state == "running") && !(state == "executing"))
			{
				return;
			}
			_state = "cancelled";
			_message = reason;
		}
		if (notifyUi)
		{
			Log.Write("倒计时已取消：" + reason);
		}
	}

	public static void ExecuteNow()
	{
		string key;
		lock (Gate)
		{
			if (!(_state == "running"))
			{
				return;
			}
			_state = "executing";
			key = _key;
		}
		Fire(key, "手动立即执行");
	}

	private static void EnsureTimer()
	{
		if (_timer == null)
		{
			_timer = new Timer((object? _) =>
			{
				Tick();
			}, null, 250, 250);
		}
	}

	private static void Tick()
	{
		string text = null;
		lock (Gate)
		{
			if (_state != "running")
			{
				return;
			}
			if (DateTime.UtcNow >= _deadline)
			{
				_state = "executing";
				text = _key;
			}
		}
		if (text != null)
		{
			Fire(text, "倒计时到点");
		}
	}

	private static void Fire(string key, string reason)
	{
		Log.Write(reason + "，执行 " + key);
		Task.Run(() =>
		{
			var (flag, text) = ActionRunner.Run(key);
			lock (Gate)
			{
				_state = (flag ? "done" : "failed");
				_message = text;
			}
			Log.Write("执行结果：" + (flag ? "成功" : "失败") + " · " + text);
		});
	}

	public static (bool Active, string Key, int Remaining, int Total, string State, string Message) Snapshot()
	{
		lock (Gate)
		{
			int num = 0;
			if (_state == "running")
			{
				num = (int)Math.Ceiling((_deadline - DateTime.UtcNow).TotalSeconds);
				if (num < 0)
				{
					num = 0;
				}
			}
			else if (_state == "executing")
			{
				num = 0;
			}
			string state = _state;
			return (Active: state == "running" || state == "executing", Key: _key, Remaining: num, Total: _total, State: _state, Message: _message);
		}
	}
}
