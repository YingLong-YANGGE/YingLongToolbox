using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class NetDoctorView : UserControl, IComponentConnector
{
	private sealed record NetReport(int Step, string Adapter, string Ip, string Gateway, int GatewayOk, int DnsOk, int DnsMs, int NetOk, int ProxyOn, string ProxyServer, int Hosts);

	private bool _running;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel PortPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button PortRefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock PortSubtitle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button FlushButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button SettingsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock ActionHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel StepsPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HeadlineText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock DetailText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button CheckButton;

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

	public NetDoctorView()
	{
		InitializeComponent();
		SubtitleText.Text = Localization.T("一句话说清网卡在哪一步，按下面的按钮就能处理");
		CheckButton.Content = Localization.T("开始检查");
		FlushButton.Content = Localization.T("刷新 DNS 缓存");
		SettingsButton.Content = Localization.T("打开网络设置");
		HeadlineText.Text = Localization.T("点右上角“开始检查”");
		DetailText.Text = Localization.T("检查会依次看网卡、路由器、域名解析和外网，几秒钟就好。");
		BuildSteps(null);
		BuildPorts();
	}

	private void BuildPorts()
	{
		IReadOnlyList<PortEntry> readOnlyList = PortScan.Listeners();
		PortPanel.Children.Clear();
		PortSubtitle.Text = ((readOnlyList.Count == 0) ? Localization.T("没有正在监听的端口") : Localization.Fmt("本机正在监听 {0} 个 TCP 端口，占着不放的可以直接结束", readOnlyList.Count));
		foreach (PortEntry item2 in (from e in readOnlyList
			orderby e.CanStop descending, e.Port
			select e).Take(8))
		{
			Grid grid = new Grid
			{
				ColumnSpacing = 12.0
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			string text = Localization.Fmt("{0} · {1}（PID {2}）", item2.Port, item2.ProcessName, item2.Pid);
			if (!item2.CanStop)
			{
				text = text + " · " + Localization.T("系统进程，不在这里动");
			}
			TextBlock item = new TextBlock
			{
				Text = text,
				FontSize = 12.5,
				VerticalAlignment = VerticalAlignment.Center,
				TextWrapping = TextWrapping.Wrap
			};
			grid.Children.Add(item);
			if (item2.CanStop)
			{
				Button button = new Button
				{
					Content = Localization.T("结束"),
					Style = (Style)Application.Current.Resources["BtnSecondary"],
					Tag = item2,
					FontSize = 11.5,
					MinHeight = 28.0,
					Padding = new Thickness(14.0, 2.0, 14.0, 2.0),
					VerticalAlignment = VerticalAlignment.Center
				};
				button.Click += OnStopPortClick;
				Grid.SetColumn(button, 1);
				grid.Children.Add(button);
			}
			PortPanel.Children.Add(grid);
		}
		if (readOnlyList.Count > 8)
		{
			PortPanel.Children.Add(new TextBlock
			{
				Text = Localization.Fmt("另外 {0} 个端口未列出", readOnlyList.Count - 8),
				FontSize = 11.5,
				Opacity = 0.7
			});
		}
	}

	private void OnPortRefreshClick(object sender, RoutedEventArgs e)
	{
		BuildPorts();
		ActionHint.Text = Localization.T("端口已刷新");
		ClearHintLater();
	}

	private async void OnStopPortClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: var tag } button))
		{
			return;
		}
		PortEntry entry = tag as PortEntry;
		if ((object)entry != null)
		{
			button.IsEnabled = false;
			string text = await Task.Run(() => PortScan.TryStop(entry));
			ActionHint.Text = text ?? Localization.Fmt("已结束 {0}（PID {1}）", entry.ProcessName, entry.Pid);
			BuildPorts();
			await ClearHintLater();
		}
	}

	private async Task ClearHintLater()
	{
		await Task.Delay(2500);
		ActionHint.Text = string.Empty;
	}

	private void BuildSteps(NetReport? report)
	{
		StepsPanel.Children.Clear();
		StepsPanel.Children.Add(CreateStep("1", "网卡", DescribeAdapter(report)));
		StepsPanel.Children.Add(CreateStep("2", "路由器", DescribeGateway(report)));
		StepsPanel.Children.Add(CreateStep("3", "域名解析", DescribeDns(report)));
		StepsPanel.Children.Add(CreateStep("4", "外网", DescribeInternet(report)));
	}

	private string DescribeAdapter(NetReport? report)
	{
		if ((object)report == null)
		{
			return Localization.T("未检查");
		}
		if (!string.IsNullOrEmpty(report.Adapter))
		{
			return report.Adapter + " · " + report.Ip;
		}
		return Localization.T("没连上任何网络");
	}

	private string DescribeGateway(NetReport? report)
	{
		if ((object)report == null)
		{
			return Localization.T("未检查");
		}
		return report.GatewayOk switch
		{
			1 => Localization.Fmt("{0} 通", report.Gateway), 
			0 => Localization.Fmt("{0} 不通", string.IsNullOrEmpty(report.Gateway) ? "路由器" : report.Gateway), 
			_ => Localization.T("未检查"), 
		};
	}

	private string DescribeDns(NetReport? report)
	{
		if ((object)report == null)
		{
			return Localization.T("未检查");
		}
		return report.DnsOk switch
		{
			1 => Localization.Fmt("正常（{0} 毫秒）", Math.Max(report.DnsMs, 1)), 
			0 => Localization.T("解析失败"), 
			_ => Localization.T("未检查"), 
		};
	}

	private string DescribeInternet(NetReport? report)
	{
		if ((object)report == null)
		{
			return Localization.T("未检查");
		}
		return report.NetOk switch
		{
			1 => Localization.T("能连出去"), 
			0 => Localization.T("连不上"), 
			_ => Localization.T("未检查"), 
		};
	}

	private FrameworkElement CreateStep(string index, string title, string state)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0,
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(20.0)
				},
				new ColumnDefinition
				{
					Width = new GridLength(96.0)
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				}
			}
		};
		TextBlock item = new TextBlock
		{
			Text = index,
			FontSize = 11.5,
			Opacity = 0.6,
			VerticalAlignment = VerticalAlignment.Center
		};
		grid.Children.Add(item);
		TextBlock textBlock = new TextBlock
		{
			Text = Localization.T(title),
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(textBlock, 1);
		grid.Children.Add(textBlock);
		TextBlock textBlock2 = new TextBlock
		{
			Text = state,
			FontSize = 12.5,
			TextWrapping = TextWrapping.Wrap,
			VerticalAlignment = VerticalAlignment.Center,
			Opacity = 0.72
		};
		Grid.SetColumn(textBlock2, 2);
		grid.Children.Add(textBlock2);
		return grid;
	}

	private async void OnCheckClick(object sender, RoutedEventArgs e)
	{
		if (_running)
		{
			return;
		}
		_running = true;
		CheckButton.IsEnabled = false;
		CheckButton.Content = Localization.T("正在检查…");
		HeadlineText.Text = Localization.T("正在检查…");
		DetailText.Text = Localization.T("依次看网卡、路由器、域名解析和外网。");
		ActionHint.Text = string.Empty;
		var (nativeResult, json) = await Task.Run(() => NativeCore.RunNetworkCheck());
		CheckButton.IsEnabled = true;
		CheckButton.Content = Localization.T("重新检查");
		_running = false;
		if (!nativeResult.IsOk)
		{
			HeadlineText.Text = Localization.T("检查没跑起来");
			DetailText.Text = Localization.T("请稍后再点一次检查。");
			return;
		}
		NetReport report = null;
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			JsonElement rootElement = jsonDocument.RootElement;
			report = new NetReport(rootElement.GetProperty("step").GetInt32(), rootElement.GetProperty("adapter").GetString() ?? string.Empty, rootElement.GetProperty("ip").GetString() ?? string.Empty, rootElement.GetProperty("gateway").GetString() ?? string.Empty, rootElement.GetProperty("gwOk").GetInt32(), rootElement.GetProperty("dnsOk").GetInt32(), rootElement.GetProperty("dnsMs").GetInt32(), rootElement.GetProperty("netOk").GetInt32(), rootElement.GetProperty("proxyOn").GetInt32(), rootElement.GetProperty("proxyServer").GetString() ?? string.Empty, rootElement.GetProperty("hosts").GetInt32());
		}
		catch (Exception)
		{
			HeadlineText.Text = Localization.T("检查结果读不出来");
			DetailText.Text = Localization.T("请稍后再点一次检查。");
			return;
		}
		BuildSteps(report);
		ShowConclusion(report);
	}

	private void ShowConclusion(NetReport report)
	{
		var (text, text2) = report.Step switch
		{
			1 => ("电脑没连上网络", "先看 Wi-Fi 连没连、网线插没插。笔记本右下角没信号就先把飞行模式关掉，再连一次。"), 
			2 => ("连上路由器了，但出不了门", "把路由器（或者光猫）断电十秒再开，等两分钟再试。家里其他设备也上不去，多半是宽带的问题。"), 
			3 => ("网址解析不了，这是最常见的毛病", "点下面的“刷新 DNS 缓存”，多半就好了。还不行就重启一次路由器。"), 
			4 => ("域名能解析，数据却出不去", "如果开着代理、加速器或者 VPN，先关掉再试。公司或学校的网络也可能拦了外网。"), 
			_ => ("网络一切正常", "如果只有某个网站打不开，那是那个网站自己的问题，跟你的网没关系。"), 
		};
		HeadlineText.Text = Localization.T(text);
		List<string> list = new List<string> { Localization.T(text2) };
		if (report.ProxyOn != 0)
		{
			list.Add(Localization.Fmt("注意：系统里还开着代理（{0}），不用的时候建议关掉。", string.IsNullOrEmpty(report.ProxyServer) ? "已启用" : report.ProxyServer));
		}
		if (report.Hosts > 0)
		{
			list.Add(Localization.Fmt("另外 hosts 文件里有 {0} 条记录，个别网站上不去可能跟它有关。", report.Hosts));
		}
		DetailText.Text = string.Join("\n", list);
	}

	private async void OnFlushClick(object sender, RoutedEventArgs e)
	{
		ActionHint.Text = Localization.T("正在刷新…");
		NativeResult nativeResult = await Task.Run(() => ServiceLink.Execute("flush-dns"));
		ActionHint.Text = (((object)nativeResult == null) ? Localization.T("没能刷新") : Localization.T(nativeResult.IsOk ? "已刷新 DNS 缓存" : "刷新失败"));
		await Task.Delay(2000);
		ActionHint.Text = string.Empty;
	}

	private void OnSettingsClick(object sender, RoutedEventArgs e)
	{
		NativeCore.OpenSettingsPage("network");
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/NetDoctorView.xaml");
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
			PortPanel = target.As<StackPanel>();
			break;
		case 3:
			PortRefreshButton = target.As<Button>();
			PortRefreshButton.Click += OnPortRefreshClick;
			break;
		case 4:
			PortSubtitle = target.As<TextBlock>();
			break;
		case 5:
			FlushButton = target.As<Button>();
			FlushButton.Click += OnFlushClick;
			break;
		case 6:
			SettingsButton = target.As<Button>();
			SettingsButton.Click += OnSettingsClick;
			break;
		case 7:
			ActionHint = target.As<TextBlock>();
			break;
		case 8:
			StepsPanel = target.As<StackPanel>();
			break;
		case 9:
			HeadlineText = target.As<TextBlock>();
			break;
		case 10:
			DetailText = target.As<TextBlock>();
			break;
		case 11:
			CheckButton = target.As<Button>();
			CheckButton.Click += OnCheckClick;
			break;
		case 12:
			TitleText = target.As<TextBlock>();
			break;
		case 13:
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
