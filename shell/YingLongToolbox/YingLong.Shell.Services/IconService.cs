using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.FileProperties;

namespace YingLong.Shell.Services;

internal static class IconService
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct SHFileInfo
	{
		public nint hIcon;

		public int iIcon;

		public uint dwAttributes;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szDisplayName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string szTypeName;
	}

	private struct BitmapInfoHeader
	{
		public uint Size;

		public int Width;

		public int Height;

		public ushort Planes;

		public ushort BitCount;

		public uint Compression;

		public uint SizeImage;

		public int XPelsPerMeter;

		public int YPelsPerMeter;

		public uint ClrUsed;

		public uint ClrImportant;
	}

	private const int IconSize = 32;

	private const uint ShgfiIcon = 256u;

	private const uint ShgfiLargeIcon = 0u;

	private const uint DiNormal = 3u;

	public static async Task<ImageSource?> TryLoadAsync(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		ImageSource imageSource = await TryThumbnailAsync(path);
		if ((object)imageSource != null)
		{
			return imageSource;
		}
		ImageSource imageSource2 = await TryEmbeddedIconAsync(path);
		if ((object)imageSource2 == null)
		{
			imageSource2 = await TryExtractIconAsync(path);
		}
		return imageSource2;
	}

	private static async Task<ImageSource?> TryEmbeddedIconAsync(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			nint[] large = new nint[1];
			if (ExtractIconEx(path, 0, large, null, 1u) == 0 || large[0] == IntPtr.Zero)
			{
				return null;
			}
			try
			{
				return await DrawIconAsync(large[0]);
			}
			finally
			{
				DestroyIcon(large[0]);
			}
		}
		catch
		{
			return null;
		}
	}

	private static async Task<ImageSource?> TryExtractIconAsync(string path)
	{
		SHFileInfo info = default;
		if (SHGetFileInfo(path, 0u, ref info, (uint)Marshal.SizeOf<SHFileInfo>(), 256u) == IntPtr.Zero || info.hIcon == IntPtr.Zero)
		{
			return null;
		}
		try
		{
			return await DrawIconAsync(info.hIcon);
		}
		catch
		{
			return null;
		}
		finally
		{
			DestroyIcon(info.hIcon);
		}
	}

	private static async Task<ImageSource?> DrawIconAsync(nint hIcon)
	{
		nint dib = IntPtr.Zero;
		nint dc = IntPtr.Zero;
		try
		{
			BitmapInfoHeader header = new BitmapInfoHeader
			{
				Size = (uint)Marshal.SizeOf<BitmapInfoHeader>(),
				Width = 32,
				Height = -32,
				Planes = 1,
				BitCount = 32,
				Compression = 0u
			};
			dc = CreateCompatibleDC(IntPtr.Zero);
			dib = CreateDIBSection(dc, ref header, 0u, out var bits, IntPtr.Zero, 0u);
			if (dib == IntPtr.Zero || bits == IntPtr.Zero)
			{
				return null;
			}
			nint obj = SelectObject(dc, dib);
			DrawIconEx(dc, 0, 0, hIcon, 32, 32, 0u, IntPtr.Zero, 3u);
			SelectObject(dc, obj);
			byte[] array = new byte[4096];
			Marshal.Copy(bits, array, 0, array.Length);
			SoftwareBitmap bitmapAsync = SoftwareBitmap.CreateCopyFromBuffer(array.AsBuffer(), BitmapPixelFormat.Bgra8, 32, 32, BitmapAlphaMode.Premultiplied);
			SoftwareBitmapSource source = new SoftwareBitmapSource();
			await source.SetBitmapAsync(bitmapAsync);
			return source;
		}
		catch
		{
			return null;
		}
		finally
		{
			if (dib != IntPtr.Zero)
			{
				DeleteObject(dib);
			}
			if (dc != IntPtr.Zero)
			{
				DeleteDC(dc);
			}
		}
	}

	private static async Task<ImageSource?> TryThumbnailAsync(string path)
	{
		_ = 2;
		try
		{
			using StorageItemThumbnail stream = await (await StorageFile.GetFileFromPathAsync(path)).GetThumbnailAsync(ThumbnailMode.SingleItem, 32u);
			if ((object)stream == null || stream.Size == 0L)
			{
				return null;
			}
			BitmapImage image = new BitmapImage();
			await image.SetSourceAsync(stream);
			return image;
		}
		catch
		{
			return null;
		}
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern uint ExtractIconEx(string file, int index, nint[]? largeIcons, nint[]? smallIcons, uint count);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern nint SHGetFileInfo(string path, uint fileAttributes, ref SHFileInfo info, uint infoSize, uint flags);

	[DllImport("user32.dll")]
	private static extern bool DestroyIcon(nint icon);

	[DllImport("user32.dll")]
	private static extern bool DrawIconEx(nint dc, int x, int y, nint icon, int width, int height, uint step, nint flickerBrush, uint flags);

	[DllImport("gdi32.dll")]
	private static extern nint CreateCompatibleDC(nint dc);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteDC(nint dc);

	[DllImport("gdi32.dll")]
	private static extern nint CreateDIBSection(nint dc, ref BitmapInfoHeader header, uint usage, out nint bits, nint section, uint offset);

	[DllImport("gdi32.dll")]
	private static extern nint SelectObject(nint dc, nint obj);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(nint obj);
}
