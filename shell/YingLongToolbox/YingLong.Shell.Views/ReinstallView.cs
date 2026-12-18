using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class ReinstallView : UserControl, IComponentConnector
{
	private IReadOnlyList<InstalledApp> _apps = Array.Empty<InstalledApp>();

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock ExportHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel RowsPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button ExportButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SubtitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	private TextBlock? _ownTitle;

	public ReinstallView()
	{
		InitializeComponent();
		Loaded += (object _, RoutedEventArgs _) =>
		{
			Rescan();
			HideOwnTitle();
		};
	}

	internal void HideOwnTitle()
	{
		if (_ownTitle != null)
		{
			_ownTitle.Visibility = Visibility.Collapsed;
			return;
		}
		_ownTitle = FindOwnTitle(this, Localization.T("重装清单"));
		if (_ownTitle != null)
		{
			_ownTitle.Visibility = Visibility.Collapsed;
		}
	}

	private static TextBlock? FindOwnTitle(DependencyObject root, string text)
	{
		int count = VisualTreeHelper.GetChildrenCount(root);
		for (int i = 0; i < count; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(root, i);
			if (child is TextBlock textBlock && textBlock.FontSize >= 16.0 && textBlock.Text == text)
			{
				return textBlock;
			}
			TextBlock found = FindOwnTitle(child, text);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}

	private void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		Rescan();
	}

	private void Rescan()
	{
		_apps = InstalledApps.Scan();
		SubtitleText.Text = ((_apps.Count == 0) ? Localization.T("没扫到已安装的程序") : Localization.Fmt("本机装了 {0} 个程序，按名称排好，重装时照这份装回去", _apps.Count));
		FillRows();
	}

	private void FillRows()
	{
		RowsPanel.Children.Clear();
		foreach (InstalledApp item in _apps.Take(24))
		{
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 1.0
			};
			stackPanel.Children.Add(new TextBlock
			{
				Text = item.Name,
				FontSize = 12.5,
				FontWeight = FontWeights.SemiBold,
				TextWrapping = TextWrapping.Wrap
			});
			List<string> list = new List<string>();
			if (item.Version.Length > 0)
			{
				list.Add(item.Version);
			}
			if (item.Publisher.Length > 0)
			{
				list.Add(item.Publisher);
			}
			if (item.SizeText != "—")
			{
				list.Add(item.SizeText);
			}
			if (item.InstallDate != "—")
			{
				list.Add(item.InstallDate);
			}
			string text = string.Join(" · ", list);
			if (text.Length > 0)
			{
				stackPanel.Children.Add(new TextBlock
				{
					Text = text,
					FontSize = 11.5,
					TextWrapping = TextWrapping.Wrap,
					Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
				});
			}
			RowsPanel.Children.Add(stackPanel);
		}
		if (_apps.Count > 24)
		{
			RowsPanel.Children.Add(new TextBlock
			{
				Text = Localization.Fmt("另外 {0} 个没列出，导出的清单里有全部", _apps.Count - 24),
				FontSize = 11.5,
				Opacity = 0.7
			});
		}
	}

	private void OnExportClick(object sender, RoutedEventArgs e)
	{
		if (_apps.Count == 0)
		{
			ExportHint.Text = Localization.T("清单是空的，先重新扫描");
			return;
		}
		try
		{
			string text = DateTime.Now.ToString("yyyyMMdd-HHmm");
			string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), Localization.T("应龙工具箱导出"), Localization.T("重装清单-") + text);
			Directory.CreateDirectory(text2);
			string path = Path.Combine(text2, Localization.T("已装程序.csv"));
			string path2 = Path.Combine(text2, Localization.T("winget-还原.ps1"));
			File.WriteAllText(path, BuildCsv(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
			File.WriteAllText(path2, BuildScript(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			ExportHint.Text = Localization.Fmt("已导出 {0} 个程序到 {1}", _apps.Count, text2);
			ShellOpen(text2);
		}
		catch (Exception ex)
		{
			ExportHint.Text = Localization.Fmt("导出失败：{0}", ex.Message);
		}
	}

	private string BuildCsv()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Localization.T("名称,版本,发布者,安装日期,大小(MB),安装范围"));
		foreach (InstalledApp app in _apps)
		{
			InlineArray6<string> buffer = default;
			buffer[0] = Quote(app.Name);
			buffer[1] = Quote(app.Version);
			buffer[2] = Quote(app.Publisher);
			buffer[3] = Quote(app.InstallDate);
			buffer[4] = Quote((app.SizeKb <= 0) ? string.Empty : ((double)app.SizeKb / 1024.0).ToString("0.#"));
			buffer[5] = Quote(app.MachineWide ? Localization.T("整机") : Localization.T("当前用户"));
			stringBuilder.AppendLine(string.Join(",", (ReadOnlySpan<string?>)buffer));
		}
		return stringBuilder.ToString();
	}

	private string BuildScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(Localization.T("# 按清单逐条装回；winget 按名字找不到时，用 winget search 查准确 ID 再装。"));
		stringBuilder.AppendLine("$ErrorActionPreference = 'Continue'");
		stringBuilder.AppendLine();
		foreach (InstalledApp app in _apps)
		{
			string value = app.Name.Replace("\"", "'");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(79, 1, stringBuilder2);
			handler.AppendLiteral("winget install --name \"");
			handler.AppendFormatted(value);
			handler.AppendLiteral("\" --accept-package-agreements --accept-source-agreements");
			stringBuilder2.AppendLine(ref handler);
		}
		return stringBuilder.ToString();
	}

	private static string Quote(string value)
	{
		if (value.IndexOfAny(new char[3] { ',', '"', '\n' }) < 0)
		{
			return value;
		}
		return "\"" + value.Replace("\"", "\"\"") + "\"";
	}

	private static void ShellOpen(string path)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = "explorer.exe",
				Arguments = "\"" + path + "\"",
				UseShellExecute = true
			});
		}
		catch
		{
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/ReinstallView.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			ExportHint = target.As<TextBlock>();
			break;
		case 3:
			RowsPanel = target.As<StackPanel>();
			break;
		case 4:
			ExportButton = target.As<Button>();
			ExportButton.Click += OnExportClick;
			break;
		case 5:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefreshClick;
			break;
		case 6:
			SubtitleText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
