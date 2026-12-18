using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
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
public sealed class DiagView : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private interface IDiagView_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IDiagView_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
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
	private class DiagView_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDiagView_Bindings
	{
		private DiagEvent dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private TextBlock obj4;

		private TextBlock obj5;

		private TextBlock obj6;

		private TextBlock obj7;

		private TextBlock obj8;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = new WeakReference(target.As<Border>());
				break;
			case 4:
				obj4 = target.As<TextBlock>();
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
			case 8:
				obj8 = target.As<TextBlock>();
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
			Update_(item.As<DiagEvent>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DiagEvent>();
				return true;
			}
			return false;
		}

		private void Update_(DiagEvent obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_ShortMessage(obj.ShortMessage, phase);
				Update_Level(obj.Level, phase);
				Update_Channel(obj.Channel, phase);
				Update_TimeText(obj.TimeText, phase);
				Update_SourceText(obj.SourceText, phase);
			}
		}

		private void Update_ShortMessage(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj4, obj, null);
			}
		}

		private void Update_Level(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj5, obj, null);
			}
		}

		private void Update_Channel(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj6, obj, null);
			}
		}

		private void Update_TimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
			}
		}

		private void Update_SourceText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj, null);
			}
		}
	}

	private List<DiagEvent> _all = new List<DiagEvent>();

	private CrashSummary _summary = new CrashSummary(0, string.Empty, 0);

	private bool _loading;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ScrollViewer ListScroll;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ItemsRepeater ItemRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock EmptyHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox ChannelBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock CrashText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ProgressRing BusyRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SubtitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private IDiagView_Bindings Bindings;

	public DiagView()
	{
		InitializeComponent();
		BuildChannels();
		Loaded += async (object _, RoutedEventArgs _) =>
		{
			await LoadAsync();
		};
	}

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	private void BuildChannels()
	{
		ChannelBox.Items.Clear();
		foreach (string item in new string[3] { "全部", "仅系统", "仅应用" }.Select(Localization.T))
		{
			ChannelBox.Items.Add(item);
		}
		ChannelBox.SelectedIndex = 0;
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
		StatusText.Text = string.Empty;
		try
		{
			(List<DiagEvent>, CrashSummary, string) tuple = await DiagService.LoadAsync();
			List<DiagEvent> item = tuple.Item1;
			CrashSummary item2 = tuple.Item2;
			string item3 = tuple.Item3;
			_all = item;
			_summary = item2;
			CrashText.Text = item2.Text;
			StatusText.Text = item3;
			ApplyChannel();
		}
		finally
		{
			_loading = false;
			BusyRing.IsActive = false;
			BusyRing.Visibility = Visibility.Collapsed;
			RefreshButton.IsEnabled = true;
		}
	}

	private void ApplyChannel()
	{
		int channel = ChannelBox.SelectedIndex;
		List<DiagEvent> list = _all.Where((DiagEvent item) => channel switch
		{
			1 => item.Channel == "System", 
			2 => item.Channel == "Application", 
			_ => true, 
		}).ToList();
		ItemRepeater.ItemsSource = list;
		EmptyHint.Visibility = ((list.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		SubtitleText.Text = Localization.Fmt("最近 {0} 条严重 / 错误记录 · 读完 {1}", _all.Count, DateTime.Now.ToString("HH:mm:ss"));
		ListScroll.ChangeView(null, 0.0, null, disableAnimation: true);
	}

	private void OnChannelChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_all.Count > 0)
		{
			ApplyChannel();
		}
	}

	private async void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		await LoadAsync();
	}

	private async void OnExportClick(object sender, RoutedEventArgs e)
	{
		StatusText.Text = Localization.T("正在导出…");
		string text = await DiagService.ExportAsync(_all, _summary);
		StatusText.Text = ((text == null) ? Localization.T("导出失败，桌面可能没有写权限") : Localization.Fmt("已导出到 {0}", text));
	}

	private void OnOpenEventViewerClick(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo("eventvwr.msc")
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			StatusText.Text = Localization.Fmt("打不开事件查看器：{0}", ex.Message);
		}
	}

	private void OnOpenDumpClick(object sender, RoutedEventArgs e)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Minidump");
			if (Directory.Exists(text))
			{
				Process.Start(new ProcessStartInfo("explorer.exe", text)
				{
					UseShellExecute = true
				});
			}
			else
			{
				StatusText.Text = Localization.T("这台机器没有 Minidump 文件夹（没蓝屏过，或转储已关）");
			}
		}
		catch (Exception ex)
		{
			StatusText.Text = Localization.Fmt("打不开转储文件夹：{0}", ex.Message);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/DiagView.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 9:
			ListScroll = target.As<ScrollViewer>();
			break;
		case 10:
			StatusText = target.As<TextBlock>();
			break;
		case 11:
			target.As<Button>().Click += OnExportClick;
			break;
		case 12:
			target.As<Button>().Click += OnOpenEventViewerClick;
			break;
		case 13:
			target.As<Button>().Click += OnOpenDumpClick;
			break;
		case 14:
			ItemRepeater = target.As<ItemsRepeater>();
			break;
		case 15:
			EmptyHint = target.As<TextBlock>();
			break;
		case 16:
			ChannelBox = target.As<ComboBox>();
			ChannelBox.SelectionChanged += OnChannelChanged;
			break;
		case 17:
			CrashText = target.As<TextBlock>();
			break;
		case 18:
			BusyRing = target.As<ProgressRing>();
			break;
		case 19:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefreshClick;
			break;
		case 20:
			TitleText = target.As<TextBlock>();
			break;
		case 21:
			SubtitleText = target.As<TextBlock>();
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
			DiagView_obj3_Bindings diagView_obj3_Bindings = new DiagView_obj3_Bindings();
			result = diagView_obj3_Bindings;
			diagView_obj3_Bindings.SetDataRoot(border.DataContext);
			border.DataContextChanged += diagView_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, diagView_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, diagView_obj3_Bindings);
		}
		return result;
	}
}
