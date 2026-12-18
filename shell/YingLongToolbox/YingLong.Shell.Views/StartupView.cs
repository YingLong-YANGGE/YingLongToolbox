using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using Windows.ApplicationModel.DataTransfer;
using YingLong.Shell.Models;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class StartupView : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private interface IStartupView_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IStartupView_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Shapes_Path_Data(Path obj, Geometry value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), targetNullValue);
			}
			obj.Data = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_RestorePointView_RestorePointView_obj3_BindingsWinRTTypeDetails))]
	private class StartupView_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IStartupView_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
		[DebuggerNonUserCode]
		private class StartupView_obj3_BindingsTracking
		{
			private WeakReference<StartupView_obj3_Bindings> weakRefToBindingObj;

			public StartupView_obj3_BindingsTracking(StartupView_obj3_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<StartupView_obj3_Bindings>(obj);
			}

			public StartupView_obj3_Bindings TryGetBindingObject()
			{
				StartupView_obj3_Bindings target = null;
				if (weakRefToBindingObj != null)
				{
					weakRefToBindingObj.TryGetTarget(out target);
					if (target == null)
					{
						weakRefToBindingObj = null;
						ReleaseAllListeners();
					}
				}
				return target;
			}

			public void ReleaseAllListeners()
			{
				UpdateChildListeners_(null);
			}

			public void PropertyChanged_(object sender, PropertyChangedEventArgs e)
			{
				StartupView_obj3_Bindings startupView_obj3_Bindings = TryGetBindingObject();
				if (startupView_obj3_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				StartupItem startupItem = sender as StartupItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (startupItem != null)
					{
						startupView_obj3_Bindings.Update_CanToggle(startupItem.CanToggle, 1073741824);
						startupView_obj3_Bindings.Update_Enabled(startupItem.Enabled, 1073741824);
						startupView_obj3_Bindings.Update_InitialVisibility(startupItem.InitialVisibility, 1073741824);
						startupView_obj3_Bindings.Update_Icon(startupItem.Icon, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "CanToggle":
					if (startupItem != null)
					{
						startupView_obj3_Bindings.Update_CanToggle(startupItem.CanToggle, 1073741824);
					}
					break;
				case "Enabled":
					if (startupItem != null)
					{
						startupView_obj3_Bindings.Update_Enabled(startupItem.Enabled, 1073741824);
					}
					break;
				case "InitialVisibility":
					if (startupItem != null)
					{
						startupView_obj3_Bindings.Update_InitialVisibility(startupItem.InitialVisibility, 1073741824);
					}
					break;
				case "Icon":
					if (startupItem != null)
					{
						startupView_obj3_Bindings.Update_Icon(startupItem.Icon, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_(StartupItem obj)
			{
				StartupView_obj3_Bindings startupView_obj3_Bindings = TryGetBindingObject();
				if (startupView_obj3_Bindings != null)
				{
					if (startupView_obj3_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)startupView_obj3_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						startupView_obj3_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_4(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, (DependencyObject sender, DependencyProperty prop) =>
				{
					TryGetBindingObject()?.UpdateTwoWay_4_IsOn();
				});
			}
		}

		private StartupItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private ToggleSwitch obj4;

		private Button obj5;

		private Button obj6;

		private TextBlock obj7;

		private TextBlock obj8;

		private TextBlock obj9;

		private TextBlock obj10;

		private TextBlock obj11;

		private TextBlock obj12;

		private TextBlock obj13;

		private Image obj14;

		private StartupView_obj3_BindingsTracking bindingsTracking;

		public StartupView_obj3_Bindings()
		{
			bindingsTracking = new StartupView_obj3_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = new WeakReference(target.As<Border>());
				break;
			case 4:
				obj4 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_4(obj4);
				break;
			case 5:
				obj5 = target.As<Button>();
				break;
			case 6:
				obj6 = target.As<Button>();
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
			case 10:
				obj10 = target.As<TextBlock>();
				break;
			case 11:
				obj11 = target.As<TextBlock>();
				break;
			case 12:
				obj12 = target.As<TextBlock>();
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 14:
				obj14 = target.As<Image>();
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
			Update_(item.As<StartupItem>(), 1 << phase);
		}

		public void Recycle()
		{
			bindingsTracking.ReleaseAllListeners();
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
			bindingsTracking.ReleaseAllListeners();
			initialized = false;
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			bindingsTracking.ReleaseAllListeners();
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<StartupItem>();
				return true;
			}
			return false;
		}

		private void Update_(StartupItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_CanToggle(obj.CanToggle, phase);
					Update_Enabled(obj.Enabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_CanOpenLocation(obj.CanOpenLocation, phase);
					Update_CanCopy(obj.CanCopy, phase);
					Update_Name(obj.Name, phase);
					Update_Command(obj.Command, phase);
					Update_Source(obj.Source, phase);
					Update_PublisherVisibility(obj.PublisherVisibility, phase);
					Update_Publisher(obj.Publisher, phase);
					Update_OnceVisibility(obj.OnceVisibility, phase);
					Update_Initial(obj.Initial, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_InitialVisibility(obj.InitialVisibility, phase);
					Update_Icon(obj.Icon, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_IconVisibility(obj.IconVisibility, phase);
				}
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj5, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj6, obj, null);
			}
		}

		private void Update_CanToggle(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj4, obj);
			}
		}

		private void Update_Enabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj4, obj);
			}
		}

		private void Update_CanOpenLocation(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj5, obj);
			}
		}

		private void Update_CanCopy(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj6, obj);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
			}
		}

		private void Update_Command(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj, null);
			}
		}

		private void Update_Source(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
			}
		}

		private void Update_PublisherVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj10, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, obj);
			}
		}

		private void Update_Publisher(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj11, obj, null);
			}
		}

		private void Update_OnceVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj12, obj);
			}
		}

		private void Update_Initial(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj13, obj, null);
			}
		}

		private void Update_InitialVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj13, obj);
			}
		}

		private void Update_Icon(ImageSource obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj14, obj, null);
			}
		}

		private void Update_IconVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj14, obj);
			}
		}

		private void UpdateTwoWay_4_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.Enabled = obj4.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_RestorePointView_RestorePointView_obj3_BindingsWinRTTypeDetails))]
	private class StartupView_obj16_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IStartupView_Bindings
	{
		private StartupGroup dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj16;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 16)
			{
				obj16 = new WeakReference(target.As<TextBlock>());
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
					TextBlock textBlock = obj16.Target as TextBlock;
					if (textBlock != null)
					{
						textBlock.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<StartupGroup>(), 1 << phase);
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
				dataRoot = newDataRoot.As<StartupGroup>();
				return true;
			}
			return false;
		}

		private void Update_(StartupGroup obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Title(obj.Title, phase);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj16.Target as TextBlock != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16.Target as TextBlock, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_SectionView_SectionView_obj1_BindingsWinRTTypeDetails))]
	private class StartupView_obj1_Bindings : IComponentConnector, IStartupView_Bindings
	{
		private StartupView dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private Path obj28;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 28)
			{
				obj28 = target.As<Path>();
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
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
				dataRoot = newDataRoot.As<StartupView>();
				return true;
			}
			return false;
		}

		public void Activated(object obj, WindowActivatedEventArgs data)
		{
			Initialize();
		}

		public void Loading(FrameworkElement src, object data)
		{
			Initialize();
		}

		private void Update_(StartupView obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_StartupFolderIcon(obj.StartupFolderIcon, phase);
			}
		}

		private void Update_StartupFolderIcon(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj28, obj, null);
			}
		}
	}

	private static readonly string[] Groups = new string[3] { "注册表", "启动文件夹", "计划任务" };

	private static readonly string[] Filters = new string[3] { "全部", "自动运行", "已禁用" };

	private static readonly string[] Sorts = new string[2] { "名称", "状态" };

	private List<StartupItem> _all = new List<StartupItem>();

	private int _filter;

	private int _sort;

	private bool _loading;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ScrollViewer ListScroll;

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
	private ComboBox FilterBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox SortBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ProgressRing BusyRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button RefreshButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock CountText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private IStartupView_Bindings Bindings;

	public Geometry StartupFolderIcon => IconVectors.Folder;

	public StartupView()
	{
		InitializeComponent();
		ApplyLanguage();
		ItemRepeater.ItemTemplate = new StartupTemplateSelector
		{
			GroupTemplate = (DataTemplate)Resources["StartupGroupTemplate"],
			RowTemplate = (DataTemplate)Resources["StartupRowTemplate"]
		};
		BuildOptions();
		Loaded += async (object _, RoutedEventArgs _) =>
		{
			await LoadAsync();
		};
	}

	private void ApplyLanguage()
	{
		TitleText.Text = Localization.T("开机启动项");
		RefreshButton.Content = Localization.T("刷新");
		SearchBox.PlaceholderText = Localization.T("搜启动项名、命令行或发布者");
		EmptyHint.Text = Localization.T("没有匹配的启动项");
		HintText.Text = Localization.T("禁用只取消登录时的自动运行，不会删除程序本体；计划任务里也会列出 Office、Edge 这类更新器，拿不准的先别动。");
	}

	private void BuildOptions()
	{
		if ((object)FilterBox != null && (object)SortBox != null)
		{
			FilterBox.ItemsSource = Filters.Select(Localization.T).ToArray();
			FilterBox.SelectedIndex = _filter;
			SortBox.ItemsSource = Sorts.Select(Localization.T).ToArray();
			SortBox.SelectedIndex = _sort;
		}
	}

	public async Task LoadAsync(bool keepStatus = false)
	{
		if (_loading)
		{
			return;
		}
		_loading = true;
		BusyRing.Visibility = Visibility.Visible;
		BusyRing.IsActive = true;
		if (!keepStatus)
		{
			StatusText.Text = string.Empty;
		}
		try
		{
			(NativeResult, List<StartupItem>) tuple = await Task.Run((Func<(NativeResult, List<StartupItem>)>)StartupService.List);
			NativeResult item = tuple.Item1;
			List<StartupItem> items = (_all = tuple.Item2);
			if (!item.IsOk)
			{
				StatusText.Text = "⚠ " + item.Message;
			}
			foreach (StartupItem item2 in items)
			{
				item2.ToggleRequested += OnToggleRequested;
			}
			await ApplyFilterAsync();
			ListScroll.ChangeView(null, 0.0, null, disableAnimation: true);
			LoadIconsAsync(items);
		}
		finally
		{
			_loading = false;
			BusyRing.IsActive = false;
			BusyRing.Visibility = Visibility.Collapsed;
		}
	}

	private async Task LoadIconsAsync(List<StartupItem> items)
	{
		foreach (StartupItem item in items)
		{
			if ((object)item.Icon != null)
			{
				continue;
			}
			if (item.IconPath.Length == 0)
			{
				item.MarkInitialOnly();
				continue;
			}
			ImageSource imageSource = await IconService.TryLoadAsync(item.IconPath);
			for (int attempt = 0; attempt < 2; attempt++)
			{
				if ((object)imageSource != null)
				{
					break;
				}
				await Task.Delay(220);
				imageSource = await IconService.TryLoadAsync(item.IconPath);
			}
			if ((object)imageSource != null)
			{
				item.Icon = imageSource;
			}
			else
			{
				item.MarkInitialOnly();
			}
		}
	}

	private async Task ApplyFilterAsync()
	{
		if ((object)ItemRepeater == null || (object)CountText == null || (object)EmptyHint == null)
		{
			return;
		}
		string keyword = SearchBox?.Text?.Trim() ?? string.Empty;
		IEnumerable<StartupItem> enumerable = _all.Where((StartupItem item) => !item.IsMissing);
		enumerable = _filter switch
		{
			1 => enumerable.Where((StartupItem item) => item.Enabled), 
			2 => enumerable.Where((StartupItem item) => !item.Enabled), 
			_ => enumerable, 
		};
		if (keyword.Length > 0)
		{
			enumerable = enumerable.Where((StartupItem item) => item.Matches(keyword));
		}
		List<StartupItem> shown = enumerable.ToList();
		List<object> rows = new List<object>();
		string[] groups = Groups;
		foreach (string group in groups)
		{
			List<StartupItem> list = shown.Where((StartupItem item) => item.Group == group).ToList();
			if (list.Count != 0)
			{
				list = ((_sort == 0) ? list.OrderBy((StartupItem item) => item.Name, StringComparer.CurrentCultureIgnoreCase).ToList() : list.OrderByDescending((StartupItem item) => item.Enabled).ThenBy((StartupItem item) => item.Name, StringComparer.CurrentCultureIgnoreCase).ToList());
				rows.Add(new StartupGroup(group, Localization.Fmt("{0} · {1} 项", Localization.T(group), list.Count), list.Count));
				rows.AddRange(list);
			}
		}
		ItemRepeater.ItemsSource = null;
		await Task.Yield();
		ItemRepeater.ItemsSource = rows;
		CountText.Text = Localization.Fmt("共 {0} 项，其中 {1} 项会在登录后自动运行", shown.Count, Enumerable.Count(shown, (StartupItem item) => item.Enabled));
		EmptyHint.Text = ((_all.Count == 0) ? Localization.T("没有读取到开机启动项，说明当前系统很干净。") : Localization.T("没有匹配的启动项"));
		EmptyHint.Visibility = ((shown.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private async void OnSearchChanged(object sender, TextChangedEventArgs e)
	{
		await ApplyFilterAsync();
	}

	private async void OnFilterChanged(object sender, SelectionChangedEventArgs e)
	{
		int? num = FilterBox?.SelectedIndex;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault >= 0)
			{
				_filter = valueOrDefault;
				await ApplyFilterAsync();
			}
		}
	}

	private async void OnSortChanged(object sender, SelectionChangedEventArgs e)
	{
		int? num = SortBox?.SelectedIndex;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault >= 0)
			{
				_sort = valueOrDefault;
				await ApplyFilterAsync();
			}
		}
	}

	private async void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		await LoadAsync();
	}

	private void OnOpenStartupFolderClick(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo("explorer.exe", "shell:startup")
			{
				UseShellExecute = true
			});
			StatusText.Text = Localization.T("已打开用户启动文件夹，把快捷方式放进去即可开机自启");
		}
		catch (Exception ex)
		{
			StatusText.Text = "⚠ " + ex.Message;
		}
	}

	private void OnOpenLocationClick(object sender, RoutedEventArgs e)
	{
		if (!((sender as FrameworkElement)?.Tag is StartupItem startupItem))
		{
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + startupItem.ResolvedPath + "\"")
			{
				UseShellExecute = true
			});
			StatusText.Text = Localization.Fmt("已在资源管理器中选中「{0}」", startupItem.Name);
		}
		catch (Exception ex)
		{
			StatusText.Text = "⚠ " + ex.Message;
		}
	}

	private void OnCopyCommandClick(object sender, RoutedEventArgs e)
	{
		if (!((sender as FrameworkElement)?.Tag is StartupItem startupItem))
		{
			return;
		}
		try
		{
			DataPackage dataPackage = new DataPackage();
			dataPackage.SetText(startupItem.Command);
			Clipboard.SetContent(dataPackage);
			StatusText.Text = Localization.T("已复制命令行");
		}
		catch
		{
			StatusText.Text = Localization.T("复制不了，可以手动照着抄");
		}
	}

	private async void OnToggleRequested(StartupItem item, bool wanted)
	{
		if (item.Busy)
		{
			return;
		}
		item.Busy = true;
		NativeResult nativeResult;
		try
		{
			nativeResult = await Task.Run(() => StartupService.SetEnabled(item, wanted));
		}
		finally
		{
			item.Busy = false;
		}
		if (nativeResult.IsOk)
		{
			item.AcceptEnabled();
			StatusText.Text = nativeResult.Message;
			await ApplyFilterAsync();
		}
		else
		{
			item.RevertEnabled();
			StatusText.Text = "⚠ " + nativeResult.Message;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/StartupView.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 5:
			target.As<Button>().Click += OnOpenLocationClick;
			break;
		case 6:
			target.As<Button>().Click += OnCopyCommandClick;
			break;
		case 17:
			ListScroll = target.As<ScrollViewer>();
			break;
		case 18:
			StatusText = target.As<TextBlock>();
			break;
		case 19:
			HintText = target.As<TextBlock>();
			break;
		case 20:
			ItemRepeater = target.As<ItemsRepeater>();
			break;
		case 21:
			EmptyHint = target.As<TextBlock>();
			break;
		case 22:
			SearchBox = target.As<TextBox>();
			SearchBox.TextChanged += OnSearchChanged;
			break;
		case 23:
			FilterBox = target.As<ComboBox>();
			FilterBox.SelectionChanged += OnFilterChanged;
			break;
		case 24:
			SortBox = target.As<ComboBox>();
			SortBox.SelectionChanged += OnSortChanged;
			break;
		case 25:
			BusyRing = target.As<ProgressRing>();
			break;
		case 26:
			target.As<Button>().Click += OnOpenStartupFolderClick;
			break;
		case 27:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefreshClick;
			break;
		case 29:
			TitleText = target.As<TextBlock>();
			break;
		case 30:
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
		switch (connectionId)
		{
		case 1:
		{
			UserControl userControl = (UserControl)target;
			StartupView_obj1_Bindings startupView_obj1_Bindings = new StartupView_obj1_Bindings();
			result = startupView_obj1_Bindings;
			startupView_obj1_Bindings.SetDataRoot(this);
			Bindings = startupView_obj1_Bindings;
			userControl.Loading += startupView_obj1_Bindings.Loading;
			break;
		}
		case 3:
		{
			Border border = (Border)target;
			StartupView_obj3_Bindings startupView_obj3_Bindings = new StartupView_obj3_Bindings();
			result = startupView_obj3_Bindings;
			startupView_obj3_Bindings.SetDataRoot(border.DataContext);
			border.DataContextChanged += startupView_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, startupView_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, startupView_obj3_Bindings);
			break;
		}
		case 16:
		{
			TextBlock textBlock = (TextBlock)target;
			StartupView_obj16_Bindings startupView_obj16_Bindings = new StartupView_obj16_Bindings();
			result = startupView_obj16_Bindings;
			startupView_obj16_Bindings.SetDataRoot(textBlock.DataContext);
			textBlock.DataContextChanged += startupView_obj16_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(textBlock, startupView_obj16_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(textBlock, startupView_obj16_Bindings);
			break;
		}
		}
		return result;
	}
}
