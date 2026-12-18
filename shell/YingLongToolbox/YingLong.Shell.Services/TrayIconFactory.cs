using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace YingLong.Shell.Services;

internal static class TrayIconFactory
{
	private static readonly int[] Sizes = new int[5] { 16, 20, 24, 32, 48 };

	private static readonly string MaskRoot = Path.Combine(AppContext.BaseDirectory, "Assets", "tray", "masks");

	private static readonly string CacheRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YingLongToolbox", "icons", "v1");

	private static DateTime _masksStamp = DateTime.MinValue;

	private static bool _stampRead;

	private static DateTime MasksStamp()
	{
		if (_stampRead)
		{
			return _masksStamp;
		}
		_stampRead = true;
		try
		{
			if (Directory.Exists(MaskRoot))
			{
				foreach (string item in Directory.EnumerateFiles(MaskRoot, "*.png"))
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(item);
					if (lastWriteTimeUtc > _masksStamp)
					{
						_masksStamp = lastWriteTimeUtc;
					}
				}
			}
		}
		catch
		{
		}
		return _masksStamp;
	}

	public static string? Ensure(string key, Color color)
	{
		try
		{
			DateTime dateTime = MasksStamp();
			if (dateTime == DateTime.MinValue)
			{
				return null;
			}
			string text = $"c{color.R:X2}{color.G:X2}{color.B:X2}";
			string text2 = Path.Combine(CacheRoot, text);
			string text3 = Path.Combine(text2, key + ".ico");
			CleanupOtherPalettes(text);
			if (File.Exists(text3) && File.GetLastWriteTimeUtc(text3) >= dateTime)
			{
				return text3;
			}
			List<(int, byte[])> list = new List<(int, byte[])>(Sizes.Length);
			int[] sizes = Sizes;
			foreach (int num in sizes)
			{
				string text4 = Path.Combine(MaskRoot, $"{key}@{num}.png");
				if (!File.Exists(text4))
				{
					return null;
				}
				list.Add((num, BuildFrame(text4, color)));
			}
			Directory.CreateDirectory(text2);
			WriteIco(text3, list);
			return text3;
		}
		catch
		{
			return null;
		}
	}

	private static void CleanupOtherPalettes(string keep)
	{
		try
		{
			if (!Directory.Exists(CacheRoot))
			{
				return;
			}
			foreach (string item in Directory.EnumerateDirectories(CacheRoot))
			{
				if (!string.Equals(Path.GetFileName(item), keep, StringComparison.OrdinalIgnoreCase))
				{
					try
					{
						Directory.Delete(item, recursive: true);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}

	private static byte[] BuildFrame(string maskPath, Color color)
	{
		using Bitmap bitmap = new Bitmap(maskPath);
		int width = bitmap.Width;
		int height = bitmap.Height;
		Rectangle rect = new Rectangle(0, 0, width, height);
		BitmapData bitmapData = bitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
		int stride = bitmapData.Stride;
		byte[] array = new byte[stride * height];
		Marshal.Copy(bitmapData.Scan0, array, 0, array.Length);
		bitmap.UnlockBits(bitmapData);
		int num = (width + 31) / 32 * 4;
		int num2 = width * height * 4;
		byte[] array2 = new byte[40 + num2 + num * height];
		array2[0] = 40;
		BitConverter.GetBytes(width).CopyTo(array2, 4);
		BitConverter.GetBytes(height * 2).CopyTo(array2, 8);
		BitConverter.GetBytes((short)1).CopyTo(array2, 12);
		BitConverter.GetBytes((short)32).CopyTo(array2, 14);
		BitConverter.GetBytes(num2 + num * height).CopyTo(array2, 20);
		int num3 = 40;
		for (int num4 = height - 1; num4 >= 0; num4--)
		{
			int num5 = num4 * stride;
			for (int i = 0; i < width; i++)
			{
				int num6 = num5 + i * 4;
				byte b = array[num6 + 3];
				array2[num3++] = color.B;
				array2[num3++] = color.G;
				array2[num3++] = color.R;
				array2[num3++] = b;
			}
		}
		return array2;
	}

	private static void WriteIco(string path, List<(int Size, byte[] Data)> frames)
	{
		using FileStream output = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
		using BinaryWriter binaryWriter = new BinaryWriter(output);
		binaryWriter.Write((ushort)0);
		binaryWriter.Write((ushort)1);
		binaryWriter.Write((ushort)frames.Count);
		int num = 6 + 16 * frames.Count;
		foreach (var (num2, array) in frames)
		{
			binaryWriter.Write((byte)((num2 < 256) ? ((uint)num2) : 0u));
			binaryWriter.Write((byte)((num2 < 256) ? ((uint)num2) : 0u));
			binaryWriter.Write((byte)0);
			binaryWriter.Write((byte)0);
			binaryWriter.Write((ushort)1);
			binaryWriter.Write((ushort)32);
			binaryWriter.Write(array.Length);
			binaryWriter.Write(num);
			num += array.Length;
		}
		foreach (var frame in frames)
		{
			byte[] item = frame.Data;
			binaryWriter.Write(item);
		}
		binaryWriter.Flush();
	}
}
