using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using YingLong.Shell.Backdrops;
using YingLong.Shell.Models;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

public sealed class TrayMenuPopup
{
	private readonly struct Palette(Color card, Color text, Color subText, Color icon, Color separator, Color hover, Color accent, Color switchOff, Color danger, Color dangerFill, bool isLight)
	{
		public Color Card { get; } = card;

		public Color Text { get; } = text;

		public Color SubText { get; } = subText;

		public Color Icon { get; } = icon;

		public Color Separator { get; } = separator;

		public Color Hover { get; } = hover;

		public Color Accent { get; } = accent;

		public Color SwitchOff { get; } = switchOff;

		public Color Danger { get; } = danger;

		public Color DangerFill { get; } = dangerFill;

		public bool IsLight { get; } = isLight;
	}

	private enum Level
	{
		Main,
		Power,
		System,
		Repair
	}

	private enum TargetKind
	{
		Entry,
		SubAction,
		SubBack,
		Toggle,
		Footer,
		RepairDesktop,
		RepairTray,
		RepairBoth,
		RepairBack
	}

	private readonly struct Target(RectangleF bounds, TargetKind kind, int index)
	{
		public RectangleF Bounds { get; } = bounds;

		public TargetKind Kind { get; } = kind;

		public int Index { get; } = index;
	}

	private delegate nint WndProcDelegate(nint hwnd, int message, nint wParam, nint lParam);

	private delegate nint HookProc(int code, nint wParam, nint lParam);

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct WindowClass
	{
		public int Size;

		public int Style;

		public WndProcDelegate? WndProc;

		public int ClassExtra;

		public int WindowExtra;

		public nint Instance;

		public nint Icon;

		public nint Cursor;

		public nint Background;

		public nint MenuName;

		public nint ClassName;

		public nint IconSmall;
	}

	private struct NativePoint
	{
		public int X;

		public int Y;
	}

	private struct NativeSize
	{
		public int Cx;

		public int Cy;
	}

	private struct NativeRect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct MonitorInfo
	{
		public int Size;

		public NativeRect Monitor;

		public NativeRect Work;

		public int Flags;
	}

	private struct BlendFunction
	{
		public byte BlendOp;

		public byte BlendFlags;

		public byte SourceConstantAlpha;

		public byte AlphaFormat;
	}

	private struct TrackMouseEventStruct
	{
		public int Size;

		public uint Flags;

		public nint Hwnd;

		public uint HoverTime;
	}

	private struct MsllHookStruct
	{
		public NativePoint Point;

		public uint MouseData;

		public uint Flags;

		public uint Time;

		public nint ExtraInfo;
	}

	private struct KbdLlHookStruct
	{
		public uint VkCode;

		public uint ScanCode;

		public uint Flags;

		public uint Time;

		public nint ExtraInfo;
	}

	private struct BitmapInfoHeader
	{
		public int Size;

		public int Width;

		public int Height;

		public short Planes;

		public short BitCount;

		public int Compression;

		public int SizeImage;

		public int XPelsPerMeter;

		public int YPelsPerMeter;

		public int ColorsUsed;

		public int ColorsImportant;
	}

	private struct BitmapInfo
	{
		public BitmapInfoHeader Header;

		public int Colors;
	}

	private const float CardWidth = 344f;

	private const float ShadowPad = 10f;

	private const float CornerRadius = 14f;

	private const float RowHeight = 42f;

	private const float CellWidth = 158f;

	private const float CellGap = 4f;

	private const float GroupTitleHeight = 26f;

	private const float GroupGap = 8f;

	private const float SidePadding = 12f;

	private const float EntryHeight = 52f;

	private const float EntryGap = 2f;

	private const float SubHeaderHeight = 52f;

	private const float SubBackHeight = 36f;

	private const float ToggleRowHeight = 42f;

	private const float FooterHeight = 40f;

	private const float SeparatorTop = 60f;

	private const float GridTop = 68f;

	private const float SwitchWidth = 42f;

	private const float SwitchHeight = 20f;

	private const float RepairHeaderHeight = 52f;

	private const float RepairRowHeight = 50f;

	private const float RepairBackHeight = 36f;

	private Palette _pal;

	private const int WsPopup = int.MinValue;

	private const int WsExLayered = 524288;

	private const int WsExToolwindow = 128;

	private const int WsExTopmost = 8;

	private const uint UlwAlpha = 2u;

	private const int WmDestroy = 2;

	private const int WmActivate = 6;

	private const int WmTimer = 275;

	private const int WmKeyDown = 256;

	private const int WmMouseMove = 512;

	private const int WmLButtonDown = 513;

	private const int WmLButtonUp = 514;

	private const int WmRButtonDown = 516;

	private const int WmMbuttondown = 519;

	private const int WmMouseLeave = 675;

	private const int WaInactive = 0;

	private const int SwShowNoActivate = 4;

	private const uint TmeLeave = 2u;

	private const int VkEscape = 27;

	private const int WhMouseLl = 14;

	private const int WhKeyboardLl = 13;

	private const int WmSysKeyDown = 260;

	private const string ClassName = "YingLongTrayMenuPopup";

	private static nint? _classNamePtr;

	private const int WmAppHide = 32769;

	private static readonly nint HwndTopmost = new IntPtr(-1);

	private const uint SwpNosize = 1u;

	private const uint SwpNomove = 2u;

	private const uint SwpNoactivate = 16u;

	private static Font? _iconFontSmall;

	private static Font? _iconFontTiny;

	private static Font? _titleFont;

	private static Font? _statusFont;

	private static Font? _itemFont;

	private static Font? _footerFont;

	private static Font? _groupFont;

	private static readonly float[] ItemFontSizes = new float[4] { 13.5f, 12.5f, 11.5f, 10.5f };

	private static readonly Font?[] _itemFontSizeCache = new Font[ItemFontSizes.Length];

	private static Font? _badgeFont;

	private static Font? _phFontSmall;

	private static Font? _phBadgeFont;

	private static Font? _flFontSmall;

	private static PrivateFontCollection? _customIconFonts;

	private static bool _fontsLoaded;

	private static Bitmap? _logoWhite;

	private static Bitmap? _logoBlack;

	private static bool _logoLoaded;

	private static string _textFamily = "Microsoft YaHei UI";

	private static string _fontSignature = string.Empty;

	private static string _iconFamily = "Segoe Fluent Icons";

	private readonly List<Target> _targets = new List<Target>();

	private nint _hwnd;

	private WndProcDelegate? _proc;

	private TrayMenuModel? _model;

	private int _hover = -1;

	private int _width;

	private int _height;

	private int _screenX;

	private int _screenY;

	private double _scale = 1.0;

	private float _cardHeight = 386f;

	private float _cardWidth = 344f;

	private float _sep2;

	private float _toggleTop;

	private float _sep3;

	private float _footerTop;

	private readonly List<int> _powerIdx = new List<int>();

	private readonly List<int> _systemIdx = new List<int>();

	private bool _flat;

	private int _flatCount;

	private Level _level;

	private readonly List<(Level Level, int X, int Y)> _stack = new List<(Level, int, int)>();

	private float _subBackTop;

	private int _hoverPrev = -1;

	private float _hoverAlpha;

	private float _hoverPrevAlpha;

	private const float HoverFadeMs = 120f;

	private Action<int>? _repairRequested;

	private bool _hadForeground;

	private nint _mouseHook;

	private HookProc? _hookProc;

	private nint _keyboardHook;

	private HookProc? _keyboardProc;

	private static float RepairBackTop => 208f;

	private Color CardColor => _pal.Card;

	private Color TextColor => _pal.Text;

	private Color SubTextColor => _pal.SubText;

	private Color IconColor => _pal.Icon;

	private Color SeparatorColor => _pal.Separator;

	private Color HoverColor => _pal.Hover;

	private Color AccentColor => _pal.Accent;

	private Color SwitchOffColor => _pal.SwitchOff;

	private Color DangerColor => _pal.Danger;

	private Color DangerFill => _pal.DangerFill;

	public Action<int>? RepairRequested
	{
		get
		{
			return _repairRequested;
		}
		set
		{
			_repairRequested = value;
		}
	}

	private static float RepairRowTop(int index)
	{
		return 52f + (float)index * 50f;
	}

	private void ResolvePalette()
	{
		bool light = ThemeService.IsLight();
		bool dark = !light;
		Color Official(string key, string? fallback = null)
		{
			Windows.UI.Color c = OfficialTheme.Color(dark, key, fallback);
			return Color.FromArgb(c.A, c.R, c.G, c.B);
		}
		Windows.UI.Color accentOverride = ThemeService.AccentColor(light);
		Palette palette = new Palette(
			Official("SolidBackgroundFillColorTertiary", "SolidBackgroundFillColorBase"),
			Official("TextFillColorPrimary", "TextFillColorPrimaryBrush"),
			Official("TextFillColorSecondary", "TextFillColorSecondaryBrush"),
			Official("TextFillColorSecondary", "TextFillColorSecondaryBrush"),
			Official("DividerStrokeColorDefault", "DividerStrokeColorDefaultBrush"),
			Official("SubtleFillColorSecondary", "SubtleFillColorSecondaryBrush"),
			Color.FromArgb(accentOverride.A, accentOverride.R, accentOverride.G, accentOverride.B),
			Official("ControlStrongFillColorDisabled", "ControlStrongFillColorDefault"),
			Official("SystemFillColorCritical", "SystemFillColorCriticalBrush"),
			Official("SystemFillColorCritical", "SystemFillColorCriticalBrush"),
			light);
		if (SettingsService.UseCustomFontColor)
		{
			Windows.UI.Color c = BackdropSettings.ParseColor(SettingsService.FontColor, Windows.UI.Color.FromArgb(255, 255, 255, 255));
			Color color = Color.FromArgb(255, c.R, c.G, c.B);
			palette = new Palette(palette.Card, Color.FromArgb(245, color.R, color.G, color.B), Color.FromArgb(175, color.R, color.G, color.B), Color.FromArgb(205, color.R, color.G, color.B), palette.Separator, palette.Hover, palette.Accent, palette.SwitchOff, palette.Danger, palette.DangerFill, palette.IsLight);
		}
		_pal = palette;
	}

	private static bool SystemUsesLightTheme()
	{
		return ThemeService.IsLight("system");
	}

	private static Bitmap? LogoBitmap(bool light)
	{
		if (_logoLoaded)
		{
			if (!light)
			{
				return _logoWhite;
			}
			return _logoBlack;
		}
		_logoLoaded = true;
		try
		{
			string text = ThemeService.BrandGlyphFilePath(false);
			string text2 = ThemeService.BrandGlyphFilePath(true);
			if (File.Exists(text))
			{
				_logoWhite = new Bitmap(text);
			}
			if (File.Exists(text2))
			{
				_logoBlack = new Bitmap(text2);
			}
		}
		catch
		{
		}
		if (!light)
		{
			return _logoWhite;
		}
		return _logoBlack;
	}

	public void ShowMenu(TrayMenuModel model, int cursorX, int cursorY)
	{
		EnsureWindow();
		ResolvePalette();
		_model = model;
		_hover = -1;
		_hoverPrev = -1;
		_hoverAlpha = 0f;
		_hoverPrevAlpha = 0f;
		_cardWidth = 344f;
		Measure();
		SetWindowPos(_hwnd, HwndTopmost, cursorX, cursorY, 1, 1, 19u);
		_scale = (double)GetDpiForWindow(_hwnd) / 96.0;
		int num = (int)Math.Round(10.0 * _scale);
		_width = (int)Math.Round(364.0 * _scale);
		_height = (int)Math.Round((double)(_cardHeight + 20f) * _scale);
		nint monitor = MonitorFromPoint(new NativePoint
		{
			X = cursorX,
			Y = cursorY
		}, 2u);
		MonitorInfo info = new MonitorInfo
		{
			Size = Marshal.SizeOf<MonitorInfo>()
		};
		GetMonitorInfo(monitor, ref info);
		int num2 = cursorX - num;
		int num3 = cursorY - (int)Math.Round(6.0 * _scale) - (int)Math.Round((double)_cardHeight * _scale) - num;
		if (num2 + _width > info.Work.Right - 8)
		{
			num2 = info.Work.Right - 8 - _width;
		}
		if (num2 < info.Work.Left + 8)
		{
			num2 = info.Work.Left + 8;
		}
		if (num3 < info.Work.Top + 8)
		{
			num3 = cursorY + (int)Math.Round(10.0 * _scale) - num;
		}
		if (num3 + _height > info.Work.Bottom - 8)
		{
			num3 = info.Work.Bottom - 8 - _height;
		}
		if (num3 < info.Work.Top + 8)
		{
			num3 = info.Work.Top + 8;
		}
		BuildTargets();
		Render(num2, num3);
		_hadForeground = false;
		ShowWindow(_hwnd, 4);
		SetForegroundWindow(_hwnd);
		SetCapture(_hwnd);
		SetTimer(_hwnd, 1, 70, IntPtr.Zero);
		InstallMouseHook();
		InstallKeyboardHook();
	}

	public void Hide()
	{
		if (_hwnd != IntPtr.Zero)
		{
			UninstallMouseHook();
			UninstallKeyboardHook();
			KillTimer(_hwnd, 1);
			KillTimer(_hwnd, 2);
			ReleaseCapture();
			ShowWindow(_hwnd, 0);
			_hover = -1;
			_hoverPrev = -1;
			_hoverAlpha = 0f;
			_hoverPrevAlpha = 0f;
			_hadForeground = false;
			_level = Level.Main;
			_stack.Clear();
			_cardWidth = 344f;
			_cardHeight = 386f;
		}
	}

	private void Measure()
	{
		_powerIdx.Clear();
		_systemIdx.Clear();
		List<TrayMenuItem> list = _model?.Actions;
		for (int i = 0; i < (list?.Count ?? 0); i++)
		{
			if (ToolAction.IsPowerAction(list[i].Key))
			{
				_powerIdx.Add(i);
			}
			else
			{
				_systemIdx.Add(i);
			}
		}
		TrayMenuModel? model = _model;
		_flat = model != null && model.SeparateIcons && (list?.Count ?? 0) > 0;
		if (_flat)
		{
			_flatCount = list.Count;
			_sep2 = 68f + (float)_flatCount * 42f + 6f;
			_toggleTop = _sep2 + 6f;
		}
		else
		{
			_sep2 = 182f;
			_toggleTop = _sep2 + 6f;
		}
		int toggleCount = _model?.Toggles.Count ?? 0;
		int toggleRows = toggleCount;
		float num = (float)toggleRows * 30f;
		_sep3 = _toggleTop + num + 4f;
		_footerTop = _sep3 + 4f;
		_cardHeight = _footerTop + 40f + 10f;
	}

	private RectangleF EntryRect(int index)
	{
		return new RectangleF(12f, 68f + (float)index * 54f, 320f, 52f);
	}

	private RectangleF FlatRowRect(int index)
	{
		return new RectangleF(12f, 68f + (float)index * 42f, 320f, 40f);
	}

	private RectangleF SubRowRect(int index)
	{
		return new RectangleF(12f, 52f + (float)index * 42f, 320f, 40f);
	}

	private List<int> IndicesOf(Level level)
	{
		if (level != Level.Power)
		{
			return _systemIdx;
		}
		return _powerIdx;
	}

	private string TitleOf(Level level)
	{
		if (level != Level.Power)
		{
			return Localization.T("@tray.group.system");
		}
		return Localization.T("@tray.group.power");
	}

	private void MeasureSubmenu(Level level)
	{
		_cardWidth = 344f;
		int count = IndicesOf(level).Count;
		_subBackTop = 52f + (float)count * 42f + 6f;
		_cardHeight = _subBackTop + 36f + 10f;
	}

	private void BuildTargets()
	{
		_targets.Clear();
		if (_model == null)
		{
			return;
		}
		switch (_level)
		{
		case Level.Main:
		{
			if (_flat)
			{
				for (int j = 0; j < _flatCount; j++)
				{
					_targets.Add(new Target(FlatRowRect(j), TargetKind.SubAction, j));
				}
			}
			else
			{
				_targets.Add(new Target(EntryRect(0), TargetKind.Entry, 0));
				_targets.Add(new Target(EntryRect(1), TargetKind.Entry, 1));
			}
			for (int k = 0; k < _model.Toggles.Count; k++)
			{
				_targets.Add(new Target(new RectangleF(8f, _toggleTop + (float)k * 30f, 328f, 30f), TargetKind.Toggle, k));
			}
			AddFooterTargets();
			break;
		}
		case Level.Power:
		case Level.System:
		{
			List<int> list = IndicesOf(_level);
			for (int i = 0; i < list.Count; i++)
			{
				_targets.Add(new Target(SubRowRect(i), TargetKind.SubAction, list[i]));
			}
			_targets.Add(new Target(new RectangleF(8f, _subBackTop, 328f, 36f), TargetKind.SubBack, 0));
			break;
		}
		case Level.Repair:
			BuildRepairTargets();
			break;
		}
	}

	private void AddFooterTargets()
	{
		if (_model != null)
		{
			int num = Math.Max(1, _model.Footers.Count);
			float num2 = 344f / (float)num;
			for (int i = 0; i < _model.Footers.Count; i++)
			{
				_targets.Add(new Target(new RectangleF((float)i * num2, _footerTop, num2, 40f), TargetKind.Footer, i));
			}
		}
	}

	private void NavigateTo(Level level, int x, int y)
	{
		_level = level;
		_hover = -1;
		_hoverPrev = -1;
		_hoverAlpha = 0f;
		_hoverPrevAlpha = 0f;
		switch (level)
		{
		case Level.Main:
			Measure();
			break;
		case Level.Repair:
			MeasureRepair();
			break;
		default:
			MeasureSubmenu(level);
			break;
		}
		_width = (int)Math.Round(364.0 * _scale);
		_height = (int)Math.Round((double)(_cardHeight + 20f) * _scale);
		BuildTargets();
		Render(x, ClampY(y));
		SetWindowPos(_hwnd, HwndTopmost, 0, 0, 0, 0, 3u);
		BringWindowToTop(_hwnd);
		SetForegroundWindow(_hwnd);
	}

	private void OpenSubmenu(Level level, RectangleF entry, float fromHeaderHeight)
	{
		int y = _screenY + (int)Math.Round((double)(entry.Top - fromHeaderHeight) * _scale);
		_stack.Add((_level, _screenX, _screenY));
		NavigateTo(level, _screenX, ClampY(y));
	}

	private void GoBack()
	{
		if (_stack.Count == 0)
		{
			Hide();
			return;
		}
		List<(Level Level, int X, int Y)> stack = _stack;
		var (level, x, y) = stack[stack.Count - 1];
		_stack.RemoveAt(_stack.Count - 1);
		NavigateTo(level, x, y);
	}

	private int ClampY(int y)
	{
		nint monitor = MonitorFromPoint(new NativePoint
		{
			X = _screenX,
			Y = y
		}, 2u);
		MonitorInfo info = new MonitorInfo
		{
			Size = Marshal.SizeOf<MonitorInfo>()
		};
		GetMonitorInfo(monitor, ref info);
		if (y + _height > info.Work.Bottom - 8)
		{
			y = info.Work.Bottom - 8 - _height;
		}
		if (y < info.Work.Top + 8)
		{
			y = info.Work.Top + 8;
		}
		return y;
	}

	private void Render(int windowX, int windowY)
	{
		_screenX = windowX;
		_screenY = windowY;
		nint num = IntPtr.Zero;
		nint num2 = IntPtr.Zero;
		nint num3 = IntPtr.Zero;
		try
		{
			num = GetDC(IntPtr.Zero);
			num2 = CreateCompatibleDC(num);
			BitmapInfo info = new BitmapInfo
			{
				Header = new BitmapInfoHeader
				{
					Size = Marshal.SizeOf<BitmapInfoHeader>(),
					Width = _width,
					Height = -_height,
					Planes = 1,
					BitCount = 32,
					Compression = 0
				}
			};
			num3 = CreateDIBSection(num2, ref info, 0, out var bits, IntPtr.Zero, 0);
			if (num3 == IntPtr.Zero || bits == IntPtr.Zero)
			{
				return;
			}
			nint obj = SelectObject(num2, num3);
			using (Graphics graphics = Graphics.FromHdc(num2))
			{
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
				graphics.Clear(Color.Transparent);
				graphics.ScaleTransform((float)_scale, (float)_scale);
				switch (_level)
				{
				case Level.Repair:
					DrawRepairCard(graphics);
					break;
				case Level.Main:
					DrawCard(graphics);
					break;
				default:
					DrawSubmenuCard(graphics, _level);
					break;
				}
			}
			Premultiply(bits, _width * _height);
			NativeSize size = new NativeSize
			{
				Cx = _width,
				Cy = _height
			};
			NativePoint destination = new NativePoint
			{
				X = windowX,
				Y = windowY
			};
			NativePoint source = new NativePoint
			{
				X = 0,
				Y = 0
			};
			BlendFunction blend = new BlendFunction
			{
				BlendOp = 0,
				SourceConstantAlpha = byte.MaxValue,
				AlphaFormat = 1
			};
			UpdateLayeredWindow(_hwnd, num, ref destination, ref size, num2, ref source, 0, ref blend, 2u);
			SelectObject(num2, obj);
		}
		finally
		{
			if (num2 != IntPtr.Zero)
			{
				DeleteDC(num2);
			}
			if (num != IntPtr.Zero)
			{
				ReleaseDC(IntPtr.Zero, num);
			}
			if (num3 != IntPtr.Zero)
			{
				DeleteObject(num3);
			}
		}
	}

	private void DrawCard(Graphics g)
	{
		if (_model == null)
		{
			return;
		}
		EnsureFonts();
		RectangleF rectangleF = new RectangleF(10f, 10f, 344f, _cardHeight);
		DrawShell(g, rectangleF);
		using GraphicsPath path = Rounded(rectangleF, 14f);
		Region clip = g.Clip;
		g.SetClip(path, CombineMode.Intersect);
		g.TranslateTransform(10f, 10f);
		DrawHeader(g);
		DrawSeparator(g, 60f);
		if (_flat)
		{
			DrawFlatActions(g);
		}
		else
		{
			DrawEntries(g);
		}
		DrawSeparator(g, _sep2);
		DrawToggles(g);
		DrawSeparator(g, _sep3);
		DrawFooters(g);
		g.ResetTransform();
		g.Clip = clip;
	}

	private Level EntryLevel(int index)
	{
		IReadOnlyList<string> groupOrder = _model?.GroupOrder;
		if (groupOrder != null && index >= 0 && index < groupOrder.Count)
		{
			return (groupOrder[index] == "system") ? Level.System : Level.Power;
		}
		return (index == 0) ? Level.Power : Level.System;
	}

	private void DrawEntries(Graphics g)
	{
		if (_model == null)
		{
			return;
		}
		(Level, string, int)[] array = new (Level, string, int)[2]
		{
			(Level.Power, "\ue7e8", _powerIdx.Count),
			(Level.System, "\ue713", _systemIdx.Count)
		};
		for (int i = 0; i < array.Length; i++)
		{
			Level level = EntryLevel(i);
			(Level, string, int) tuple = ((level == Level.Power) ? array[0] : array[1]);
			Level item = tuple.Item1;
			string item2 = tuple.Item2;
			int item3 = tuple.Item3;
			RectangleF rect = EntryRect(i);
			float num = HoverAlphaAt(i);
			if (num > 0.01f)
			{
				using (GraphicsPath path = Rounded(RectangleF.Inflate(rect, -2f, -1f), 9f))
				{
					using SolidBrush brush = new SolidBrush(WithAlpha(HoverColor, num));
					g.FillPath(brush, path);
				}
				using GraphicsPath path2 = Rounded(new RectangleF(rect.X + 2f, rect.Y + 10f, 3f, rect.Height - 20f), 1.5f);
				using SolidBrush brush2 = new SolidBrush(WithAlpha(AccentColor, num));
				g.FillPath(brush2, path2);
			}
			using (StringFormat format = new StringFormat
			{
				Alignment = StringAlignment.Center,
				LineAlignment = StringAlignment.Center
			})
			{
				using SolidBrush brush3 = new SolidBrush(IconColor);
				g.DrawString(item2, _iconFontSmall, brush3, new RectangleF(rect.X + 11f, rect.Y, 28f, rect.Height), format);
			}
			using (StringFormat format2 = LeftFormat())
			{
				using SolidBrush brush4 = new SolidBrush(TextColor);
				g.DrawString(TitleOf(item), _titleFont, brush4, new RectangleF(rect.X + 46f, rect.Y, 150f, rect.Height), format2);
			}
			using (StringFormat format3 = new StringFormat
			{
				Alignment = StringAlignment.Far,
				LineAlignment = StringAlignment.Center
			})
			{
				using SolidBrush brush5 = new SolidBrush(SubTextColor);
				g.DrawString(Localization.Fmt(Localization.T("@tray.entry.count"), item3), _statusFont, brush5, new RectangleF(rect.Right - 62f, rect.Y, 34f, rect.Height), format3);
			}
			float num2 = rect.Right - 15f;
			float num3 = rect.Y + rect.Height / 2f;
			using Pen pen = new Pen(SubTextColor, 1.5f)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round
			};
			g.DrawLine(pen, num2, num3 - 3.5f, num2 + 3.5f, num3);
			g.DrawLine(pen, num2 + 3.5f, num3, num2, num3 + 3.5f);
		}
	}

	private void DrawFlatActions(Graphics g)
	{
		if (_model == null)
		{
			return;
		}
		for (int i = 0; i < _flatCount && i < _model.Actions.Count; i++)
		{
			TrayMenuItem trayMenuItem = _model.Actions[i];
			RectangleF rect = FlatRowRect(i);
			float num = HoverAlphaAt(i);
			if (num > 0.01f)
			{
				using (GraphicsPath path = Rounded(RectangleF.Inflate(rect, -1f, 0f), 8f))
				{
					using SolidBrush brush = new SolidBrush(WithAlpha(HoverColor, num));
					g.FillPath(brush, path);
				}
				using GraphicsPath path2 = Rounded(new RectangleF(rect.X + 1f, rect.Y + 8f, 3f, rect.Height - 16f), 1.5f);
				using SolidBrush brush2 = new SolidBrush(WithAlpha(AccentColor, num));
				g.FillPath(brush2, path2);
			}
			using (StringFormat format = LeftFormat())
			{
				using SolidBrush brush3 = new SolidBrush(IconColor);
				g.DrawString(trayMenuItem.Glyph, IconFontFor(trayMenuItem.Key) ?? _iconFontSmall, brush3, new RectangleF(rect.X + 11f, rect.Y, 26f, rect.Height), format);
			}
			if (!string.IsNullOrEmpty(trayMenuItem.BadgeGlyph))
			{
				using StringFormat format2 = new StringFormat
				{
					Alignment = StringAlignment.Center,
					LineAlignment = StringAlignment.Center
				};
				using SolidBrush brush4 = new SolidBrush(AccentColor);
				g.DrawString(trayMenuItem.BadgeGlyph, BadgeFontFor(trayMenuItem.Key) ?? _badgeFont, brush4, new RectangleF(rect.X + 11.5f, rect.Y, 13f, rect.Height), format2);
			}
			using (StringFormat format3 = LeftFormat())
			{
				using SolidBrush brush5 = new SolidBrush(TextColor);
				float num2 = (trayMenuItem.HasSubmenu ? 62f : 46f);
				g.DrawString(trayMenuItem.Title, FitFont(g, trayMenuItem.Title, rect.Width - num2 - 4f), brush5, new RectangleF(rect.X + 40f, rect.Y, rect.Width - num2, rect.Height), format3);
			}
			if (trayMenuItem.HasSubmenu)
			{
				float num3 = rect.Right - 13f;
				float num4 = rect.Y + rect.Height / 2f;
				using Pen pen = new Pen(SubTextColor, 1.5f)
				{
					StartCap = LineCap.Round,
					EndCap = LineCap.Round
				};
				g.DrawLine(pen, num3, num4 - 3.5f, num3 + 3.5f, num4);
				g.DrawLine(pen, num3 + 3.5f, num4, num3, num4 + 3.5f);
			}
		}
	}

	private void DrawSubmenuCard(Graphics g, Level level)
	{
		if (_model == null)
		{
			return;
		}
		EnsureFonts();
		RectangleF rectangleF = new RectangleF(10f, 10f, 344f, _cardHeight);
		DrawShell(g, rectangleF);
		using GraphicsPath path = Rounded(rectangleF, 14f);
		Region clip = g.Clip;
		g.SetClip(path, CombineMode.Intersect);
		g.TranslateTransform(10f, 10f);
		Bitmap? bitmap = LogoBitmap(_pal.IsLight);
		if (bitmap != null)
		{
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
			g.DrawImage(bitmap, new RectangleF(18f, 13f, 26f, 26f));
		}
		else
		{
			using StringFormat format = new StringFormat
			{
				Alignment = StringAlignment.Center,
				LineAlignment = StringAlignment.Center
			};
			using SolidBrush brush = new SolidBrush(IconColor);
			g.DrawString("\ue7e8", _iconFontSmall, brush, new RectangleF(18f, 12f, 26f, 28f), format);
		}
		using (StringFormat format2 = LeftFormat())
		{
			using SolidBrush brush2 = new SolidBrush(TextColor);
			g.DrawString(Localization.T("@product"), _titleFont, brush2, new RectangleF(50f, 6f, 250f, 22f), format2);
		}
		using (StringFormat formatTitle = LeftFormat())
		{
			using SolidBrush brushSub = new SolidBrush(SubTextColor);
			string subline = TitleOf(level) + " · " + Localization.Fmt(Localization.T("@tray.entry.count"), IndicesOf(level).Count);
			g.DrawString(subline, _statusFont, brushSub, new RectangleF(50f, 27f, 270f, 18f), formatTitle);
		}
		DrawSeparator(g, 50f);
		for (int i = 0; i < _targets.Count; i++)
		{
			Target target = _targets[i];
			RectangleF bounds = target.Bounds;
			float num = HoverAlphaAt(i);
			if (target.Kind == TargetKind.SubBack)
			{
				if (num > 0.01f)
				{
					using GraphicsPath path2 = Rounded(bounds, 6f);
					using SolidBrush brush4 = new SolidBrush(WithAlpha(HoverColor, num));
					g.FillPath(brush4, path2);
				}
				using StringFormat format4 = new StringFormat
				{
					Alignment = StringAlignment.Center,
					LineAlignment = StringAlignment.Center
				};
				using SolidBrush brush5 = new SolidBrush(SubTextColor);
				g.DrawString(Localization.T("@repair.back"), _itemFont, brush5, bounds, format4);
			}
			else
			{
				if (target.Kind != TargetKind.SubAction)
				{
					continue;
				}
				TrayMenuItem trayMenuItem = _model.Actions[target.Index];
				if (num > 0.01f)
				{
					using (GraphicsPath path3 = Rounded(RectangleF.Inflate(bounds, -1f, 0f), 8f))
					{
						using SolidBrush brush6 = new SolidBrush(WithAlpha(HoverColor, num));
						g.FillPath(brush6, path3);
					}
					using GraphicsPath path4 = Rounded(new RectangleF(bounds.X + 1f, bounds.Y + 8f, 3f, bounds.Height - 16f), 1.5f);
					using SolidBrush brush7 = new SolidBrush(WithAlpha(AccentColor, num));
					g.FillPath(brush7, path4);
				}
				using (StringFormat format5 = LeftFormat())
				{
					using SolidBrush brush8 = new SolidBrush(IconColor);
					g.DrawString(trayMenuItem.Glyph, IconFontFor(trayMenuItem.Key) ?? _iconFontSmall, brush8, new RectangleF(bounds.X + 11f, bounds.Y, 26f, bounds.Height), format5);
				}
				if (!string.IsNullOrEmpty(trayMenuItem.BadgeGlyph))
				{
					using StringFormat format6 = new StringFormat
					{
						Alignment = StringAlignment.Center,
						LineAlignment = StringAlignment.Center
					};
					using SolidBrush brush9 = new SolidBrush(AccentColor);
					g.DrawString(trayMenuItem.BadgeGlyph, BadgeFontFor(trayMenuItem.Key) ?? _badgeFont, brush9, new RectangleF(bounds.X + 11.5f, bounds.Y, 13f, bounds.Height), format6);
				}
				using (StringFormat format7 = LeftFormat())
				{
					using SolidBrush brush10 = new SolidBrush(TextColor);
					float num2 = (trayMenuItem.HasSubmenu ? 62f : 46f);
					g.DrawString(trayMenuItem.Title, FitFont(g, trayMenuItem.Title, bounds.Width - num2 - 4f), brush10, new RectangleF(bounds.X + 40f, bounds.Y, bounds.Width - num2, bounds.Height), format7);
				}
				if (trayMenuItem.HasSubmenu)
				{
					float num3 = bounds.Right - 13f;
					float num4 = bounds.Y + bounds.Height / 2f;
					using Pen pen = new Pen(SubTextColor, 1.5f)
					{
						StartCap = LineCap.Round,
						EndCap = LineCap.Round
					};
					g.DrawLine(pen, num3, num4 - 3.5f, num3 + 3.5f, num4);
					g.DrawLine(pen, num3 + 3.5f, num4, num3, num4 + 3.5f);
				}
			}
		}
		using (Pen pen2 = new Pen(SeparatorColor, 1f))
		{
			g.DrawLine(pen2, 14f, _subBackTop - 4f, 330f, _subBackTop - 4f);
		}
		g.Clip = clip;
		g.ResetTransform();
	}

	private void DrawShell(Graphics g, RectangleF card)
	{
		using (GraphicsPath path = Rounded(RectangleF.Inflate(card, 3f, 3f), 17f))
		{
			using PathGradientBrush pathGradientBrush = new PathGradientBrush(path);
			pathGradientBrush.CenterPoint = new PointF(card.X + card.Width / 2f, card.Y + card.Height / 2f + 2f);
			pathGradientBrush.CenterColor = Color.FromArgb(120, 0, 0, 0);
			pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(0, 0, 0, 0) };
			g.FillPath(pathGradientBrush, path);
		}
		using (GraphicsPath path2 = Rounded(RectangleF.Inflate(card, 10f, 10f), 24f))
		{
			using PathGradientBrush pathGradientBrush2 = new PathGradientBrush(path2);
			pathGradientBrush2.CenterPoint = new PointF(card.X + card.Width / 2f, card.Y + card.Height / 2f + 6f);
			pathGradientBrush2.CenterColor = Color.FromArgb(70, 0, 0, 0);
			pathGradientBrush2.SurroundColors = new Color[1] { Color.FromArgb(0, 0, 0, 0) };
			g.FillPath(pathGradientBrush2, path2);
		}
		using (GraphicsPath path3 = Rounded(card, 14f))
		{
			using LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(card.X, card.Y - 1f, card.Width, card.Height + 2f), Mix(CardColor, Color.White, _pal.IsLight ? 0.6 : 0.11), Mix(CardColor, Color.Black, _pal.IsLight ? 0.03 : 0.14), 90f);
			g.FillPath(brush, path3);
		}
		using GraphicsPath path4 = Rounded(card, 14f);
		using Pen pen = new Pen(Mix(CardColor, Color.White, _pal.IsLight ? 0.28 : 0.1), 1f);
		g.DrawPath(pen, path4);
	}

	private static Color Mix(Color a, Color b, double t)
	{
		return Color.FromArgb(a.A, (int)Math.Round((double)(int)a.R + (double)(b.R - a.R) * t), (int)Math.Round((double)(int)a.G + (double)(b.G - a.G) * t), (int)Math.Round((double)(int)a.B + (double)(b.B - a.B) * t));
	}

	public void PreviewRepairPanel()
	{
		OpenSubmenu(Level.System, EntryRect(1), 60f);
		OpenRepairMenu(SubRowRect(FindSubRowOf("repair-icons")));
	}

	private int FindSubRowOf(string key)
	{
		if (_model == null)
		{
			return 0;
		}
		for (int i = 0; i < _systemIdx.Count; i++)
		{
			if (_model.Actions[_systemIdx[i]].Key == key)
			{
				return i;
			}
		}
		return 0;
	}

	private void OpenRepairMenu(RectangleF cellBounds)
	{
		int y = _screenY + (int)Math.Round((double)(cellBounds.Top - 52f) * _scale);
		_stack.Add((_level, _screenX, _screenY));
		NavigateTo(Level.Repair, _screenX, ClampY(y));
	}

	private void CloseRepairMenu(int flags)
	{
		if (flags <= 0)
		{
			GoBack();
			return;
		}
		Hide();
		_repairRequested?.Invoke(flags);
	}

	private void MeasureRepair()
	{
		_cardWidth = 344f;
		_cardHeight = 254f;
	}

	private void BuildRepairTargets()
	{
		_targets.Clear();
		for (int i = 0; i < 3; i++)
		{
			List<Target> targets = _targets;
			RectangleF bounds = new RectangleF(8f, RepairRowTop(i), 328f, 48f);
			targets.Add(new Target(bounds, i switch
			{
				0 => TargetKind.RepairDesktop, 
				1 => TargetKind.RepairTray, 
				_ => TargetKind.RepairBoth, 
			}, i));
		}
		_targets.Add(new Target(new RectangleF(8f, RepairBackTop, 328f, 36f), TargetKind.RepairBack, 0));
	}

	private void DrawRepairCard(Graphics g)
	{
		EnsureFonts();
		RectangleF rectangleF = new RectangleF(10f, 10f, _cardWidth, _cardHeight);
		DrawShell(g, rectangleF);
		using GraphicsPath path = Rounded(rectangleF, 14f);
		Region clip = g.Clip;
		g.SetClip(path, CombineMode.Intersect);
		g.TranslateTransform(10f, 10f);
		using (StringFormat format = new StringFormat
		{
			Alignment = StringAlignment.Center,
			LineAlignment = StringAlignment.Center
		})
		{
			using SolidBrush brush = new SolidBrush(IconColor);
			g.DrawString("\ue5d4", IconFontFor("repair-icons") ?? _iconFontSmall, brush, new RectangleF(18f, 12f, 26f, 28f), format);
		}
		using (StringFormat format2 = LeftFormat())
		{
			using SolidBrush brush2 = new SolidBrush(TextColor);
			g.DrawString(Localization.T("@repair.title"), _titleFont, brush2, new RectangleF(52f, 12f, 180f, 28f), format2);
		}
		using (StringFormat format3 = new StringFormat
		{
			Alignment = StringAlignment.Far,
			LineAlignment = StringAlignment.Center
		})
		{
			using SolidBrush brush3 = new SolidBrush(SubTextColor);
			g.DrawString(Localization.T("@repair.pickOne"), _statusFont, brush3, new RectangleF(236f, 12f, 90f, 28f), format3);
		}
		DrawSeparator(g, 50f);
		string[] array = new string[3]
		{
			Localization.T("@repair.desktop"),
			Localization.T("@repair.tray"),
			Localization.T("@repair.both")
		};
		string[] array2 = new string[3]
		{
			Localization.T("@repair.desktopHint"),
			Localization.T("@repair.trayHint"),
			Localization.T("@repair.bothHint")
		};
		for (int i = 0; i < _targets.Count; i++)
		{
			Target target = _targets[i];
			RectangleF bounds = target.Bounds;
			float num = HoverAlphaAt(i);
			if (target.Kind == TargetKind.RepairBack)
			{
				if (num > 0.01f)
				{
					using GraphicsPath path2 = Rounded(bounds, 6f);
					using SolidBrush brush4 = new SolidBrush(WithAlpha(HoverColor, num));
					g.FillPath(brush4, path2);
				}
				using (StringFormat format4 = new StringFormat
				{
					Alignment = StringAlignment.Center,
					LineAlignment = StringAlignment.Center
				})
				{
					using SolidBrush brush5 = new SolidBrush(SubTextColor);
					g.DrawString(Localization.T("@repair.back"), _itemFont, brush5, bounds, format4);
				}
				continue;
			}
			if (num > 0.01f)
			{
				using GraphicsPath path3 = Rounded(RectangleF.Inflate(bounds, -1f, 0f), 8f);
				using SolidBrush brush6 = new SolidBrush(WithAlpha(HoverColor, num));
				g.FillPath(brush6, path3);
			}
			using (StringFormat format5 = LeftFormat())
			{
				using SolidBrush brush7 = new SolidBrush(TextColor);
				g.DrawString(array[target.Index], _itemFont, brush7, new RectangleF(bounds.X + 12f, bounds.Y + 7f, bounds.Width - 24f, 20f), format5);
			}
			using (StringFormat format6 = LeftFormat())
			{
				using SolidBrush brush8 = new SolidBrush(SubTextColor);
				g.DrawString(array2[target.Index], _statusFont, brush8, new RectangleF(bounds.X + 12f, bounds.Y + 27f, bounds.Width - 24f, 16f), format6);
			}
			if (i < 2)
			{
				using Pen pen = new Pen(SeparatorColor, 1f);
				g.DrawLine(pen, 14f, bounds.Bottom + 1f, 330f, bounds.Bottom + 1f);
			}
		}
		using (Pen pen2 = new Pen(SeparatorColor, 1f))
		{
			g.DrawLine(pen2, 14f, RepairBackTop - 4f, 330f, RepairBackTop - 4f);
		}
		g.Clip = clip;
		g.ResetTransform();
	}

	private void DrawHeader(Graphics g)
	{
		RectangleF rectangleF = new RectangleF(20f, 13f, 34f, 34f);
		Bitmap bitmap = LogoBitmap(_pal.IsLight);
		if (bitmap != null)
		{
			InterpolationMode interpolationMode = g.InterpolationMode;
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
			g.PixelOffsetMode = PixelOffsetMode.HighQuality;
			g.DrawImage(bitmap, rectangleF);
			g.InterpolationMode = interpolationMode;
		}
		else
		{
			using (GraphicsPath path = Rounded(rectangleF, 6f))
			{
				using SolidBrush brush = new SolidBrush(AccentColor);
				g.FillPath(brush, path);
			}
			using StringFormat format = new StringFormat
			{
				Alignment = StringAlignment.Center,
				LineAlignment = StringAlignment.Center
			};
			using Font font = CreateFont(_textFamily, 14f, FontStyle.Bold);
			using SolidBrush brush2 = new SolidBrush(Color.White);
			g.DrawString("应", font, brush2, rectangleF, format);
		}
		using (StringFormat format2 = LeftFormat())
		{
			using SolidBrush brush3 = new SolidBrush(TextColor);
			g.DrawString(_model.Title, _titleFont, brush3, new RectangleF(64f, 15f, 230f, 30f), format2);
		}
		if (string.IsNullOrWhiteSpace(_model.Status))
		{
			return;
		}
		using StringFormat format3 = new StringFormat
		{
			Alignment = StringAlignment.Far,
			LineAlignment = StringAlignment.Center,
			Trimming = StringTrimming.EllipsisCharacter,
			FormatFlags = StringFormatFlags.NoWrap
		};
		using SolidBrush brush4 = new SolidBrush(SubTextColor);
		g.DrawString(_model.Status, _statusFont, brush4, new RectangleF(196f, 15f, 128f, 30f), format3);
	}

	private float HoverAlphaAt(int index)
	{
		float num = 0f;
		if (index == _hover)
		{
			num += _hoverAlpha;
		}
		if (index == _hoverPrev)
		{
			num += _hoverPrevAlpha;
		}
		return Math.Min(1f, num);
	}

	private static Color WithAlpha(Color color, float factor)
	{
		return Color.FromArgb((int)Math.Round(Math.Min(255f, (float)(int)color.A * factor)), color.R, color.G, color.B);
	}

	private void SetHover(int next)
	{
		if (next != _hover)
		{
			_hoverPrev = _hover;
			_hoverPrevAlpha = _hoverAlpha;
			_hover = next;
			_hoverAlpha = 0f;
			if (_hwnd != IntPtr.Zero)
			{
				SetTimer(_hwnd, 2, 15, IntPtr.Zero);
			}
			Refresh();
		}
	}

	private void OnHoverTick()
	{
		float num = 0.125f;
		_hoverAlpha = Math.Min(1f, _hoverAlpha + num);
		_hoverPrevAlpha = Math.Max(0f, _hoverPrevAlpha - num);
		if (_hoverAlpha >= 1f && _hoverPrevAlpha <= 0f)
		{
			_hoverPrev = -1;
			if (_hwnd != IntPtr.Zero)
			{
				KillTimer(_hwnd, 2);
			}
		}
		Refresh();
	}

	private void DrawToggles(Graphics g)
	{
		if (_model == null)
		{
			return;
		}
		for (int i = 0; i < _targets.Count; i++)
		{
			Target target = _targets[i];
			if (target.Kind != TargetKind.Toggle)
			{
				continue;
			}
			TrayToggleItem trayToggleItem = _model.Toggles[target.Index];
			RectangleF bounds = target.Bounds;
			float num = HoverAlphaAt(i);
			if (num > 0.01f)
			{
				using GraphicsPath path = Rounded(RectangleF.Inflate(bounds, -2f, 0f), 8f);
				using SolidBrush brush = new SolidBrush(WithAlpha(HoverColor, num));
				g.FillPath(brush, path);
			}
			using (StringFormat format2 = LeftFormat())
			{
				using SolidBrush brush3 = new SolidBrush(TextColor);
				g.DrawString(trayToggleItem.Label, _statusFont, brush3, new RectangleF(bounds.X + 8f, bounds.Y, bounds.Width - 48f, bounds.Height), format2);
			}
			DrawSwitch(g, bounds.Right - 38f, bounds.Y + (bounds.Height - 18f) / 2f, trayToggleItem.IsOn);
		}
	}

	private void DrawSwitch(Graphics g, float x, float y, bool on)
	{
		using (GraphicsPath path = Rounded(new RectangleF(x, y, 32f, 18f), 9f))
		{
			using SolidBrush brush = new SolidBrush(on ? AccentColor : SwitchOffColor);
			g.FillPath(brush, path);
		}
		float x2 = (on ? (x + 32f - 2.5f - 13f) : (x + 2.5f));
		using GraphicsPath path2 = Rounded(new RectangleF(x2, y + 2.5f, 13f, 13f), 6.5f);
		using SolidBrush brush2 = new SolidBrush(Color.White);
		g.FillPath(brush2, path2);
	}

	private void DrawFooters(Graphics g)
	{
		if (_model == null || _model.Footers.Count == 0)
		{
			return;
		}
		int count = _model.Footers.Count;
		float num = 344f / (float)count;
		if (_hover >= 0 && _hover < _targets.Count && _targets[_hover].Kind == TargetKind.Footer)
		{
			using SolidBrush brush = new SolidBrush(Color.FromArgb(14, 255, 255, 255));
			g.FillRectangle(brush, _targets[_hover].Bounds);
		}
		for (int i = 0; i < count; i++)
		{
			TrayFooterItem trayFooterItem = _model.Footers[i];
			using (StringFormat format = new StringFormat
			{
				Alignment = StringAlignment.Center,
				LineAlignment = StringAlignment.Center
			})
			{
				using SolidBrush brush2 = new SolidBrush(trayFooterItem.Destructive ? DangerColor : TextColor);
				g.DrawString(trayFooterItem.Label, _footerFont, brush2, new RectangleF((float)i * num, _footerTop, num, 40f), format);
			}
			if (i < count - 1)
			{
				using Pen pen = new Pen(Color.FromArgb(20, 255, 255, 255), 1f);
				g.DrawLine(pen, (float)(i + 1) * num, _footerTop + 10f, (float)(i + 1) * num, _footerTop + 40f - 10f);
			}
		}
	}

	private void DrawSeparator(Graphics g, float y)
	{
		using Pen pen = new Pen(SeparatorColor, 1f);
		g.DrawLine(pen, 14f, y, 330f, y);
	}

	private static StringFormat LeftFormat()
	{
		return new StringFormat
		{
			LineAlignment = StringAlignment.Center,
			Trimming = StringTrimming.EllipsisCharacter,
			FormatFlags = StringFormatFlags.NoWrap
		};
	}

	private static void EnsureFonts()
	{
		string configuredFamily = SettingsService.Current.FontFamily;
		string fontWeightLevel = SettingsService.Current.FontWeightLevel;
		string text = configuredFamily + "|" + fontWeightLevel;
		if (_fontsLoaded && string.Equals(_fontSignature, text, StringComparison.Ordinal))
		{
			return;
		}
		_fontsLoaded = true;
		_fontSignature = text;
		_titleFont = null;
		_statusFont = null;
		_itemFont = null;
		_footerFont = null;
		_groupFont = null;
		for (int i = 0; i < _itemFontSizeCache.Length; i++)
		{
			_itemFontSizeCache[i] = null;
		}
		List<string> list = new List<string>();
		using (InstalledFontCollection installedFontCollection = new InstalledFontCollection())
		{
			FontFamily[] families = installedFontCollection.Families;
			foreach (FontFamily fontFamily in families)
			{
				list.Add(fontFamily.Name);
			}
		}
		if (configuredFamily.Length > 0 && list.Exists((string name) => name.Equals(configuredFamily, StringComparison.OrdinalIgnoreCase)))
		{
			_textFamily = configuredFamily;
		}
		else if (!list.Exists((string name) => name.Equals("Microsoft YaHei UI", StringComparison.OrdinalIgnoreCase)))
		{
			_textFamily = "Segoe UI";
		}
		else
		{
			_textFamily = "Microsoft YaHei UI";
		}
		if (!list.Exists((string name) => name.Equals("Segoe Fluent Icons", StringComparison.OrdinalIgnoreCase)))
		{
			_iconFamily = (list.Exists((string name) => name.Equals("Segoe MDL2 Assets", StringComparison.OrdinalIgnoreCase)) ? "Segoe MDL2 Assets" : "Segoe UI Symbol");
		}
		_iconFontSmall = CreateFont(_iconFamily, 15.5f, FontStyle.Regular);
		_iconFontTiny = CreateFont(_iconFamily, 13.5f, FontStyle.Regular);
		_badgeFont = CreateFont(_iconFamily, 9f, FontStyle.Regular);
		LoadCustomIconFonts();
		_titleFont = CreateFont(_textFamily, 17f, FontStyle.Bold);
		_statusFont = CreateFont(_textFamily, 12f, (!(fontWeightLevel == "normal")) ? FontStyle.Bold : FontStyle.Regular);
		_itemFont = ItemFontOfSize(0);
		_footerFont = CreateFont(_textFamily, 12.5f, FontStyle.Bold);
		_groupFont = CreateFont(_textFamily, 11.5f, FontStyle.Bold);
	}

	private static Font FitFont(Graphics g, string text, float available)
	{
		for (int i = 0; i < ItemFontSizes.Length; i++)
		{
			Font font = ItemFontOfSize(i);
			if (g.MeasureString(text, font, int.MaxValue, StringFormat.GenericTypographic).Width <= available)
			{
				return font;
			}
		}
		return ItemFontOfSize(ItemFontSizes.Length - 1);
	}

	private static Font ItemFontOfSize(int index)
	{
		if (_itemFontSizeCache[index] != null)
		{
			return _itemFontSizeCache[index];
		}
		_itemFontSizeCache[index] = CreateFont(_textFamily, ItemFontSizes[index], FontStyle.Bold);
		return _itemFontSizeCache[index];
	}

	private static void LoadCustomIconFonts()
	{
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts");
			PrivateFontCollection privateFontCollection = new PrivateFontCollection();
			string[] array = new string[2] { "Phosphor-Heavy.ttf", "FluentSystemIcons-Filled.ttf" };
			foreach (string path2 in array)
			{
				string text = Path.Combine(path, path2);
				if (File.Exists(text))
				{
					privateFontCollection.AddFontFile(text);
				}
			}
			if (privateFontCollection.Families.Length != 0)
			{
				_customIconFonts = privateFontCollection;
				FontFamily fontFamily = privateFontCollection.Families.FirstOrDefault((FontFamily f) => f.Name.StartsWith("Phosphor", StringComparison.OrdinalIgnoreCase));
				if (fontFamily != null)
				{
					_phFontSmall = new Font(fontFamily, 18f, FontStyle.Regular, GraphicsUnit.Pixel);
					_phBadgeFont = new Font(fontFamily, 7.5f, FontStyle.Regular, GraphicsUnit.Pixel);
				}
				FontFamily fontFamily2 = privateFontCollection.Families.FirstOrDefault((FontFamily f) => f.Name.StartsWith("FluentSystemIcons", StringComparison.OrdinalIgnoreCase));
				if (fontFamily2 != null)
				{
					_flFontSmall = new Font(fontFamily2, 15.5f, FontStyle.Regular, GraphicsUnit.Pixel);
				}
			}
		}
		catch
		{
		}
	}

	private static Font? IconFontFor(string key)
	{
		if (!IsPhosphorKey(key))
		{
			return _iconFontSmall;
		}
		return _phFontSmall ?? _iconFontSmall;
	}

	private static Font? BadgeFontFor(string key)
	{
		if (!IsPhosphorKey(key))
		{
			return _badgeFont;
		}
		return _phBadgeFont ?? _badgeFont;
	}

	private static bool IsPhosphorKey(string key)
	{
		switch (key)
		{
		case "firmware":
		case "net-diag":
		case "shutdown":
		case "devices":
		case "restart":
		case "taskmgr":
		case "flush-dns":
		case "hibernate":
		case "desktop-icons":
		case "reset-network":
		case "advanced-restart":
		case "sleep":
		case "repair-icons":
		case "lock":
			return true;
		default:
			return false;
		}
	}

	private static Font CreateFont(string family, float size, FontStyle style)
	{
		try
		{
			return new Font(family, size, style, GraphicsUnit.Pixel);
		}
		catch
		{
			return new Font(FontFamily.GenericSansSerif, size, style, GraphicsUnit.Pixel);
		}
	}

	private static GraphicsPath Rounded(RectangleF rect, float radius)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		float num = radius * 2f;
		if (num <= 0f)
		{
			graphicsPath.AddRectangle(rect);
			return graphicsPath;
		}
		graphicsPath.AddArc(rect.X, rect.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(rect.Right - num, rect.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(rect.Right - num, rect.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(rect.X, rect.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	private static void Premultiply(nint bits, int pixelCount)
	{
		int num = pixelCount * 4;
		byte[] array = new byte[num];
		Marshal.Copy(bits, array, 0, num);
		for (int i = 0; i < num; i += 4)
		{
			byte b = array[i + 3];
			switch (b)
			{
			case 0:
				array[i] = 0;
				array[i + 1] = 0;
				array[i + 2] = 0;
				break;
			default:
				array[i] = (byte)(array[i] * b / 255);
				array[i + 1] = (byte)(array[i + 1] * b / 255);
				array[i + 2] = (byte)(array[i + 2] * b / 255);
				break;
			case byte.MaxValue:
				break;
			}
		}
		Marshal.Copy(array, 0, bits, num);
	}

	private void EnsureWindow()
	{
		if (_hwnd == IntPtr.Zero)
		{
			_proc = WndProc;
			nint moduleHandle = GetModuleHandle(null);
			nint valueOrDefault = _classNamePtr.GetValueOrDefault();
			nint num;
			if (!_classNamePtr.HasValue)
			{
				valueOrDefault = Marshal.StringToHGlobalUni("YingLongTrayMenuPopup");
				_classNamePtr = valueOrDefault;
				num = valueOrDefault;
			}
			else
			{
				num = valueOrDefault;
			}
			nint className = num;
			WindowClass wc = new WindowClass
			{
				Size = Marshal.SizeOf<WindowClass>(),
				Style = 3,
				WndProc = _proc,
				Instance = moduleHandle,
				Cursor = LoadCursor(IntPtr.Zero, new IntPtr(32512)),
				ClassName = className
			};
			RegisterClassEx(ref wc);
			_hwnd = CreateWindowEx(524424, "YingLongTrayMenuPopup", "应龙托盘菜单", int.MinValue, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, moduleHandle, IntPtr.Zero);
		}
	}

	private nint WndProc(nint hwnd, int message, nint wParam, nint lParam)
	{
		switch (message)
		{
		case 512:
		{
			int hover = HitTest(ToDip(LowWord(lParam)), ToDip(HighWord(lParam)));
			SetHover(hover);
			TrackMouseEventStruct track = new TrackMouseEventStruct
			{
				Size = Marshal.SizeOf<TrackMouseEventStruct>(),
				Flags = 2u,
				Hwnd = hwnd
			};
			TrackMouseEvent(ref track);
			return IntPtr.Zero;
		}
		case 675:
			SetHover(-1);
			return IntPtr.Zero;
		case 513:
			if (!InsideCard(LowWord(lParam), HighWord(lParam)))
			{
				Hide();
			}
			return IntPtr.Zero;
		case 516:
		case 519:
			if (!InsideCard(LowWord(lParam), HighWord(lParam)))
			{
				Hide();
			}
			return IntPtr.Zero;
		case 514:
		{
			int num = LowWord(lParam);
			int num2 = HighWord(lParam);
			if (!InsideCard(num, num2))
			{
				Hide();
				return IntPtr.Zero;
			}
			int num3 = HitTest(ToDip(num), ToDip(num2));
			if (num3 >= 0 && num3 < _targets.Count)
			{
				Activate(_targets[num3]);
			}
			return IntPtr.Zero;
		}
		case 256:
			if ((int)wParam == 27)
			{
				Hide();
				return IntPtr.Zero;
			}
			break;
		case 275:
			if ((int)wParam == 2)
			{
				OnHoverTick();
			}
			else
			{
				OnDismissTick();
			}
			return IntPtr.Zero;
		case 32769:
			Hide();
			return IntPtr.Zero;
		case 2:
			UninstallMouseHook();
			UninstallKeyboardHook();
			_hwnd = IntPtr.Zero;
			break;
		}
		return DefWindowProc(hwnd, message, wParam, lParam);
	}

	private void Activate(Target target)
	{
		if (_level == Level.Repair)
		{
			switch (target.Kind)
			{
			case TargetKind.RepairDesktop:
				CloseRepairMenu(1);
				break;
			case TargetKind.RepairTray:
				CloseRepairMenu(2);
				break;
			case TargetKind.RepairBoth:
				CloseRepairMenu(3);
				break;
			case TargetKind.RepairBack:
				CloseRepairMenu(0);
				break;
			}
		}
		else
		{
			if (_model == null)
			{
				return;
			}
			switch (target.Kind)
			{
			case TargetKind.Entry:
			{
				Level level = EntryLevel(target.Index);
				OpenSubmenu(level, target.Bounds, 60f);
				break;
			}
			case TargetKind.SubAction:
			{
				TrayMenuItem trayMenuItem = _model.Actions[target.Index];
				if (trayMenuItem.Key == "repair-icons" && _repairRequested != null)
				{
					OpenRepairMenu(target.Bounds);
					break;
				}
				Hide();
				trayMenuItem.Command?.Invoke();
				break;
			}
			case TargetKind.SubBack:
				GoBack();
				break;
			case TargetKind.Toggle:
			{
				TrayToggleItem trayToggleItem = _model.Toggles[target.Index];
				trayToggleItem.IsOn = !trayToggleItem.IsOn;
				Refresh();
				trayToggleItem.Changed?.Invoke(trayToggleItem.IsOn);
				break;
			}
			case TargetKind.Footer:
			{
				TrayFooterItem trayFooterItem = _model.Footers[target.Index];
				Hide();
				trayFooterItem.Command?.Invoke();
				break;
			}
			}
		}
	}

	private void OnDismissTick()
	{
		if (IsWindowVisible(_hwnd))
		{
			if (GetForegroundWindow() == _hwnd)
			{
				_hadForeground = true;
			}
			else if (_hadForeground)
			{
				Hide();
			}
		}
	}

	private void InstallMouseHook()
	{
		if (_mouseHook == IntPtr.Zero)
		{
			_hookProc = OnMouseHook;
			_mouseHook = SetWindowsHookEx(14, _hookProc, IntPtr.Zero, 0u);
		}
	}

	private void UninstallMouseHook()
	{
		if (_mouseHook != IntPtr.Zero)
		{
			UnhookWindowsHookEx(_mouseHook);
			_mouseHook = IntPtr.Zero;
		}
		_hookProc = null;
	}

	private void InstallKeyboardHook()
	{
		if (_keyboardHook == IntPtr.Zero)
		{
			_keyboardProc = OnKeyboardHook;
			_keyboardHook = SetWindowsHookEx(13, _keyboardProc, IntPtr.Zero, 0u);
		}
	}

	private void UninstallKeyboardHook()
	{
		if (_keyboardHook != IntPtr.Zero)
		{
			UnhookWindowsHookEx(_keyboardHook);
			_keyboardHook = IntPtr.Zero;
		}
		_keyboardProc = null;
	}

	private nint OnKeyboardHook(int code, nint wParam, nint lParam)
	{
		if (code >= 0)
		{
			int num = (int)wParam;
			if ((num == 256 || num == 260) && Marshal.PtrToStructure<KbdLlHookStruct>(lParam).VkCode == 27)
			{
				PostMessage(_hwnd, 32769, IntPtr.Zero, IntPtr.Zero);
				return new IntPtr(1);
			}
		}
		return CallNextHookEx(_keyboardHook, code, wParam, lParam);
	}

	private nint OnMouseHook(int code, nint wParam, nint lParam)
	{
		if (code >= 0)
		{
			int num = (int)wParam;
			if (num == 513 || num == 516 || num == 519)
			{
				MsllHookStruct msllHookStruct = Marshal.PtrToStructure<MsllHookStruct>(lParam);
				if (!InsideCard(msllHookStruct.Point.X - _screenX, msllHookStruct.Point.Y - _screenY))
				{
					PostMessage(_hwnd, 32769, IntPtr.Zero, IntPtr.Zero);
					return new IntPtr(1);
				}
			}
		}
		return CallNextHookEx(_mouseHook, code, wParam, lParam);
	}

	private bool InsideCard(int x, int y)
	{
		int num = (int)Math.Round(10.0 * _scale);
		if (x >= num && y >= num && x < _width - num)
		{
			return y < _height - num;
		}
		return false;
	}

	private float ToDip(int px)
	{
		return (float)((double)px / _scale - 10.0);
	}

	private int HitTest(float x, float y)
	{
		for (int i = 0; i < _targets.Count; i++)
		{
			if (_targets[i].Bounds.Contains(x, y))
			{
				return i;
			}
		}
		return -1;
	}

	private void Refresh()
	{
		if (_hwnd != IntPtr.Zero)
		{
			Render(_screenX, _screenY);
		}
	}

	private static int LowWord(nint value)
	{
		return (int)((long)value & 0xFFFFL);
	}

	private static int HighWord(nint value)
	{
		return (int)(((long)value >> 16) & 0xFFFF);
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern ushort RegisterClassEx(ref WindowClass wc);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern nint CreateWindowEx(int exStyle, string className, string windowName, int style, int x, int y, int width, int height, nint parent, nint menu, nint instance, nint param);

	[DllImport("user32.dll")]
	private static extern nint DefWindowProc(nint hwnd, int message, nint wParam, nint lParam);

	[DllImport("user32.dll")]
	private static extern bool ShowWindow(nint hwnd, int command);

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(nint hwnd);

	[DllImport("user32.dll")]
	private static extern bool BringWindowToTop(nint hwnd);

	[DllImport("user32.dll")]
	private static extern nint SetCapture(nint hwnd);

	[DllImport("user32.dll")]
	private static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(nint hwnd, nint insertAfter, int x, int y, int width, int height, uint flags);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint hwnd);

	[DllImport("user32.dll")]
	private static extern nint GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern bool PostMessage(nint hwnd, int message, nint wParam, nint lParam);

	[DllImport("user32.dll")]
	private static extern nint SetTimer(nint hwnd, int id, int interval, nint callback);

	[DllImport("user32.dll")]
	private static extern bool KillTimer(nint hwnd, int id);

	[DllImport("user32.dll")]
	private static extern nint MonitorFromPoint(NativePoint point, uint flags);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern bool GetMonitorInfo(nint monitor, ref MonitorInfo info);

	[DllImport("user32.dll")]
	private static extern bool TrackMouseEvent(ref TrackMouseEventStruct track);

	[DllImport("user32.dll")]
	private static extern uint GetDpiForWindow(nint hwnd);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern nint GetModuleHandle(string? name);

	[DllImport("user32.dll")]
	private static extern nint LoadCursor(nint instance, nint cursorName);

	[DllImport("user32.dll")]
	private static extern nint GetDC(nint hwnd);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(nint hwnd, nint dc);

	[DllImport("gdi32.dll")]
	private static extern nint CreateCompatibleDC(nint dc);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteDC(nint dc);

	[DllImport("gdi32.dll")]
	private static extern nint CreateDIBSection(nint dc, ref BitmapInfo info, int usage, out nint bits, nint section, int offset);

	[DllImport("gdi32.dll")]
	private static extern nint SelectObject(nint dc, nint obj);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(nint obj);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool UpdateLayeredWindow(nint hwnd, nint screenDc, ref NativePoint destination, ref NativeSize size, nint sourceDc, ref NativePoint source, int colorKey, ref BlendFunction blend, uint flags);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern nint SetWindowsHookEx(int hook, HookProc callback, nint module, uint threadId);

	[DllImport("user32.dll")]
	private static extern bool UnhookWindowsHookEx(nint hook);

	[DllImport("user32.dll")]
	private static extern nint CallNextHookEx(nint hook, int code, nint wParam, nint lParam);
}
