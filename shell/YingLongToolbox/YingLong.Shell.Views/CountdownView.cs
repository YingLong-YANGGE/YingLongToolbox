using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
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
public sealed class CountdownView : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private interface ICountdownView_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ICountdownView_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Shapes_Path_Data(Path obj, Geometry value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), targetNullValue);
			}
			obj.Data = value;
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
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_RestorePointView_RestorePointView_obj3_BindingsWinRTTypeDetails))]
	private class CountdownView_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICountdownView_Bindings
	{
		private ToolAction dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private Grid obj4;

		private Viewbox obj5;

		private Viewbox obj6;

		private TextBlock obj7;

		private TextBlock obj8;

		private Path obj9;

		private Path obj10;

		private FontIcon obj11;

		private FontIcon obj12;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = new WeakReference(target.As<Button>());
				break;
			case 4:
				obj4 = target.As<Grid>();
				break;
			case 5:
				obj5 = target.As<Viewbox>();
				break;
			case 6:
				obj6 = target.As<Viewbox>();
				break;
			case 7:
				obj7 = target.As<TextBlock>();
				break;
			case 8:
				obj8 = target.As<TextBlock>();
				break;
			case 9:
				obj9 = target.As<Path>();
				break;
			case 10:
				obj10 = target.As<Path>();
				break;
			case 11:
				obj11 = target.As<FontIcon>();
				break;
			case 12:
				obj12 = target.As<FontIcon>();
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
					Button button = obj3.Target as Button;
					if (button != null)
					{
						button.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<ToolAction>(), 1 << phase);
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
				dataRoot = newDataRoot.As<ToolAction>();
				return true;
			}
			return false;
		}

		private void Update_(ToolAction obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Key(obj.Key, phase);
				Update_GlyphVisibility(obj.GlyphVisibility, phase);
				Update_CustomIconVisibility(obj.CustomIconVisibility, phase);
				Update_VectorIconVisibility(obj.VectorIconVisibility, phase);
				Update_Title(obj.Title, phase);
				Update_Description(obj.Description, phase);
				Update_VectorGeometry(obj.VectorGeometry, phase);
				Update_IconGeometry(obj.IconGeometry, phase);
				Update_Glyph(obj.Glyph, phase);
				Update_IconFont(obj.IconFont, phase);
				Update_BadgeGlyph(obj.BadgeGlyph, phase);
				Update_BadgeFont(obj.BadgeFont, phase);
			}
		}

		private void Update_Key(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj3.Target as Button != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj3.Target as Button, obj, null);
			}
		}

		private void Update_GlyphVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj4, obj);
			}
		}

		private void Update_CustomIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, obj);
			}
		}

		private void Update_VectorIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj6, obj);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj, null);
			}
		}

		private void Update_VectorGeometry(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj9, obj, null);
			}
		}

		private void Update_IconGeometry(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj10, obj, null);
			}
		}

		private void Update_Glyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj11, obj, null);
			}
		}

		private void Update_IconFont(FontFamily obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_FontFamily(obj11, obj, null);
			}
		}

		private void Update_BadgeGlyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj12, obj, null);
			}
		}

		private void Update_BadgeFont(FontFamily obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_FontFamily(obj12, obj, null);
			}
		}
	}

	private static readonly IReadOnlyList<ToolAction> PowerActions = new ToolAction[6]
	{
		ToolAction.Shutdown,
		ToolAction.Restart,
		ToolAction.AdvancedRestart,
		ToolAction.Firmware,
		ToolAction.Hibernate,
		ToolAction.Sleep
	};

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock StatusLine;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ItemsRepeater ActionRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private NumberBox SecondsBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ICountdownView_Bindings Bindings;

	internal MainWindow? Host { get; set; }

	private bool _syncingSeconds;

	internal int PreferredSeconds => SettingsService.CountdownSeconds;

	private int DefaultSeconds => SettingsService.CountdownSeconds;

	internal void HideOwnTitle()
	{
		TitleText.Visibility = Visibility.Collapsed;
	}

	public CountdownView()
	{
		InitializeComponent();
		ActionRepeater.ItemsSource = PowerActions;
		_syncingSeconds = true;
		SecondsBox.Value = SettingsService.CountdownSeconds;
		_syncingSeconds = false;
		SecondsBox.ValueChanged += OnSecondsChanged;
		SecondsBox.LostFocus += delegate
		{
			CommitSeconds();
		};
		SecondsBox.KeyDown += delegate(object _, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
		{
			if (e.Key == Windows.System.VirtualKey.Enter)
			{
				CommitSeconds();
			}
		};
	}

	private void OnSecondsChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
	{
		if (_syncingSeconds)
		{
			return;
		}
		CommitSeconds();
	}

	private void CommitSeconds()
	{
		double value = SecondsBox.Value;
		if (double.IsNaN(value) || double.IsInfinity(value) || value < 5.0)
		{
			_syncingSeconds = true;
			SecondsBox.Value = SettingsService.CountdownSeconds;
			_syncingSeconds = false;
			return;
		}
		int seconds = (int)Math.Round(Math.Clamp(value, 5.0, 3600.0));
		if (Math.Abs(SecondsBox.Value - (double)seconds) > 0.01)
		{
			_syncingSeconds = true;
			SecondsBox.Value = seconds;
			_syncingSeconds = false;
		}
		if (seconds != SettingsService.CountdownSeconds)
		{
			SettingsService.SetCountdownSeconds(seconds);
		}
	}

	internal void SetRunning(bool running, string status)
	{
		StatusLine.Text = status;
	}

	private void OnActionClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag })
		{
			ToolAction toolAction = FindAction(tag);
			if (toolAction != null && (object)Host != null)
			{
				int defaultSeconds = DefaultSeconds;
				Host.StartCountdown(toolAction, defaultSeconds);
				SetRunning(running: true, $"{toolAction.Title}：{defaultSeconds} 秒后自动执行，桌面卡片上可以立即执行或取消");
			}
		}
	}

	private static ToolAction? FindAction(string key)
	{
		foreach (ToolAction powerAction in PowerActions)
		{
			if (powerAction.Key == key)
			{
				return powerAction;
			}
		}
		return null;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/CountdownView.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 3:
			target.As<Button>().Click += OnActionClick;
			break;
		case 13:
			StatusLine = target.As<TextBlock>();
			break;
		case 14:
			ActionRepeater = target.As<ItemsRepeater>();
			break;
		case 15:
			SecondsBox = target.As<NumberBox>();
			break;
		case 16:
			TitleText = target.As<TextBlock>();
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
			Button button = (Button)target;
			CountdownView_obj3_Bindings countdownView_obj3_Bindings = new CountdownView_obj3_Bindings();
			result = countdownView_obj3_Bindings;
			countdownView_obj3_Bindings.SetDataRoot(button.DataContext);
			button.DataContextChanged += countdownView_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(button, countdownView_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(button, countdownView_obj3_Bindings);
		}
		return result;
	}
}
