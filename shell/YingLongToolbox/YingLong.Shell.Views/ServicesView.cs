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
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using YingLong.Shell.Models;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class ServicesView : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private interface IServicesView_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IServicesView_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(Selector obj, int value)
		{
			obj.SelectedIndex = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_RestorePointView_RestorePointView_obj3_BindingsWinRTTypeDetails))]
	private class ServicesView_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IServicesView_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
		[DebuggerNonUserCode]
		private class ServicesView_obj3_BindingsTracking
		{
			private WeakReference<ServicesView_obj3_Bindings> weakRefToBindingObj;

			public ServicesView_obj3_BindingsTracking(ServicesView_obj3_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<ServicesView_obj3_Bindings>(obj);
			}

			public ServicesView_obj3_Bindings TryGetBindingObject()
			{
				ServicesView_obj3_Bindings target = null;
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
				ServicesView_obj3_Bindings servicesView_obj3_Bindings = TryGetBindingObject();
				if (servicesView_obj3_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				ServiceEntry serviceEntry = sender as ServiceEntry;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (serviceEntry != null)
					{
						servicesView_obj3_Bindings.Update_StateText(serviceEntry.StateText, 1073741824);
						servicesView_obj3_Bindings.Update_StartIndex(serviceEntry.StartIndex, 1073741824);
						servicesView_obj3_Bindings.Update_CanAct(serviceEntry.CanAct, 1073741824);
						servicesView_obj3_Bindings.Update_ActionText(serviceEntry.ActionText, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "StateText":
					if (serviceEntry != null)
					{
						servicesView_obj3_Bindings.Update_StateText(serviceEntry.StateText, 1073741824);
					}
					break;
				case "StartIndex":
					if (serviceEntry != null)
					{
						servicesView_obj3_Bindings.Update_StartIndex(serviceEntry.StartIndex, 1073741824);
					}
					break;
				case "CanAct":
					if (serviceEntry != null)
					{
						servicesView_obj3_Bindings.Update_CanAct(serviceEntry.CanAct, 1073741824);
					}
					break;
				case "ActionText":
					if (serviceEntry != null)
					{
						servicesView_obj3_Bindings.Update_ActionText(serviceEntry.ActionText, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_(ServiceEntry obj)
			{
				ServicesView_obj3_Bindings servicesView_obj3_Bindings = TryGetBindingObject();
				if (servicesView_obj3_Bindings != null)
				{
					if (servicesView_obj3_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)servicesView_obj3_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						servicesView_obj3_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_5(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, (DependencyObject sender, DependencyProperty prop) =>
				{
					TryGetBindingObject()?.UpdateTwoWay_5_SelectedIndex();
				});
			}
		}

		private ServiceEntry dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private TextBlock obj4;

		private ComboBox obj5;

		private Button obj6;

		private TextBlock obj7;

		private TextBlock obj8;

		private ServicesView_obj3_BindingsTracking bindingsTracking;

		public ServicesView_obj3_Bindings()
		{
			bindingsTracking = new ServicesView_obj3_BindingsTracking(this);
		}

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
				obj5 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_5(obj5);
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
			Update_(item.As<ServiceEntry>(), 1 << phase);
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
				dataRoot = newDataRoot.As<ServiceEntry>();
				return true;
			}
			return false;
		}

		private void Update_(ServiceEntry obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_StateText(obj.StateText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_StartOptions(obj.StartOptions, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_StartIndex(obj.StartIndex, phase);
					Update_CanAct(obj.CanAct, phase);
					Update_ActionText(obj.ActionText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_DisplayName(obj.DisplayName, phase);
					Update_Name(obj.Name, phase);
				}
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj6, obj, null);
			}
		}

		private void Update_StateText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj4, obj, null);
			}
		}

		private void Update_StartOptions(IReadOnlyList<string> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj5, obj, null);
			}
		}

		private void Update_StartIndex(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj5, obj);
			}
		}

		private void Update_CanAct(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj5, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj6, obj);
			}
		}

		private void Update_ActionText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj6, obj, null);
			}
		}

		private void Update_DisplayName(string obj, int phase)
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

		private void UpdateTwoWay_5_SelectedIndex()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.StartIndex = obj5.SelectedIndex;
			}
		}
	}

	private static readonly HashSet<string> Guarded = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"RpcSs", "DcomLaunch", "BrokerInfrastructure", "SystemEventsBroker", "StateRepository", "CoreMessagingRegistrar", "gpsvc", "Winmgmt", "EventLog", "Schedule",
		"Power", "ProfSvc", "UserManager", "SamSs", "LSM", "BFE"
	};

	private List<ServiceEntry> _all = new List<ServiceEntry>();

	private bool _thirdOnly = true;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox SearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ItemsRepeater ItemRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock EmptyHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private CheckBox ThirdOnlyBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock CountText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private IServicesView_Bindings Bindings;

	public ServicesView()
	{
		InitializeComponent();
		Loaded += async (object _, RoutedEventArgs _) =>
		{
			SyncFilterUi();
			await LoadAsync();
		};
	}

	public async Task LoadAsync()
	{
		(NativeResult, List<ServiceEntry>) tuple = await Task.Run((Func<(NativeResult, List<ServiceEntry>)>)NativeCore.ReadServices);
		NativeResult item = tuple.Item1;
		List<ServiceEntry> item2 = tuple.Item2;
		_all = item2;
		foreach (ServiceEntry item3 in _all)
		{
			item3.StartTypeRequested += HandleStartTypeAsync;
		}
		if (!item.IsOk)
		{
			StatusText.Text = item.Message;
		}
		ApplyFilter();
	}

	private void ApplyFilter()
	{
		if ((object)ItemRepeater != null && (object)CountText != null && (object)EmptyHint != null)
		{
			SyncFilterUi();
			string keyword = SearchBox?.Text?.Trim() ?? string.Empty;
			bool thirdOnly = _thirdOnly;
			List<ServiceEntry> list = (from item in _all
				where !thirdOnly || item.ThirdParty
				where keyword.Length == 0 || item.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) || item.DisplayName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
				select item).ToList();
			ItemRepeater.ItemsSource = list;
			CountText.Text = Localization.Fmt("共 {0} 项，其中 {1} 项正在运行", list.Count, Enumerable.Count(list, (ServiceEntry item) => item.IsRunning));
			EmptyHint.Visibility = ((list.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void SyncFilterUi()
	{
		if ((object)ThirdOnlyBox != null && ThirdOnlyBox.IsChecked != _thirdOnly)
		{
			ThirdOnlyBox.IsChecked = _thirdOnly;
		}
	}

	private void OnSearchChanged(object sender, TextChangedEventArgs e)
	{
		ApplyFilter();
	}

	private void OnFilterClick(object sender, RoutedEventArgs e)
	{
		_thirdOnly = ThirdOnlyBox?.IsChecked.GetValueOrDefault() ?? false;
		ApplyFilter();
	}

	private async void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		await LoadAsync();
	}

	private async void OnStartStopClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is FrameworkElement frameworkElement))
		{
			return;
		}
		ServiceEntry entry = (frameworkElement.Tag as ServiceEntry) ?? (frameworkElement.DataContext as ServiceEntry);
		if (entry == null)
		{
			return;
		}
		if (Guarded.Contains(entry.Name))
		{
			StatusText.Text = Localization.T("这是系统核心服务，应龙不提供改动");
			return;
		}
		bool start = !entry.IsRunning;
		entry.Busy = true;
		NativeResult nativeResult = await RunAsync("service-" + (start ? "start" : "stop") + ":" + entry.Name);
		entry.Busy = false;
		if (nativeResult.IsOk)
		{
			await RefreshEntryAsync(entry);
			StatusText.Text = (start ? Localization.Fmt("已启动「{0}」", entry.DisplayName) : Localization.Fmt("已停止「{0}」", entry.DisplayName));
		}
		else
		{
			StatusText.Text = nativeResult.Message;
		}
	}

	private async Task HandleStartTypeAsync(ServiceEntry entry, int wanted)
	{
		if (Guarded.Contains(entry.Name))
		{
			entry.ResetStartIndex();
			StatusText.Text = Localization.T("这是系统核心服务，应龙不提供改动");
			return;
		}
		if (wanted == 4 && !(await ConfirmDialog.AskAsync(XamlRoot, entry.DisplayName, Localization.Fmt("把「{0}」设成禁用后，它开机会不再启动，依赖它的功能会跟着失效。", entry.DisplayName), revertible: true, "可以撤回：把启动类型改回自动或手动就行。")))
		{
			entry.ResetStartIndex();
			return;
		}
		entry.Busy = true;
		NativeResult nativeResult = await RunAsync($"service-start-type:{entry.Name}={wanted}");
		entry.Busy = false;
		if (!nativeResult.IsOk)
		{
			entry.ResetStartIndex();
			StatusText.Text = nativeResult.Message;
			return;
		}
		entry.StartType = wanted;
		await RefreshEntryAsync(entry);
		StatusText.Text = Localization.Fmt("已把「{0}」的启动类型改成{1}", entry.DisplayName, Localization.T(StartTypeName(wanted)));
	}

	private static string StartTypeName(int startType)
	{
		return startType switch
		{
			2 => "自动", 
			3 => "手动", 
			_ => "禁用", 
		};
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

	private static async Task RefreshEntryAsync(ServiceEntry entry)
	{
		ServiceEntry serviceEntry = (await Task.Run((Func<(NativeResult, List<ServiceEntry>)>)NativeCore.ReadServices)).Item2.FirstOrDefault((ServiceEntry item) => string.Equals(item.Name, entry.Name, StringComparison.OrdinalIgnoreCase));
		if (serviceEntry != null)
		{
			entry.State = serviceEntry.State;
			entry.StartType = serviceEntry.StartType;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/ServicesView.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 6:
			target.As<Button>().Click += OnStartStopClick;
			break;
		case 9:
			SearchBox = target.As<TextBox>();
			SearchBox.TextChanged += OnSearchChanged;
			break;
		case 10:
			StatusText = target.As<TextBlock>();
			break;
		case 11:
			ItemRepeater = target.As<ItemsRepeater>();
			break;
		case 12:
			EmptyHint = target.As<TextBlock>();
			break;
		case 13:
			ThirdOnlyBox = target.As<CheckBox>();
			ThirdOnlyBox.Click += OnFilterClick;
			break;
		case 14:
			target.As<Button>().Click += OnRefreshClick;
			break;
		case 15:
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
			ServicesView_obj3_Bindings servicesView_obj3_Bindings = new ServicesView_obj3_Bindings();
			result = servicesView_obj3_Bindings;
			servicesView_obj3_Bindings.SetDataRoot(border.DataContext);
			border.DataContextChanged += servicesView_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, servicesView_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, servicesView_obj3_Bindings);
		}
		return result;
	}
}
