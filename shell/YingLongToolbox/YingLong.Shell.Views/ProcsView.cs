using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
public sealed class ProcsView : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private interface IProcsView_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IProcsView_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_RestorePointView_RestorePointView_obj3_BindingsWinRTTypeDetails))]
	private class ProcsView_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IProcsView_Bindings
	{
		private ProcessEntry dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private Button obj4;

		private Border obj5;

		private TextBlock obj6;

		private TextBlock obj7;

		private TextBlock obj8;

		private TextBlock obj9;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = new WeakReference(target.As<Border>());
				break;
			case 4:
				obj4 = target.As<Button>();
				break;
			case 5:
				obj5 = target.As<Border>();
				break;
			case 6:
				obj6 = target.As<TextBlock>();
				break;
			case 7:
				obj7 = target.As<TextBlock>();
				break;
			case 8:
				obj8 = target.As<TextBlock>();
				break;
			case 9:
				obj9 = target.As<TextBlock>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void DataContextChangedHandler(FrameworkElement sender, DataContextChangedEventArgs args)
		{
			if (SetDataRoot(args.NewValue))
			{
				Update();
			}
		}

		public bool ProcessBinding(uint phase)
		{
			throw new NotImplementedException();
		}

		public int ProcessBindings(ContainerContentChangingEventArgs args)
		{
			int nextPhase = -1;
			ProcessBindings(args.Item, args.ItemIndex, (int)args.Phase, out nextPhase);
			return nextPhase;
		}

		public void ResetTemplate()
		{
			Recycle();
		}

		public void ProcessBindings(object item, int itemIndex, int phase, out int nextPhase)
		{
			nextPhase = -1;
			if (phase == 0)
			{
				nextPhase = -1;
				SetDataRoot(item);
				if (!removedDataContextHandler)
				{
					removedDataContextHandler = true;
					Border border = obj3.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<ProcessEntry>(), 1 << phase);
		}

		public void Recycle()
		{
		}

		public void Initialize()
		{
			if (!initialized)
			{
				Update();
			}
		}

		public void Update()
		{
			Update_(dataRoot, int.MinValue);
			initialized = true;
		}

		public void StopTracking()
		{
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<ProcessEntry>();
				return true;
			}
			return false;
		}

		private void Update_(ProcessEntry obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_KillText(obj.KillText, phase);
				Update_ListenVisibility(obj.ListenVisibility, phase);
				Update_MetaText(obj.MetaText, phase);
				Update_PortsText(obj.PortsText, phase);
				Update_Name(obj.Name, phase);
				Update_Subtitle(obj.Subtitle, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj4, obj, null);
			}
		}

		private void Update_KillText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj4, obj, null);
			}
		}

		private void Update_ListenVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, obj);
			}
		}

		private void Update_MetaText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj6, obj, null);
			}
		}

		private void Update_PortsText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj, null);
			}
		}

		private void Update_Subtitle(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
			}
		}
	}

	private static readonly HashSet<string> Guarded = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "System", "Idle", "Registry", "smss.exe", "csrss.exe", "wininit.exe", "winlogon.exe", "services.exe", "lsass.exe", "fontdrvhost.exe" };

	private static readonly string[] Scopes = new string[3] { "全部", "有窗口", "占端口" };

	private List<ProcessEntry> _all = new List<ProcessEntry>();

	private int _scope;

	private bool _loading;

	private bool _killing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HintText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ItemsRepeater ItemRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock EmptyHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox SearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox ScopeBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock CountText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private IProcsView_Bindings Bindings;

	public ProcsView()
	{
		InitializeComponent();
		ApplyLanguage();
		Loaded += async (object _, RoutedEventArgs _) =>
		{
			BuildScopeOptions();
			await LoadAsync();
		};
	}

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	private void ApplyLanguage()
	{
		TitleText.Text = Localization.T("进程与连接");
		RefreshButton.Content = Localization.T("刷新");
		SearchBox.PlaceholderText = Localization.T("搜进程名、窗口标题、端口号或 PID");
		EmptyHint.Text = Localization.T("没有匹配的进程");
		HintText.Text = Localization.T("结束是让这个程序这次退出，不会挡住它下次自启；没保存的东西会一起消失，动手前先看一眼副标题是不是那个窗口。");
	}

	private void BuildScopeOptions()
	{
		if ((object)ScopeBox != null)
		{
			string[] itemsSource = Scopes.Select(Localization.T).ToArray();
			ScopeBox.ItemsSource = itemsSource;
			ScopeBox.SelectedIndex = _scope;
		}
	}

	public async Task LoadAsync(bool keepStatus = false)
	{
		if (_loading)
		{
			return;
		}
		_loading = true;
		try
		{
			if (!keepStatus)
			{
				StatusText.Text = string.Empty;
			}
			(NativeResult, List<ProcessEntry>) tuple = await Task.Run((Func<(NativeResult, List<ProcessEntry>)>)NativeCore.ReadProcesses);
			NativeResult item = tuple.Item1;
			List<ProcessEntry> item2 = tuple.Item2;
			_all = item2;
			if (!item.IsOk)
			{
				StatusText.Text = item.Message;
			}
			ApplyFilter();
		}
		finally
		{
			_loading = false;
		}
	}

	private void ApplyFilter()
	{
		if ((object)ItemRepeater != null && (object)CountText != null && (object)EmptyHint != null)
		{
			string keyword = SearchBox?.Text?.Trim() ?? string.Empty;
			List<ProcessEntry> list = (from item in _all
				where _scope switch
				{
					1 => item.HasWindow, 
					2 => item.Listens, 
					_ => true, 
				}
				where keyword.Length == 0 || item.Matches(keyword)
				orderby item.Listens descending, item.MemoryBytes descending
				select item).ToList();
			ItemRepeater.ItemsSource = list;
			CountText.Text = Localization.Fmt("共 {0} 个，其中 {1} 个有窗口、{2} 个占着端口", list.Count, Enumerable.Count(list, (ProcessEntry item) => item.HasWindow), Enumerable.Count(list, (ProcessEntry item) => item.Listens));
			EmptyHint.Visibility = ((list.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void OnSearchChanged(object sender, TextChangedEventArgs e)
	{
		ApplyFilter();
	}

	private void OnScopeChanged(object sender, SelectionChangedEventArgs e)
	{
		int? num = ScopeBox?.SelectedIndex;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault >= 0)
			{
				_scope = valueOrDefault;
				ApplyFilter();
			}
		}
	}

	private async void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		await LoadAsync();
	}

	private async void OnKillClick(object sender, RoutedEventArgs e)
	{
		if (_killing || !(sender is FrameworkElement frameworkElement))
		{
			return;
		}
		ProcessEntry entry = (frameworkElement.Tag as ProcessEntry) ?? (frameworkElement.DataContext as ProcessEntry);
		if (entry == null)
		{
			return;
		}
		if (Guarded.Contains(entry.Name))
		{
			StatusText.Text = Localization.T("这是系统进程，应龙不提供结束");
			return;
		}
		_killing = true;
		try
		{
			if (await ConfirmDialog.AskAsync(XamlRoot, entry.Name, Localization.Fmt("结束「{0}」会让它立刻退出，没保存的内容会丢。", entry.Subtitle), revertible: false, string.Empty))
			{
				NativeResult nativeResult = await RunAsync($"kill-process:{entry.Pid}");
				StatusText.Text = (nativeResult.IsOk ? Localization.Fmt("已结束「{0}」", entry.Name) : nativeResult.Message);
				await Task.Delay(250);
				await LoadAsync(keepStatus: true);
			}
		}
		finally
		{
			_killing = false;
		}
	}

	private static async Task<NativeResult> RunAsync(string key)
	{
		try
		{
			return (!NativeCore.IsElevated) ? (await ElevationService.RunElevatedAsync(key)) : (await Task.Run(() => NativeCore.ExecuteExtended(key)));
		}
		catch (DllNotFoundException)
		{
			return NativeResult.Failure("未找到原生内核 YingLong.Core.dll，请确认它与主程序在同一目录");
		}
		catch (Exception ex2)
		{
			return NativeResult.Failure("操作失败：" + ex2.Message);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/ProcsView.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 4:
			target.As<Button>().Click += OnKillClick;
			break;
		case 10:
			StatusText = target.As<TextBlock>();
			break;
		case 11:
			HintText = target.As<TextBlock>();
			break;
		case 12:
			ItemRepeater = target.As<ItemsRepeater>();
			break;
		case 13:
			EmptyHint = target.As<TextBlock>();
			break;
		case 14:
			SearchBox = target.As<TextBox>();
			SearchBox.TextChanged += OnSearchChanged;
			break;
		case 15:
			ScopeBox = target.As<ComboBox>();
			ScopeBox.SelectionChanged += OnScopeChanged;
			break;
		case 16:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefreshClick;
			break;
		case 17:
			TitleText = target.As<TextBlock>();
			break;
		case 18:
			CountText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 3)
		{
			Border border = (Border)target;
			ProcsView_obj3_Bindings procsView_obj3_Bindings = new ProcsView_obj3_Bindings();
			result = procsView_obj3_Bindings;
			procsView_obj3_Bindings.SetDataRoot(border.DataContext);
			border.DataContextChanged += procsView_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, procsView_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, procsView_obj3_Bindings);
		}
		return result;
	}
}
