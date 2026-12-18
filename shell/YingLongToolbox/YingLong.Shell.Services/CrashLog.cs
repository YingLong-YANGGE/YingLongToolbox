using System;
using System.IO;
using System.Text;

namespace YingLong.Shell.Services;

internal static class CrashLog
{
	private static readonly object Gate = new object();

	private static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YingLongToolbox");

	public static string FilePath => Path.Combine(Folder, "crash.log");

	public static void Write(string source, Exception? exception)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("==== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "  " + source + " ====");
			stringBuilder.AppendLine(exception?.ToString() ?? "(null)");
			stringBuilder.AppendLine();
			lock (Gate)
			{
				Directory.CreateDirectory(Folder);
				File.AppendAllText(FilePath, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
		catch
		{
		}
	}
}
