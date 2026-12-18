using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.Win32;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class BatteryView : UserControl, IComponentConnector
{
	private BatterySnapshot? _snapshot;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button ReportButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock ReportHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel RowsPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ProgressBar HealthBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HealthText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HealthStateText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SubtitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	public BatteryView()
	{
		InitializeComponent();
		Loaded += (object _, RoutedEventArgs _) =>
		{
			Refresh();
		};
	}

	private void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		Refresh();
	}

	private void Refresh()
	{
		_snapshot = NativeCore.TryGetBattery();
		BatterySnapshot snapshot = _snapshot;
		if ((object)snapshot == null)
		{
			HealthText.Text = "—";
			HealthStateText.Text = string.Empty;
			HealthBar.Value = 0.0;
			SubtitleText.Text = "读不到电池信息";
			ReportButton.IsEnabled = false;
			FillRows(Array.Empty<(string, string)>());
			return;
		}
		if (!snapshot.Present)
		{
			HealthText.Text = "—";
			HealthStateText.Text = string.Empty;
			HealthBar.Value = 0.0;
			SubtitleText.Text = "没有检测到电池";
			ReportButton.IsEnabled = false;
			FillRows(Array.Empty<(string, string)>());
			return;
		}
		ReportButton.IsEnabled = true;
		int health = snapshot.Health;
		HealthText.Text = ((health >= 0) ? $"{health}%" : "—");
		HealthBar.Value = ((health >= 0) ? Math.Clamp(health, 0, 100) : 0);
		TextBlock healthStateText = HealthStateText;
		string text;
		if (health >= 60)
		{
			text = ((health < 90) ? "电池已有一定衰减" : "电池状态良好");
		}
		else
		{
			text = ((health < 0) ? string.Empty : "电池衰减明显，建议更换");
		}
		healthStateText.Text = text;
		string text2 = Localization.T(snapshot.AcOnline ? "交流电供电" : "电池供电");
		SubtitleText.Text = $"{text2} · {DateTime.Now:HH:mm:ss}";
		List<(string, string)> list = new List<(string, string)>();
		list.Add(("设计容量", Wh(snapshot.DesignedMwh)));
		list.Add(("满充容量", Wh(snapshot.FullMwh)));
		list.Add(("当前电量", $"{snapshot.Percent}%"));
		list.Add(("剩余电量", Wh(snapshot.RemainMwh)));
		list.Add(("循环次数", $"{snapshot.CycleCount}"));
		list.Add(("供电状态", snapshot.Charging ? Localization.Fmt("{0} · {1}", text2, Localization.T("正在充电")) : text2));
		List<(string, string)> rows = list;
		FillRows(rows);
	}

	private static string Wh(uint mwh)
	{
		if (mwh != 0)
		{
			return $"{(double)mwh / 1000.0:0.0} Wh";
		}
		return "—";
	}

	private void FillRows(IReadOnlyList<(string Label, string Value)> rows)
	{
		RowsPanel.Children.Clear();
		foreach (var row in rows)
		{
			string item = row.Label;
			string item2 = row.Value;
			Grid grid = new Grid
			{
				ColumnSpacing = 14.0
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(150.0)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.Children.Add(new TextBlock
			{
				Text = item,
				FontSize = 12.5,
				Opacity = 0.72,
				VerticalAlignment = VerticalAlignment.Center
			});
			TextBlock textBlock = new TextBlock
			{
				Text = item2,
				TextWrapping = TextWrapping.Wrap,
				IsTextSelectionEnabled = true
			};
			Grid.SetColumn(textBlock, 1);
			grid.Children.Add(textBlock);
			RowsPanel.Children.Add(grid);
		}
	}

	private async void OnReportClick(object sender, RoutedEventArgs e)
	{
		ReportButton.IsEnabled = false;
		ReportHint.Text = "正在生成电池报告…";
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YingLongToolbox");
		Directory.CreateDirectory(text);
		string target = Path.Combine(text, "battery-report.html");
		try
		{
			if (!(await Task.Run(() => RunPowercfg(target))) || !File.Exists(target))
			{
				ReportHint.Text = "报告生成失败";
			}
			else if (HasDefaultBrowser())
			{
				ReportHint.Text = "报告已生成，正在打开…";
				Process.Start(new ProcessStartInfo
				{
					FileName = target,
					UseShellExecute = true
				});
			}
			else
			{
				ReportHint.Text = "报告已生成，已在文件夹中选中（系统没设默认浏览器）";
				Process.Start(new ProcessStartInfo
				{
					FileName = "explorer.exe",
					Arguments = "/select,\"" + target + "\"",
					UseShellExecute = true
				});
			}
		}
		catch (Exception ex)
		{
			ReportHint.Text = ex.Message ?? "";
		}
		finally
		{
			ReportButton.IsEnabled = true;
		}
	}

	private static bool HasDefaultBrowser()
	{
		try
		{
			return Registry.GetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\Shell\\Associations\\UrlAssociations\\http\\UserChoice", "ProgId", null) is string text && text.Length > 0;
		}
		catch
		{
			return false;
		}
	}

	private static bool RunPowercfg(string target)
	{
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = "powercfg.exe",
				Arguments = "/batteryreport /output \"" + target + "\" /duration 14",
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			});
			if (process == null)
			{
				return false;
			}
			process.WaitForExit(15000);
			return process.HasExited && process.ExitCode == 0;
		}
		catch
		{
			return false;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/BatteryView.xaml");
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
			ReportButton = target.As<Button>();
			ReportButton.Click += OnReportClick;
			break;
		case 3:
			ReportHint = target.As<TextBlock>();
			break;
		case 4:
			RowsPanel = target.As<StackPanel>();
			break;
		case 5:
			HealthBar = target.As<ProgressBar>();
			break;
		case 6:
			HealthText = target.As<TextBlock>();
			break;
		case 7:
			HealthStateText = target.As<TextBlock>();
			break;
		case 8:
			target.As<Button>().Click += OnRefreshClick;
			break;
		case 9:
			TitleText = target.As<TextBlock>();
			break;
		case 10:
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
