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
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using YingLong.Shell.Models;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class NetworkPlusView : UserControl, IComponentConnector
{
	private static readonly (string Label, string Servers)[] Presets = new (string, string)[7]
	{
		(Localization.T("手动填写"), ""),
		(Localization.T("阿里 223.5.5.5"), "223.5.5.5, 223.6.6.6"),
		(Localization.T("腾讯 119.29.29.29"), "119.29.29.29, 119.28.28.28"),
		("114 DNS", "114.114.114.114, 114.114.115.115"),
		("Cloudflare 1.1.1.1", "1.1.1.1, 1.0.0.1"),
		("Google 8.8.8.8", "8.8.8.8, 8.8.4.4"),
		(Localization.T("自动获取（DHCP）"), "")
	};

	private List<NetworkAdapterInfo> _adapters = new List<NetworkAdapterInfo>();

	private bool _suppressPreset;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ScrollViewer PageScroll;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox HostsBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button HostsSaveButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HostsHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleSwitch ProxyToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox ProxyServerBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox ProxyBypassBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock ProxyHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox AdapterBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock AdapterDetail;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox PresetBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox DnsBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button DnsApplyButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock DnsHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SubtitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	private NetworkAdapterInfo? SelectedAdapter
	{
		get
		{
			if (AdapterBox.SelectedIndex < 0 || AdapterBox.SelectedIndex >= _adapters.Count)
			{
				return null;
			}
			return _adapters[AdapterBox.SelectedIndex];
		}
	}

	public NetworkPlusView()
	{
		InitializeComponent();
		BuildPresets();
		Loaded += async (object _, RoutedEventArgs _) =>
		{
			await ReloadAsync();
		};
	}

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	private void BuildPresets()
	{
		_suppressPreset = true;
		PresetBox.Items.Clear();
		(string, string)[] presets = Presets;
		for (int i = 0; i < presets.Length; i++)
		{
			string item = presets[i].Item1;
			PresetBox.Items.Add(item);
		}
		PresetBox.SelectedIndex = 0;
		_suppressPreset = false;
	}

	private async Task ReloadAsync()
	{
		SubtitleText.Text = Localization.T("正在读取…");
		(NativeResult, List<NetworkAdapterInfo>) tuple = await NetworkPlusService.LoadAdaptersAsync();
		NativeResult item = tuple.Item1;
		List<NetworkAdapterInfo> item2 = tuple.Item2;
		_adapters = item2;
		_suppressPreset = true;
		AdapterBox.Items.Clear();
		foreach (NetworkAdapterInfo adapter in _adapters)
		{
			AdapterBox.Items.Add(adapter.Display);
		}
		if (_adapters.Count > 0)
		{
			AdapterBox.SelectedIndex = 0;
		}
		_suppressPreset = false;
		UpdateAdapterDetail();
		SubtitleText.Text = (item.IsOk ? Localization.Fmt("共 {0} 块网卡 · 读完 {1}", _adapters.Count, DateTime.Now.ToString("HH:mm:ss")) : item.Message);
		var (nativeResult, text) = await NetworkPlusService.LoadHostsAsync();
		HostsBox.Text = text;
		HostsHint.Text = (nativeResult.IsOk ? string.Empty : nativeResult.Message);
		var (nativeResult2, isOn, text2, text3) = await NetworkPlusService.LoadProxyAsync();
		if (nativeResult2.IsOk)
		{
			ProxyToggle.IsOn = isOn;
			ProxyServerBox.Text = text2;
			ProxyBypassBox.Text = text3;
		}
		else
		{
			ProxyHint.Text = nativeResult2.Message;
		}
	}

	private void UpdateAdapterDetail()
	{
		NetworkAdapterInfo selectedAdapter = SelectedAdapter;
		if (selectedAdapter == null)
		{
			AdapterDetail.Text = ((_adapters.Count == 0) ? Localization.T("没有找到网卡") : Localization.T("先选一块网卡"));
			DnsApplyButton.IsEnabled = false;
			return;
		}
		AdapterDetail.Text = selectedAdapter.DetailText;
		DnsApplyButton.IsEnabled = true;
		DnsBox.Text = selectedAdapter.DnsText;
		_suppressPreset = true;
		string dnsText = selectedAdapter.DnsText;
		int num = -1;
		for (int i = 1; i < Presets.Length - 1; i++)
		{
			if (Presets[i].Servers == dnsText)
			{
				num = i;
				break;
			}
		}
		PresetBox.SelectedIndex = (selectedAdapter.DnsAuto ? (Presets.Length - 1) : ((num >= 0) ? num : 0));
		_suppressPreset = false;
	}

	private void OnAdapterChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_suppressPreset)
		{
			UpdateAdapterDetail();
		}
	}

	private void OnPresetChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_suppressPreset && PresetBox.SelectedIndex > 0)
		{
			string item = Presets[PresetBox.SelectedIndex].Servers;
			DnsBox.Text = item;
		}
	}

	private async void OnApplyDnsClick(object sender, RoutedEventArgs e)
	{
		NetworkAdapterInfo selectedAdapter = SelectedAdapter;
		if (selectedAdapter == null)
		{
			return;
		}
		string text = DnsBox.Text?.Trim() ?? string.Empty;
		bool flag = PresetBox.SelectedIndex == Presets.Length - 1;
		DnsApplyButton.IsEnabled = false;
		DnsHint.Text = (flag ? Localization.T("正在改回自动获取…") : Localization.Fmt("正在把 DNS 改成 {0}…", text));
		try
		{
			NativeResult nativeResult = await NetworkPlusService.ApplyDnsAsync(selectedAdapter.Alias, flag ? string.Empty : text);
			DnsHint.Text = nativeResult.Message;
			if (nativeResult.IsOk)
			{
				await ReloadAsync();
			}
		}
		finally
		{
			DnsApplyButton.IsEnabled = true;
		}
	}

	private async void OnSaveProxyClick(object sender, RoutedEventArgs e)
	{
		ProxyHint.Text = Localization.T("正在保存…");
		NativeResult nativeResult = await NetworkPlusService.SaveProxyAsync(ProxyToggle.IsOn, ProxyServerBox.Text?.Trim() ?? string.Empty, ProxyBypassBox.Text?.Trim() ?? string.Empty);
		ProxyHint.Text = nativeResult.Message;
	}

	private async void OnSaveHostsClick(object sender, RoutedEventArgs e)
	{
		if (!(await ConfirmDialog.AskAsync(XamlRoot, Localization.T("保存 hosts"), Localization.T("会用编辑框里的内容覆盖系统 hosts 文件，改动立即生效（DNS 缓存也会刷新）。"), revertible: true, Localization.T("上一版内容已备份为 hosts.yinglong.bak"))))
		{
			return;
		}
		HostsSaveButton.IsEnabled = false;
		HostsHint.Text = Localization.T("正在保存…");
		try
		{
			NativeResult nativeResult = await NetworkPlusService.SaveHostsAsync(HostsBox.Text ?? string.Empty);
			HostsHint.Text = nativeResult.Message;
		}
		finally
		{
			HostsSaveButton.IsEnabled = true;
		}
	}

	private void OnOpenHostsFolderClick(object sender, RoutedEventArgs e)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "drivers", "etc", "hosts");
			Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + text + "\"")
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			HostsHint.Text = Localization.Fmt("打不开文件夹：{0}", ex.Message);
		}
	}

	private async void OnReloadClick(object sender, RoutedEventArgs e)
	{
		await ReloadAsync();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/NetworkPlusView.xaml");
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
			PageScroll = target.As<ScrollViewer>();
			break;
		case 3:
			HostsBox = target.As<TextBox>();
			break;
		case 4:
			HostsSaveButton = target.As<Button>();
			HostsSaveButton.Click += OnSaveHostsClick;
			break;
		case 5:
			target.As<Button>().Click += OnOpenHostsFolderClick;
			break;
		case 6:
			HostsHint = target.As<TextBlock>();
			break;
		case 7:
			ProxyToggle = target.As<ToggleSwitch>();
			break;
		case 8:
			ProxyServerBox = target.As<TextBox>();
			break;
		case 9:
			ProxyBypassBox = target.As<TextBox>();
			break;
		case 10:
			target.As<Button>().Click += OnSaveProxyClick;
			break;
		case 11:
			ProxyHint = target.As<TextBlock>();
			break;
		case 12:
			AdapterBox = target.As<ComboBox>();
			AdapterBox.SelectionChanged += OnAdapterChanged;
			break;
		case 13:
			AdapterDetail = target.As<TextBlock>();
			break;
		case 14:
			PresetBox = target.As<ComboBox>();
			PresetBox.SelectionChanged += OnPresetChanged;
			break;
		case 15:
			DnsBox = target.As<TextBox>();
			break;
		case 16:
			DnsApplyButton = target.As<Button>();
			DnsApplyButton.Click += OnApplyDnsClick;
			break;
		case 17:
			DnsHint = target.As<TextBlock>();
			break;
		case 18:
			target.As<Button>().Click += OnReloadClick;
			break;
		case 19:
			TitleText = target.As<TextBlock>();
			break;
		case 20:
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
