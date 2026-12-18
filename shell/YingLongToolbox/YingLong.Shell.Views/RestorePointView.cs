using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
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
public sealed class RestorePointView : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private interface IRestorePointView_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IRestorePointView_BindingsScopeConnector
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
	private class RestorePointView_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IRestorePointView_Bindings
	{
		private RestorePointEntry dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private Button obj4;

		private TextBlock obj5;

		private TextBlock obj6;

		private TextBlock obj7;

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
				obj5 = target.As<TextBlock>();
				break;
			case 6:
				obj6 = target.As<TextBlock>();
				break;
			case 7:
				obj7 = target.As<TextBlock>();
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
			Update_(item.As<RestorePointEntry>(), 1 << phase);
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
				dataRoot = newDataRoot.As<RestorePointEntry>();
				return true;
			}
			return false;
		}

		private void Update_(RestorePointEntry obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Description(obj.Description, phase);
				Update_Time(obj.Time, phase);
				Update_Kind(obj.Kind, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj4, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj5, obj, null);
			}
		}

		private void Update_Time(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj6, obj, null);
			}
		}

		private void Update_Kind(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
			}
		}
	}

	private bool _loading;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock ProtectionText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ScrollViewer ListScroll;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ItemsRepeater ItemRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock EmptyHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ProgressRing BusyRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button CreateButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock CountText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private IRestorePointView_Bindings Bindings;

	public RestorePointView()
	{
		InitializeComponent();
		Loaded += async (object _, RoutedEventArgs _) =>
		{
			await LoadAsync();
		};
	}

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	private async Task LoadAsync()
	{
		if (_loading)
		{
			return;
		}
		_loading = true;
		BusyRing.IsActive = true;
		BusyRing.Visibility = Visibility.Visible;
		RefreshButton.IsEnabled = false;
		try
		{
			bool? flag = RestorePointService.IsProtectionEnabled();
			TextBlock protectionText = ProtectionText;
			string text;
			if (flag.HasValue)
			{
				text = ((flag != true) ? Localization.T("系统保护：已关闭，先到「系统保护设置」里打开才能建还原点") : Localization.T("系统保护：已开启（C 盘）"));
			}
			else
			{
				text = Localization.T("系统保护：读不出状态（可能被组策略接管）");
			}
			protectionText.Text = text;
			var (list, text2) = await RestorePointService.ListAsync();
			ItemRepeater.ItemsSource = list;
			EmptyHint.Visibility = ((list.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
			CountText.Text = ((list.Count == 0) ? string.Empty : Localization.Fmt("共 {0} 个还原点 · 最近 {1}", list.Count, list[0].Time));
			StatusText.Text = text2;
			ListScroll.ChangeView(null, 0.0, null, disableAnimation: true);
		}
		finally
		{
			_loading = false;
			BusyRing.IsActive = false;
			BusyRing.Visibility = Visibility.Collapsed;
			RefreshButton.IsEnabled = true;
		}
	}

	private async void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		await LoadAsync();
	}

	private async void OnCreateClick(object sender, RoutedEventArgs e)
	{
		if (!(await ConfirmDialog.AskAsync(XamlRoot, Localization.T("创建还原点"), Localization.T("会在 C 盘建一个系统还原点，可能需要十几秒；24 小时内建过的话系统会拒绝。"), revertible: false)))
		{
			return;
		}
		CreateButton.IsEnabled = false;
		StatusText.Text = Localization.T("正在创建还原点，这一步可能要十几秒…");
		try
		{
			NativeResult nativeResult = await RestorePointService.CreateAsync();
			StatusText.Text = nativeResult.Message;
			if (nativeResult.IsOk)
			{
				await LoadAsync();
			}
		}
		finally
		{
			CreateButton.IsEnabled = true;
		}
	}

	private async void OnDeleteClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: var tag } && tag is RestorePointEntry entry && await ConfirmDialog.AskAsync(XamlRoot, Localization.T("删除还原点"), Localization.Fmt("会删掉「{0}」（{1}），删掉之后不能再恢复到那个时间点。", entry.Description, entry.Time), revertible: false))
		{
			StatusText.Text = Localization.T("正在删除…");
			NativeResult nativeResult = await RestorePointService.DeleteAsync(entry.Sequence);
			StatusText.Text = nativeResult.Message;
			if (nativeResult.IsOk)
			{
				await LoadAsync();
			}
		}
	}

	private void OnOpenRestoreClick(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo("rstrui.exe")
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			StatusText.Text = Localization.Fmt("打不开系统还原：{0}", ex.Message);
		}
	}

	private void OnOpenProtectionClick(object sender, RoutedEventArgs e)
	{
		try
		{
			RestorePointService.OpenProtectionPage();
		}
		catch (Exception ex)
		{
			StatusText.Text = ex.Message;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/RestorePointView.xaml");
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
			target.As<Button>().Click += OnDeleteClick;
			break;
		case 8:
			ProtectionText = target.As<TextBlock>();
			break;
		case 9:
			ListScroll = target.As<ScrollViewer>();
			break;
		case 10:
			StatusText = target.As<TextBlock>();
			break;
		case 11:
			target.As<Button>().Click += OnOpenRestoreClick;
			break;
		case 12:
			target.As<Button>().Click += OnOpenProtectionClick;
			break;
		case 13:
			ItemRepeater = target.As<ItemsRepeater>();
			break;
		case 14:
			EmptyHint = target.As<TextBlock>();
			break;
		case 15:
			BusyRing = target.As<ProgressRing>();
			break;
		case 16:
			CreateButton = target.As<Button>();
			CreateButton.Click += OnCreateClick;
			break;
		case 17:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefreshClick;
			break;
		case 18:
			TitleText = target.As<TextBlock>();
			break;
		case 19:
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
			RestorePointView_obj3_Bindings restorePointView_obj3_Bindings = new RestorePointView_obj3_Bindings();
			result = restorePointView_obj3_Bindings;
			restorePointView_obj3_Bindings.SetDataRoot(border.DataContext);
			border.DataContextChanged += restorePointView_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, restorePointView_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, restorePointView_obj3_Bindings);
		}
		return result;
	}
}
