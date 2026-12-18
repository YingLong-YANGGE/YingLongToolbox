using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using YingLong.Shell.Models;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class TrayView : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private interface ITrayView_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ITrayView_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(FontIcon obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Glyph = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_FontIcon_FontFamily(FontIcon obj, FontFamily value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (FontFamily)XamlBindingHelper.ConvertValue(typeof(FontFamily), targetNullValue);
			}
			obj.FontFamily = value;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_RestorePointView_RestorePointView_obj3_BindingsWinRTTypeDetails))]
	private class TrayView_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ITrayView_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
		[DebuggerNonUserCode]
		private class TrayView_obj3_BindingsTracking
		{
			private WeakReference<TrayView_obj3_Bindings> weakRefToBindingObj;

			public TrayView_obj3_BindingsTracking(TrayView_obj3_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<TrayView_obj3_Bindings>(obj);
			}

			public TrayView_obj3_Bindings TryGetBindingObject()
			{
				TrayView_obj3_Bindings target = null;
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
				TrayView_obj3_Bindings trayView_obj3_Bindings = TryGetBindingObject();
				if (trayView_obj3_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				TrayEntry trayEntry = sender as TrayEntry;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (trayEntry != null)
					{
						trayView_obj3_Bindings.Update_Visible(trayEntry.Visible, 1073741824);
					}
				}
				else if (propertyName == "Visible" && trayEntry != null)
				{
					trayView_obj3_Bindings.Update_Visible(trayEntry.Visible, 1073741824);
				}
			}

			public void UpdateChildListeners_(TrayEntry obj)
			{
				TrayView_obj3_Bindings trayView_obj3_Bindings = TryGetBindingObject();
				if (trayView_obj3_Bindings != null)
				{
					if (trayView_obj3_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)trayView_obj3_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						trayView_obj3_Bindings.dataRoot = obj;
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

		private TrayEntry dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private ToggleSwitch obj4;

		private TextBlock obj5;

		private TextBlock obj6;

		private FontIcon obj7;

		private Viewbox obj8;

		private FontIcon obj9;

		private Path obj10;

		private TrayView_obj3_BindingsTracking bindingsTracking;

		public TrayView_obj3_Bindings()
		{
			bindingsTracking = new TrayView_obj3_BindingsTracking(this);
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
				obj5 = target.As<TextBlock>();
				break;
			case 6:
				obj6 = target.As<TextBlock>();
				break;
			case 7:
				obj7 = target.As<FontIcon>();
				break;
			case 8:
				obj8 = target.As<Viewbox>();
				break;
			case 9:
				obj9 = target.As<FontIcon>();
				break;
			case 10:
				obj10 = target.As<Path>();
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
			Update_(item.As<TrayEntry>(), 1 << phase);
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
				dataRoot = newDataRoot.As<TrayEntry>();
				return true;
			}
			return false;
		}

		private void Update_(TrayEntry obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_Visible(obj.Visible, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Action(obj.Action, phase);
				}
			}
		}

		private void Update_Visible(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj4, obj);
			}
		}

		private void Update_Action(ToolAction obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Action_Title(obj.Title, phase);
				Update_Action_Description(obj.Description, phase);
				Update_Action_Glyph(obj.Glyph, phase);
				Update_Action_IconFont(obj.IconFont, phase);
				Update_Action_GlyphVisibility(obj.GlyphVisibility, phase);
				Update_Action_VectorIconVisibility(obj.VectorIconVisibility, phase);
				Update_Action_BadgeGlyph(obj.BadgeGlyph, phase);
				Update_Action_BadgeFont(obj.BadgeFont, phase);
				Update_Action_VectorGeometry(obj.VectorGeometry, phase);
			}
		}

		private void Update_Action_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj5, obj, null);
			}
		}

		private void Update_Action_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj6, obj, null);
			}
		}

		private void Update_Action_Glyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj7, obj, null);
			}
		}

		private void Update_Action_IconFont(FontFamily obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_FontFamily(obj7, obj, null);
			}
		}

		private void Update_Action_GlyphVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj7, obj);
			}
		}

		private void Update_Action_VectorIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj8, obj);
			}
		}

		private void Update_Action_BadgeGlyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj9, obj, null);
			}
		}

		private void Update_Action_BadgeFont(FontFamily obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_FontFamily(obj9, obj, null);
			}
		}

		private void Update_Action_VectorGeometry(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj10, obj, null);
			}
		}

		private void UpdateTwoWay_4_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.Visible = obj4.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_SectionView_SectionView_obj1_BindingsWinRTTypeDetails))]
	private class TrayView_obj1_Bindings : IComponentConnector, ITrayView_Bindings
	{
		private TrayView dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private Path obj15;

		private Path obj17;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 15:
				obj15 = target.As<Path>();
				break;
			case 17:
				obj17 = target.As<Path>();
				break;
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
				dataRoot = newDataRoot.As<TrayView>();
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

		private void Update_(TrayView obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_MergeIconGeometry(obj.MergeIconGeometry, phase);
				Update_TrayIconGeometry(obj.TrayIconGeometry, phase);
			}
		}

		private void Update_MergeIconGeometry(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj15, obj, null);
			}
		}

		private void Update_TrayIconGeometry(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj17, obj, null);
			}
		}
	}

	private readonly List<TrayEntry> _powerEntries = new List<TrayEntry>();

	private readonly List<TrayEntry> _desktopEntries = new List<TrayEntry>();

	private bool _suppress;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ItemsRepeater DesktopRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ItemsRepeater PowerRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleSwitch IntegratedSwitch;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ToggleSwitch TraySwitch;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock CaptionText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ITrayView_Bindings Bindings;

	public Geometry TrayIconGeometry => IconVectors.Get("\ue00c");

	public Geometry MergeIconGeometry => IconVectors.Get("\ue466");

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	public TrayView()
	{
		InitializeComponent();
		_suppress = true;
		BuildEntries(ToolAction.Groups[0].Items, _powerEntries, PowerRepeater);
		BuildEntries(ToolAction.Groups[1].Items, _desktopEntries, DesktopRepeater);
		TraySwitch.IsOn = SettingsService.Current.TrayEnabled;
		IntegratedSwitch.IsOn = SettingsService.Current.Integrated;
		_suppress = false;
		Loaded += (object _, RoutedEventArgs _) =>
		{
			RefreshTexts();
		};
	}

	private void BuildEntries(IReadOnlyList<ToolAction> actions, List<TrayEntry> target, ItemsRepeater repeater)
	{
		foreach (ToolAction action in actions)
		{
			TrayEntry trayEntry = new TrayEntry(action, SettingsService.IsVisibleInTray(action.Key));
			trayEntry.ToggleRequested += OnEntryToggleRequested;
			target.Add(trayEntry);
		}
		repeater.ItemsSource = target;
	}

	private void OnTrayToggled(object sender, RoutedEventArgs e)
	{
		if (!_suppress)
		{
			SettingsService.SetTrayEnabled(TraySwitch.IsOn);
			ApplyTrayState(TraySwitch.IsOn ? "托盘已开启" : "托盘已关闭，所有图标都收起来了");
		}
	}

	private void OnIntegratedToggled(object sender, RoutedEventArgs e)
	{
		if (!_suppress)
		{
			SettingsService.SetIntegrated(IntegratedSwitch.IsOn);
			int count = SettingsService.VisibleActions.Count;
			ApplyTrayState(IntegratedSwitch.IsOn ? $"已合并成一个图标，里面是 {count} 项操作" : $"每个操作各占一个图标，共 {count} 个");
		}
	}

	private void ApplyTrayState(string okMessage)
	{
		try
		{
			TrayCoordinator.Apply();
			int visibleCount = TrayService.VisibleCount;
			StatusText.Text = ((visibleCount == 0) ? "托盘当前没有图标：打开上面的开关，或至少勾选一项操作" : $"{okMessage}（通知区域现有 {visibleCount} 个图标）");
		}
		catch (Exception ex)
		{
			StatusText.Text = "⚠ 托盘操作失败：" + ex.Message;
		}
		RefreshTexts();
	}

	private void OnEntryToggleRequested(TrayEntry entry, bool visible)
	{
		SettingsService.SetActionVisible(entry.Action.Key, visible);
		ApplyTrayState(visible ? ("「" + entry.Action.Title + "」已显示在托盘") : ("「" + entry.Action.Title + "」已从托盘移除"));
	}

	private void RefreshTexts()
	{
		bool trayEnabled = SettingsService.Current.TrayEnabled;
		bool integrated = SettingsService.Current.Integrated;
		int count = SettingsService.VisibleActions.Count;
		IntegratedSwitch.IsEnabled = trayEnabled;
		if (TraySwitch.IsOn != trayEnabled)
		{
			_suppress = true;
			TraySwitch.IsOn = trayEnabled;
			_suppress = false;
		}
		if (IntegratedSwitch.IsOn != integrated)
		{
			_suppress = true;
			IntegratedSwitch.IsOn = integrated;
			_suppress = false;
		}
		TextBlock captionText = CaptionText;
		string text;
		if (trayEnabled)
		{
			text = (integrated ? $"只有一个图标，里面是这 {count} 项：左右键都弹出菜单，第一行是打开主界面" : $"现有 {count} 个独立图标：左键直接执行，右键弹出只属于这一项的菜单");
		}
		else
		{
			text = "托盘没有开启：打开下面「在通知区域显示图标」，图标才会出现";
		}
		captionText.Text = text;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/TrayView.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 11:
			StatusText = target.As<TextBlock>();
			break;
		case 12:
			DesktopRepeater = target.As<ItemsRepeater>();
			break;
		case 13:
			PowerRepeater = target.As<ItemsRepeater>();
			break;
		case 14:
			IntegratedSwitch = target.As<ToggleSwitch>();
			IntegratedSwitch.Toggled += OnIntegratedToggled;
			break;
		case 16:
			TraySwitch = target.As<ToggleSwitch>();
			TraySwitch.Toggled += OnTrayToggled;
			break;
		case 18:
			TitleText = target.As<TextBlock>();
			break;
		case 19:
			CaptionText = target.As<TextBlock>();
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
			TrayView_obj1_Bindings trayView_obj1_Bindings = new TrayView_obj1_Bindings();
			result = trayView_obj1_Bindings;
			trayView_obj1_Bindings.SetDataRoot(this);
			Bindings = trayView_obj1_Bindings;
			userControl.Loading += trayView_obj1_Bindings.Loading;
			break;
		}
		case 3:
		{
			Border border = (Border)target;
			TrayView_obj3_Bindings trayView_obj3_Bindings = new TrayView_obj3_Bindings();
			result = trayView_obj3_Bindings;
			trayView_obj3_Bindings.SetDataRoot(border.DataContext);
			border.DataContextChanged += trayView_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, trayView_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, trayView_obj3_Bindings);
			break;
		}
		}
		return result;
	}
}
