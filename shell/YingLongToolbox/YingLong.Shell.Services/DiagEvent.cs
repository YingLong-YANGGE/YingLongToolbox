using System;

namespace YingLong.Shell.Services;

public sealed record DiagEvent(DateTime Time, string Channel, string Level, string Provider, int Id, string Message)
{
	public string TimeText => Time.ToString("MM-dd HH:mm:ss");

	public string SourceText => Localization.Fmt("{0} · 事件 {1}", Provider, Id);

	public string ShortMessage
	{
		get
		{
			string text = Message.Replace("\r", " ").Replace("\n", " ").Trim();
			if (text.Length <= 260)
			{
				return text;
			}
			return text.Substring(0, 260) + "…";
		}
	}
}
