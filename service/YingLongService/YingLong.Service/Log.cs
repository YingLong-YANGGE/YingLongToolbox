using System;
using System.IO;
using System.Text;

namespace YingLong.Service;

internal static class Log
{
	private static readonly object Gate = new object();

	private static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YingLongToolbox");

	public static string FilePath => Path.Combine(Folder, "service.log");

	public static void Write(string text)
	{
		try
		{
			lock (Gate)
			{
				Directory.CreateDirectory(Folder);
				FileInfo fileInfo = new FileInfo(FilePath);
				if (fileInfo.Exists && fileInfo.Length > 524288)
				{
					File.Copy(FilePath, FilePath + ".old", overwrite: true);
					File.Delete(FilePath);
				}
				File.AppendAllText(FilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}  {text}{Environment.NewLine}", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
		catch
		{
		}
	}
}
