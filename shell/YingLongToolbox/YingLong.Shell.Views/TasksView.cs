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
public sealed class TasksView : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private interface ITasksView_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ITasksView_BindingsScopeConnector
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
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_RestorePointView_RestorePointView_obj3_BindingsWinRTTypeDetails))]
	private class TasksView_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ITasksView_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
		[DebuggerNonUserCode]
		private class TasksView_obj3_BindingsTracking
		{
			private WeakReference<TasksView_obj3_Bindings> weakRefToBindingObj;

			public TasksView_obj3_BindingsTracking(TasksView_obj3_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<TasksView_obj3_Bindings>(obj);
			}

			public TasksView_obj3_Bindings TryGetBindingObject()
			{
				TasksView_obj3_Bindings target = null;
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
				TasksView_obj3_Bindings tasksView_obj3_Bindings = TryGetBindingObject();
				if (tasksView_obj3_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				ScheduledTaskEntry scheduledTaskEntry = sender as ScheduledTaskEntry;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (scheduledTaskEntry != null)
					{
						tasksView_obj3_Bindings.Update_CanToggle(scheduledTaskEntry.CanToggle, 1073741824);
						tasksView_obj3_Bindings.Update_Enabled(scheduledTaskEntry.Enabled, 1073741824);
						tasksView_obj3_Bindings.Update_TriggerText(scheduledTaskEntry.TriggerText, 1073741824);
						tasksView_obj3_Bindings.Update_DisabledVisibility(scheduledTaskEntry.DisabledVisibility, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "CanToggle":
					if (scheduledTaskEntry != null)
					{
						tasksView_obj3_Bindings.Update_CanToggle(scheduledTaskEntry.CanToggle, 1073741824);
					}
					break;
				case "Enabled":
					if (scheduledTaskEntry != null)
					{
						tasksView_obj3_Bindings.Update_Enabled(scheduledTaskEntry.Enabled, 1073741824);
					}
					break;
				case "TriggerText":
					if (scheduledTaskEntry != null)
					{
						tasksView_obj3_Bindings.Update_TriggerText(scheduledTaskEntry.TriggerText, 1073741824);
					}
					break;
				case "DisabledVisibility":
					if (scheduledTaskEntry != null)
					{
						tasksView_obj3_Bindings.Update_DisabledVisibility(scheduledTaskEntry.DisabledVisibility, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_(ScheduledTaskEntry obj)
			{
				TasksView_obj3_Bindings tasksView_obj3_Bindings = TryGetBindingObject();
				if (tasksView_obj3_Bindings != null)
				{
					if (tasksView_obj3_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)tasksView_obj3_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						tasksView_obj3_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_5(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, (DependencyObject sender, DependencyProperty prop) =>
				{
					TryGetBindingObject()?.UpdateTwoWay_5_IsOn();
				});
			}
		}

		private ScheduledTaskEntry dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private Button obj4;

		private ToggleSwitch obj5;

		private TextBlock obj6;

		private TextBlock obj7;

		private TextBlock obj8;

		private TextBlock obj9;

		private TextBlock obj10;

		private TextBlock obj11;

		private TextBlock obj12;

		private TasksView_obj3_BindingsTracking bindingsTracking;

		public TasksView_obj3_Bindings()
		{
			bindingsTracking = new TasksView_obj3_BindingsTracking(this);
		}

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
				obj5 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_5(obj5);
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
			case 10:
				obj10 = target.As<TextBlock>();
				break;
			case 11:
				obj11 = target.As<TextBlock>();
				break;
			case 12:
				obj12 = target.As<TextBlock>();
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
			Update_(item.As<ScheduledTaskEntry>(), 1 << phase);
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
				dataRoot = newDataRoot.As<ScheduledTaskEntry>();
				return true;
			}
			return false;
		}

		private void Update_(ScheduledTaskEntry obj, int phase)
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
					Update_Folder(obj.Folder, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_TriggerText(obj.TriggerText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_LastRunText(obj.LastRunText, phase);
					Update_ResultText(obj.ResultText, phase);
					Update_Name(obj.Name, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_DisabledVisibility(obj.DisabledVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_RunningVisibility(obj.RunningVisibility, phase);
				}
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj4, obj, null);
			}
		}

		private void Update_CanToggle(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj5, obj);
			}
		}

		private void Update_Enabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj5, obj);
			}
		}

		private void Update_Folder(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj6, obj, null);
			}
		}

		private void Update_TriggerText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
			}
		}

		private void Update_LastRunText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj, null);
			}
		}

		private void Update_ResultText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj10, obj, null);
			}
		}

		private void Update_DisabledVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, obj);
			}
		}

		private void Update_RunningVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj12, obj);
			}
		}

		private void UpdateTwoWay_5_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.Enabled = obj5.IsOn;
			}
		}
	}

	private const int PageSize = 60;

	private List<ScheduledTaskEntry> _all = new List<ScheduledTaskEntry>();

	private List<ScheduledTaskEntry> _filtered = new List<ScheduledTaskEntry>();

	private int _shown;

	private bool _loading;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ScrollViewer ListScroll;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ItemsRepeater ItemRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button MoreButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock EmptyHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox SearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox FilterBox;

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
	private ITasksView_Bindings Bindings;

	public TasksView()
	{
		InitializeComponent();
		BuildFilters();
		Loaded += async (object _, RoutedEventArgs _) =>
		{
			await LoadAsync();
		};
	}

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	private void BuildFilters()
	{
		FilterBox.Items.Clear();
		foreach (string item in new string[4] { "全部", "已启用", "已禁用", "运行中" }.Select(Localization.T))
		{
			FilterBox.Items.Add(item);
		}
		FilterBox.SelectedIndex = 0;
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
			(NativeResult, List<ScheduledTaskEntry>) tuple = await ScheduledTaskService.LoadAsync();
			NativeResult item = tuple.Item1;
			List<ScheduledTaskEntry> item2 = tuple.Item2;
			_all = item2;
			foreach (ScheduledTaskEntry item3 in _all)
			{
				item3.ToggleRequested += OnToggleRequested;
			}
			ApplyFilter(resetScroll: true);
			int num = Enumerable.Count(_all, (ScheduledTaskEntry scheduledTaskEntry) => scheduledTaskEntry.State == 4);
			int num2 = Enumerable.Count(_all, (ScheduledTaskEntry scheduledTaskEntry) => !scheduledTaskEntry.Enabled);
			CountText.Text = (item.IsOk ? Localization.Fmt("共 {0} 个任务 · 已禁用 {1} 个 · 正在运行 {2} 个", _all.Count, num2, num) : item.Message);
		}
		finally
		{
			_loading = false;
			BusyRing.IsActive = false;
			BusyRing.Visibility = Visibility.Collapsed;
			RefreshButton.IsEnabled = true;
		}
	}

	private void ApplyFilter(bool resetScroll)
	{
		string keyword = SearchBox.Text?.Trim() ?? string.Empty;
		int filter = FilterBox.SelectedIndex switch
		{
			1 => 1, 
			2 => 2, 
			3 => 3, 
			_ => 0, 
		};
		_filtered = _all.Where((ScheduledTaskEntry item) => filter switch
		{
			1 => item.Enabled, 
			2 => !item.Enabled, 
			3 => item.State == 4, 
			_ => true, 
		} && (keyword.Length == 0 || item.Matches(keyword))).ToList();
		_shown = Math.Min(60, _filtered.Count);
		Render(resetScroll);
	}

	private void Render(bool resetScroll)
	{
		ItemRepeater.ItemsSource = _filtered.Take(_shown).ToList();
		int num = _filtered.Count - _shown;
		MoreButton.Visibility = ((num <= 0) ? Visibility.Collapsed : Visibility.Visible);
		MoreButton.Content = Localization.Fmt("再显示 {0} 项（还剩 {1} 项）", Math.Min(60, num), num);
		EmptyHint.Visibility = ((_filtered.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		if (resetScroll)
		{
			ListScroll.ChangeView(null, 0.0, null, disableAnimation: true);
		}
	}

	private async void OnSearchChanged(object sender, TextChangedEventArgs e)
	{
		ApplyFilter(resetScroll: true);
	}

	private void OnFilterChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_all.Count > 0)
		{
			ApplyFilter(resetScroll: true);
		}
	}

	private void OnMoreClick(object sender, RoutedEventArgs e)
	{
		_shown = Math.Min(_shown + 60, _filtered.Count);
		Render(resetScroll: false);
	}

	private async void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		await LoadAsync();
	}

	private void OnOpenSchedulerClick(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo("taskschd.msc")
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			StatusText.Text = Localization.Fmt("打不开任务计划程序：{0}", ex.Message);
		}
	}

	private async void OnToggleRequested(ScheduledTaskEntry item, bool enabled)
	{
		item.Busy = true;
		try
		{
			NativeResult nativeResult = await ScheduledTaskService.SetEnabledAsync(item.Path, enabled);
			if (nativeResult.IsOk)
			{
				item.AcceptEnabled();
				StatusText.Text = nativeResult.Message;
			}
			else
			{
				item.RevertEnabled();
				StatusText.Text = (nativeResult.NeedsElevation ? Localization.T("这个任务需要管理员权限，取消了授权就没改") : nativeResult.Message);
			}
		}
		finally
		{
			item.Busy = false;
		}
	}

	private async void OnRunClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: ScheduledTaskEntry tag })
		{
			StatusText.Text = Localization.Fmt("正在启动「{0}」…", tag.Name);
			NativeResult nativeResult = await ScheduledTaskService.RunAsync(tag.Path);
			StatusText.Text = nativeResult.Message;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/TasksView.xaml");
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
			target.As<Button>().Click += OnRunClick;
			break;
		case 13:
			ListScroll = target.As<ScrollViewer>();
			break;
		case 14:
			StatusText = target.As<TextBlock>();
			break;
		case 15:
			ItemRepeater = target.As<ItemsRepeater>();
			break;
		case 16:
			MoreButton = target.As<Button>();
			MoreButton.Click += OnMoreClick;
			break;
		case 17:
			EmptyHint = target.As<TextBlock>();
			break;
		case 18:
			SearchBox = target.As<TextBox>();
			SearchBox.TextChanged += OnSearchChanged;
			break;
		case 19:
			FilterBox = target.As<ComboBox>();
			FilterBox.SelectionChanged += OnFilterChanged;
			break;
		case 20:
			target.As<Button>().Click += OnOpenSchedulerClick;
			break;
		case 21:
			BusyRing = target.As<ProgressRing>();
			break;
		case 22:
			RefreshButton = target.As<Button>();
			RefreshButton.Click += OnRefreshClick;
			break;
		case 23:
			TitleText = target.As<TextBlock>();
			break;
		case 24:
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
			TasksView_obj3_Bindings tasksView_obj3_Bindings = new TasksView_obj3_Bindings();
			result = tasksView_obj3_Bindings;
			tasksView_obj3_Bindings.SetDataRoot(border.DataContext);
			border.DataContextChanged += tasksView_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, tasksView_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, tasksView_obj3_Bindings);
		}
		return result;
	}
}
