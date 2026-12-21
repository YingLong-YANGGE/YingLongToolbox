using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.Win32;
using WinRT;
using WinRT.YingLongToolboxVtableClasses;
using Windows.System;
using Windows.UI;
using YingLong.Shell.Models;
using YingLong.Shell.Services;

namespace YingLong.Shell.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(YingLong_Shell_Views_NetDoctorViewWinRTTypeDetails))]
public sealed class SectionView : UserControl, IComponentConnector
{
	private sealed record PowerOption(int Minutes, string Text)
	{
		public override string ToString()
		{
			return Text;
		}
	}

	private sealed record PowerSchemeOption(string Guid, string Name)
	{
		public override string ToString()
		{
			return Name;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private interface ISectionView_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ISectionView_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(DependencyObject obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			ToolTipService.SetToolTip(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(DependencyObject obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			AutomationProperties.SetName(obj, value);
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

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_RestorePointView_RestorePointView_obj3_BindingsWinRTTypeDetails))]
	private class SectionView_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISectionView_Bindings
	{
		private NavItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private FontIcon obj4;

		private Viewbox obj5;

		private Path obj6;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = new WeakReference(target.As<Grid>());
				break;
			case 4:
				obj4 = target.As<FontIcon>();
				break;
			case 5:
				obj5 = target.As<Viewbox>();
				break;
			case 6:
				obj6 = target.As<Path>();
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
					Grid grid = obj3.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<NavItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<NavItem>();
				return true;
			}
			return false;
		}

		private void Update_(NavItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Title(obj.Title, phase);
				Update_Glyph(obj.Glyph, phase);
				Update_IconFont(obj.IconFont, phase);
				Update_FontIconVisibility(obj.FontIconVisibility, phase);
				Update_VectorIconVisibility(obj.VectorIconVisibility, phase);
				Update_IconGeometry(obj.IconGeometry, phase);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				if (obj3.Target as Grid != null)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj3.Target as Grid, obj, null);
				}
				if (obj3.Target as Grid != null)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj3.Target as Grid, obj, null);
				}
			}
		}

		private void Update_Glyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj4, obj, null);
			}
		}

		private void Update_IconFont(FontFamily obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_FontFamily(obj4, obj, null);
			}
		}

		private void Update_FontIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj4, obj);
			}
		}

		private void Update_VectorIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, obj);
			}
		}

		private void Update_IconGeometry(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj6, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_RestorePointView_RestorePointView_obj3_BindingsWinRTTypeDetails))]
	private class SectionView_obj8_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISectionView_Bindings
	{
		private NavItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj8;

		private TextBlock obj9;

		private FontIcon obj10;

		private Viewbox obj11;

		private Path obj12;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 8:
				obj8 = new WeakReference(target.As<Grid>());
				break;
			case 9:
				obj9 = target.As<TextBlock>();
				break;
			case 10:
				obj10 = target.As<FontIcon>();
				break;
			case 11:
				obj11 = target.As<Viewbox>();
				break;
			case 12:
				obj12 = target.As<Path>();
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
					Grid grid = obj8.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<NavItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<NavItem>();
				return true;
			}
			return false;
		}

		private void Update_(NavItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Title(obj.Title, phase);
				Update_Glyph(obj.Glyph, phase);
				Update_IconFont(obj.IconFont, phase);
				Update_FontIconVisibility(obj.FontIconVisibility, phase);
				Update_VectorIconVisibility(obj.VectorIconVisibility, phase);
				Update_IconGeometry(obj.IconGeometry, phase);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
			}
		}

		private void Update_Glyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj10, obj, null);
			}
		}

		private void Update_IconFont(FontFamily obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_FontFamily(obj10, obj, null);
			}
		}

		private void Update_FontIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj10, obj);
			}
		}

		private void Update_VectorIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, obj);
			}
		}

		private void Update_IconGeometry(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj12, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_RestorePointView_RestorePointView_obj3_BindingsWinRTTypeDetails))]
	private class SectionView_obj14_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISectionView_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
		[DebuggerNonUserCode]
		private class SectionView_obj14_BindingsTracking
		{
			private WeakReference<SectionView_obj14_Bindings> weakRefToBindingObj;

			public SectionView_obj14_BindingsTracking(SectionView_obj14_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<SectionView_obj14_Bindings>(obj);
			}

			public SectionView_obj14_Bindings TryGetBindingObject()
			{
				SectionView_obj14_Bindings target = null;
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
				SectionView_obj14_Bindings sectionView_obj14_Bindings = TryGetBindingObject();
				if (sectionView_obj14_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				ToolAction toolAction = sender as ToolAction;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (toolAction != null)
					{
						sectionView_obj14_Bindings.Update_StateNote(toolAction.StateNote, 1073741824);
					}
				}
				else if (propertyName == "StateNote" && toolAction != null)
				{
					sectionView_obj14_Bindings.Update_StateNote(toolAction.StateNote, 1073741824);
				}
			}

			public void UpdateChildListeners_(ToolAction obj)
			{
				SectionView_obj14_Bindings sectionView_obj14_Bindings = TryGetBindingObject();
				if (sectionView_obj14_Bindings != null)
				{
					if (sectionView_obj14_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)sectionView_obj14_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						sectionView_obj14_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private ToolAction dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj14;

		private TextBlock obj15;

		private TextBlock obj16;

		private TextBlock obj17;

		private FontIcon obj18;

		private Viewbox obj19;

		private Viewbox obj20;

		private FontIcon obj21;

		private Path obj22;

		private Path obj23;

		private SectionView_obj14_BindingsTracking bindingsTracking;

		public SectionView_obj14_Bindings()
		{
			bindingsTracking = new SectionView_obj14_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 14:
				obj14 = new WeakReference(target.As<Button>());
				break;
			case 15:
				obj15 = target.As<TextBlock>();
				break;
			case 16:
				obj16 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<TextBlock>();
				break;
			case 18:
				obj18 = target.As<FontIcon>();
				break;
			case 19:
				obj19 = target.As<Viewbox>();
				break;
			case 20:
				obj20 = target.As<Viewbox>();
				break;
			case 21:
				obj21 = target.As<FontIcon>();
				break;
			case 22:
				obj22 = target.As<Path>();
				break;
			case 23:
				obj23 = target.As<Path>();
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
					Button button = obj14.Target as Button;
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
				dataRoot = newDataRoot.As<ToolAction>();
				return true;
			}
			return false;
		}

		private void Update_(ToolAction obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_Key(obj.Key, phase);
					Update_Description(obj.Description, phase);
					Update_Title(obj.Title, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_StateNote(obj.StateNote, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Glyph(obj.Glyph, phase);
					Update_IconFont(obj.IconFont, phase);
					Update_GlyphVisibility(obj.GlyphVisibility, phase);
					Update_CustomIconVisibility(obj.CustomIconVisibility, phase);
					Update_VectorIconVisibility(obj.VectorIconVisibility, phase);
					Update_BadgeGlyph(obj.BadgeGlyph, phase);
					Update_BadgeFont(obj.BadgeFont, phase);
					Update_VectorGeometry(obj.VectorGeometry, phase);
					Update_IconGeometry(obj.IconGeometry, phase);
				}
			}
		}

		private void Update_Key(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj14.Target as Button != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj14.Target as Button, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				if (obj14.Target as Button != null)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj14.Target as Button, obj, null);
				}
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj17, obj, null);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				if (obj14.Target as Button != null)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj14.Target as Button, obj, null);
				}
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16, obj, null);
			}
		}

		private void Update_StateNote(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj15, obj, null);
			}
		}

		private void Update_Glyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj18, obj, null);
			}
		}

		private void Update_IconFont(FontFamily obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_FontFamily(obj18, obj, null);
			}
		}

		private void Update_GlyphVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj18, obj);
			}
		}

		private void Update_CustomIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj19, obj);
			}
		}

		private void Update_VectorIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj20, obj);
			}
		}

		private void Update_BadgeGlyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj21, obj, null);
			}
		}

		private void Update_BadgeFont(FontFamily obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_FontFamily(obj21, obj, null);
			}
		}

		private void Update_VectorGeometry(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj22, obj, null);
			}
		}

		private void Update_IconGeometry(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj23, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(YingLong_Shell_Views_SectionView_SectionView_obj1_BindingsWinRTTypeDetails))]
	private class SectionView_obj1_Bindings : IComponentConnector, ISectionView_Bindings
	{
		private SectionView dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private Path obj58;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 58)
			{
				obj58 = target.As<Path>();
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
				dataRoot = newDataRoot.As<SectionView>();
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

		private void Update_(SectionView obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_SettingsIconGeometry(obj.SettingsIconGeometry, phase);
			}
		}

		private void Update_SettingsIconGeometry(Geometry obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Path_Data(obj58, obj, null);
			}
		}
	}

	private static readonly string[] GroupGlyphs = new string[2] { "\ue3da", "\ue560" };

	private static int FeatureCount => ToolAction.All.Count() + 3 + 3 + 5 + 3;

	private bool _suppressSelection;

	private NavItem? _current;

	private bool _built;

	private bool _healthLoaded;

	private bool _compactNav;

	private string _version = string.Empty;

	private SysInfoView? _sysInfoPage;

	private StartupView? _startupPage;

	private CountdownView? _countdownPage;

	private BatteryView? _batteryPage;

	private TrayView? _trayPage;

	private HotkeyView? _hotkeyPage;

	private SettingsView? _settingsPage;

	private TogglesView? _tweaksPage;

	private TogglesView? _privacyPage;

	private NetDoctorView? _netDoctorPage;

	private NetworkPlusView? _networkPlusPage;

	private ServicesView? _servicesPage;

	private ProcsView? _procsPage;

	private DiagView? _diagPage;

	private TasksView? _tasksPage;

	private RestorePointView? _restorePage;

	private ReinstallView? _reinstallPage;

	private WindowsUpdateView? _updatePage;

	private HubPageView? _adjustHub;

	private HubPageView? _rescueHub;

	private HubPageView? _toolkitHub;

	private HubPageView? _maintainHub;

	private HubPageView? _hardwareHub;

	private int _adjustTab;

	private int _rescueTab;

	private int _toolkitTab;

	private int _maintainTab;

	private int _hardwareTab;

	private MainWindow? _host;

	private List<HealthItem>? _healthItems;

	private bool _healthExpanded;

	private Grid? _rootGrid;

	private Grid? _contentGrid;

	private StackPanel? _brandPanel;

	private FrameworkElement? _navSeparator;

	private Grid? _topBarHost;

	private ScrollViewer? _topNavScroller;

	private StackPanel? _topNavStack;

	private Button? _topSettingsButton;

	private Grid? _menuRailHost;

	private ScrollViewer? _menuNavScroller;

	private StackPanel? _menuNavStack;

	private Button? _menuSettingsButton;

	private Grid? _leftRailHost;

	private ScrollViewer? _leftNavScroller;

	private StackPanel? _leftNavStack;

	private FrameworkElement? _leftSettingsVisual;

	private NavChip? _leftSettingsChip;

	private NavChip? _topSettingsChip;

	private NavChip? _menuSettingsChip;

	private List<NavItem> _navItems = new List<NavItem>();

	private readonly List<NavChip> _topChips = new List<NavChip>();

	private readonly List<NavChip> _menuChips = new List<NavChip>();

	private readonly List<NavChip> _leftChips = new List<NavChip>();

	private ReorderDrag? _topDrag;

	private ReorderDrag? _menuDrag;

	private ReorderDrag? _leftDrag;

	private Button? _healthFixButton;

	private Button? _healthReportButton;

	private bool _healthBusy;

	private const string BalancedScheme = "381b4222-f694-41f0-9685-ff5bb260df2e";

	private static readonly Dictionary<string, (string Name, int Bit, string Desc)> AutoFixDefs = new Dictionary<string, (string, int, string)>
	{
		["icons"] = ("图标缓存", 1, "清理图标缓存并重启资源管理器"),
		["dns"] = ("DNS 缓存", 2, "刷新 DNS 解析缓存"),
		["net"] = ("网络协议栈", 4, "重置 Winsock 与 TCP/IP，重启后完全生效"),
		["power"] = ("电源方案", 8, "改回平衡电源方案"),
		["time"] = ("自动校时", 16, "重新启用时间服务并马上对时"),
	};

	private sealed class NavChip
	{
		public NavItem? Item { get; init; }

		public bool IsSettings { get; init; }

		public Button Button { get; init; } = null!;

		public FrameworkElement? Container { get; init; }

		public Border? Marker { get; init; }

		public TextBlock? Label { get; init; }

		public FrameworkElement? Icon { get; init; }

		public bool MenuMode { get; init; }

		public bool LeftMode { get; init; }

		public bool RawLabel { get; init; }
	}

	private bool _powerLoaded;

	private bool _powerBusy;

	private static readonly int[] MinuteChoices = new int[13]
	{
		0, 1, 2, 3, 5, 10, 15, 20, 30, 45,
		60, 120, 180
	};

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Grid NavHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ScrollViewer GroupScroller;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ContentPresenter PageHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border HealthCard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border PowerPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ItemsRepeater SectionRepeater;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock EmptyHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox AcSleepBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox DcSleepBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox AcVideoBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox DcVideoBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ComboBox SchemeBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock PowerStatus;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ScrollViewer HealthScroller;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HealthUndoHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button HealthExpandButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private StackPanel HealthRows;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button HealthUndoButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button HealthRunButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock HealthSummary;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button PaletteButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock PaletteButtonText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock PaletteKeyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SectionTitle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SectionCaption;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock ResultText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBox SearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Image BrandIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock BrandTitle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ListView Nav;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Border FooterCard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private Button SettingsEntry;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private TextBlock SettingsEntryText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	private ISectionView_Bindings Bindings;

	public Geometry SettingsIconGeometry => IconVectors.Get("\ue272");

	private SysInfoView SysInfoPanel => _sysInfoPage ?? (_sysInfoPage = new SysInfoView());

	private StartupView StartupPanel => _startupPage ?? (_startupPage = new StartupView());

	private BatteryView BatteryPanel => _batteryPage ?? (_batteryPage = new BatteryView());

	private TrayView TrayPanel => _trayPage ?? (_trayPage = new TrayView());

	private HotkeyView HotkeyPanel => _hotkeyPage ?? (_hotkeyPage = new HotkeyView());

	private TogglesView TweaksPanel => _tweaksPage ?? (_tweaksPage = new TogglesView(privacy: false));

	private TogglesView PrivacyPanel => _privacyPage ?? (_privacyPage = new TogglesView(privacy: true));

	private NetDoctorView NetDoctorPanel => _netDoctorPage ?? (_netDoctorPage = new NetDoctorView());

	private NetworkPlusView NetworkPlusPanel => _networkPlusPage ?? (_networkPlusPage = new NetworkPlusView());

	private ServicesView ServicesPanel => _servicesPage ?? (_servicesPage = new ServicesView());

	private ProcsView ProcsPanel => _procsPage ?? (_procsPage = new ProcsView());

	private DiagView DiagPanel => _diagPage ?? (_diagPage = new DiagView());

	private TasksView TasksPanel => _tasksPage ?? (_tasksPage = new TasksView());

	private RestorePointView RestorePanel => _restorePage ?? (_restorePage = new RestorePointView());

	private ReinstallView ReinstallPanel => _reinstallPage ?? (_reinstallPage = new ReinstallView());

	private WindowsUpdateView WindowsUpdatePanel => _updatePage ?? (_updatePage = new WindowsUpdateView());

	private HubPageView AdjustHub => _adjustHub ?? (_adjustHub = CreateAdjustHub());

	private HubPageView RescueHub => _rescueHub ?? (_rescueHub = CreateRescueHub());

	private HubPageView ToolkitHub => _toolkitHub ?? (_toolkitHub = CreateToolkitHub());

	private HubPageView MaintainHub => _maintainHub ?? (_maintainHub = CreateMaintainHub());

	private HubPageView HardwareHub => _hardwareHub ?? (_hardwareHub = CreateHardwareHub());

	private SettingsView SettingsPanel => _settingsPage ?? (_settingsPage = CreateSettingsPage());

	internal CountdownView Countdown
	{
		get
		{
			if ((object)_countdownPage == null)
			{
				_countdownPage = new CountdownView();
				_countdownPage.Host = _host;
			}
			return _countdownPage;
		}
	}

	internal MainWindow? Host
	{
		get
		{
			return _host;
		}
		set
		{
			_host = value;
			if ((object)_countdownPage != null)
			{
				_countdownPage.Host = value;
			}
			if ((object)_settingsPage != null)
			{
				_settingsPage.Host = value;
			}
		}
	}

	public SectionView()
	{
		InitializeComponent();
		BuildNav();
		Loaded += OnSectionViewLoaded;
		ActualThemeChanged += (FrameworkElement _, object _) =>
		{
			ApplyBrandIcon();
			UpdateTopNavSelection();
		};
		ApplyBrandIcon();
	}

	private bool _sectionViewLoaded;

	private void OnSectionViewLoaded(object sender, RoutedEventArgs e)
	{
		ApplyBrandIcon();
		if (_sectionViewLoaded)
		{
			return;
		}
		_sectionViewLoaded = true;
		SetupNavPlacementHost();
		SetupHealthCardExtras();
		ApplyNavPlacement();
	}

	private Brush ResourceBrush(string key, string? fallbackKey = null)
	{
		return OfficialTheme.Brush(ActualTheme == ElementTheme.Dark, key, fallbackKey);
	}

	private void SetupNavPlacementHost()
	{
		_rootGrid = Content as Grid;
		if (_rootGrid == null)
		{
			return;
		}
		_brandPanel = VisualTreeHelper.GetParent(BrandIcon) as StackPanel;
		_contentGrid = _brandPanel?.Parent as Grid;
		foreach (UIElement child in _rootGrid.Children)
		{
			if (child is Rectangle rectangle)
			{
				_navSeparator = rectangle;
			}
		}
		if (_rootGrid.RowDefinitions.Count == 0)
		{
			_rootGrid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			_rootGrid.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, GridUnitType.Star)
			});
		}
		foreach (UIElement child2 in _rootGrid.Children)
		{
			if (child2 is FrameworkElement frameworkChild)
			{
				Grid.SetRow(frameworkChild, 1);
			}
		}
		BuildTopBarHost();
		BuildMenuRailHost();
		BuildLeftRailHost();
		RepositionSearchBox();
		UpdateStaticNavLabels();
		BuildTopBarChips();
	}

	private void RepositionSearchBox()
	{
		if (SearchBox == null)
		{
			return;
		}
		if (Host != null)
		{
			Host.AttachSearchBoxToTitleBar(SearchBox);
			return;
		}
		if (_contentGrid == null)
		{
			return;
		}
		SearchBox.HorizontalAlignment = HorizontalAlignment.Center;
		SearchBox.VerticalAlignment = VerticalAlignment.Top;
		SearchBox.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
	}

	private static double NavScaleFactor
	{
		get
		{
			return SettingsService.NavSize switch
			{
				"large" => 1.2, 
				"custom" => SettingsService.NavCustomScale, 
				_ => 1.0, 
			};
		}
	}

	private static double TopNavScale => Math.Clamp(NavScaleFactor, 0.86, 1.0);

	private void BuildTopBarHost()
	{
		if (_rootGrid == null)
		{
			return;
		}
		double scale = TopNavScale;
		_topBarHost = new Grid
		{
			Visibility = Visibility.Collapsed,
			Height = Math.Round(48.0 * scale),
			Margin = new Thickness(0.0, -6.0, 0.0, 0.0)
		};
		_topBarHost.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		_topBarHost.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		_topNavScroller = new ScrollViewer
		{
			HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
			VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
			HorizontalScrollMode = ScrollMode.Enabled,
			VerticalScrollMode = ScrollMode.Disabled,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Padding = new Thickness(14.0, 0.0, 4.0, 0.0)
		};
		_topNavStack = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 0.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		_topNavScroller.Content = _topNavStack;
		_topDrag = new ReorderDrag(_topNavStack, _topNavScroller, CreateNavProxy, OnNavDropped);
		_topNavScroller.PointerWheelChanged += (object _, PointerRoutedEventArgs e) =>
		{
			int wheelDelta = e.GetCurrentPoint(_topNavScroller).Properties.MouseWheelDelta;
			double maxOffset = Math.Max(0.0, _topNavScroller.ScrollableWidth);
			if (wheelDelta != 0 && maxOffset > 0.0)
			{
				double next = Math.Clamp(_topNavScroller.HorizontalOffset - (double)wheelDelta * 0.5, 0.0, maxOffset);
				_topNavScroller.ChangeView(next, null, null, true);
				e.Handled = true;
			}
		};
		Grid.SetColumn(_topNavScroller, 0);
		_topBarHost.Children.Add(_topNavScroller);
		_topSettingsChip = CreateSettingsChip(menuMode: false, out FrameworkElement topSettingsVisual);
		_topSettingsButton = _topSettingsChip.Button;
		topSettingsVisual.Margin = new Thickness(Math.Round(4.0 * scale), 0.0, Math.Round(10.0 * scale), 0.0);
		Grid.SetColumn(topSettingsVisual, 1);
		_topBarHost.Children.Add(topSettingsVisual);
		Grid.SetRow(_topBarHost, 0);
		Grid.SetColumn(_topBarHost, 0);
		Grid.SetColumnSpan(_topBarHost, 3);
		_rootGrid.Children.Add(_topBarHost);
	}

	private void BuildMenuRailHost()
	{
		if (_rootGrid == null)
		{
			return;
		}
		double scale = NavScaleFactor;
		_menuRailHost = new Grid
		{
			Visibility = Visibility.Collapsed,
			Width = Math.Round(((Localization.Current == UiLanguage.English) ? 136.0 : 92.0) * scale)
		};
		_menuRailHost.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		_menuRailHost.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		_menuNavScroller = new ScrollViewer
		{
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
			HorizontalScrollMode = ScrollMode.Disabled,
			VerticalScrollMode = ScrollMode.Enabled,
			VerticalAlignment = VerticalAlignment.Stretch,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Padding = new Thickness(Math.Round(6.0 * scale), Math.Round(10.0 * scale), Math.Round(6.0 * scale), 0.0)
		};
		_menuNavStack = new StackPanel
		{
			Orientation = Orientation.Vertical,
			Spacing = Math.Max(0.0, Math.Round(scale)),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Top
		};
		_menuNavScroller.Content = _menuNavStack;
		_menuDrag = new ReorderDrag(_menuNavStack, _menuNavScroller, CreateNavProxy, OnNavDropped);
		Grid.SetRow(_menuNavScroller, 0);
		_menuRailHost.Children.Add(_menuNavScroller);
		_menuSettingsChip = CreateSettingsChip(menuMode: true, out FrameworkElement menuSettingsVisual);
		_menuSettingsButton = _menuSettingsChip.Button;
		menuSettingsVisual.HorizontalAlignment = HorizontalAlignment.Center;
		menuSettingsVisual.Margin = new Thickness(0.0, Math.Round(2.0 * scale), 0.0, Math.Round(6.0 * scale));
		Grid.SetRow(menuSettingsVisual, 1);
		_menuRailHost.Children.Add(menuSettingsVisual);
		Grid.SetRow(_menuRailHost, 1);
		Grid.SetColumn(_menuRailHost, 0);
		_rootGrid.Children.Add(_menuRailHost);
	}

	private void BuildLeftRailHost()
	{
		if (_rootGrid == null)
		{
			return;
		}
		_leftRailHost = new Grid
		{
			Visibility = Visibility.Collapsed
		};
		_leftRailHost.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		_leftRailHost.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		_leftNavScroller = new ScrollViewer
		{
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
			HorizontalScrollMode = ScrollMode.Disabled,
			VerticalScrollMode = ScrollMode.Enabled,
			VerticalAlignment = VerticalAlignment.Stretch,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		_leftNavStack = new StackPanel
		{
			Orientation = Orientation.Vertical,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Top
		};
		_leftNavScroller.Content = _leftNavStack;
		_leftDrag = new ReorderDrag(_leftNavStack, _leftNavScroller, CreateNavProxy, OnNavDropped);
		Grid.SetRow(_leftNavScroller, 0);
		_leftRailHost.Children.Add(_leftNavScroller);
		Grid.SetRow(_leftRailHost, 1);
		Grid.SetColumn(_leftRailHost, 0);
		_rootGrid.Children.Add(_leftRailHost);
	}

	private static Button CreateFlatButton(object content, CornerRadius cornerRadius, Thickness padding)
	{
		Button button = new Button
		{
			Content = content,
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
			BorderThickness = new Thickness(0.0),
			CornerRadius = cornerRadius,
			Padding = padding,
			HorizontalContentAlignment = HorizontalAlignment.Center,
			VerticalContentAlignment = VerticalAlignment.Center
		};
		Brush transparent = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		button.Resources["ButtonBackground"] = transparent;
		button.Resources["ButtonBackgroundPointerOver"] = transparent;
		button.Resources["ButtonBackgroundPressed"] = transparent;
		button.Resources["ButtonBorderBrush"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		button.Resources["ButtonBorderBrushPointerOver"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		button.Resources["ButtonBorderBrushPressed"] = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		return button;
	}

	private NavChip CreateSettingsChip(bool menuMode, out FrameworkElement visual)
	{
		double scale = NavScaleFactor;
		double menuButtonWidth = Math.Round(((Localization.Current == UiLanguage.English) ? 124.0 : 80.0) * scale);
		double menuButtonHeight = Math.Round(48.0 * scale);
		double menuOuterHeight = Math.Round(50.0 * scale);
		double menuIconSize = Math.Round(20.0 * scale);
		double menuLabelFont = 11.5 * scale;
		double menuGap = 2.0 * scale;
		double menuRadius = Math.Round(9.0 * scale);
		double topButtonWidth = Math.Round(38.0 * scale);
		double topButtonHeight = Math.Round(36.0 * scale);
		double topIconSize = Math.Round(18.0 * scale);
		double topGap = 4.0 * scale;
		double topRadius = Math.Round(6.0 * scale);
		StackPanel content = new StackPanel
		{
			Orientation = (menuMode ? Orientation.Vertical : Orientation.Horizontal),
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center,
			Spacing = (menuMode ? menuGap : topGap)
		};
		Path icon = new Path
		{
			Data = SettingsIconGeometry,
			Width = (menuMode ? menuIconSize : topIconSize),
			Height = (menuMode ? menuIconSize : topIconSize),
			Stretch = Stretch.Uniform,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		content.Children.Add(icon);
		TextBlock label = null;
		if (menuMode)
		{
			label = new TextBlock
			{
				Text = Localization.T("设置"),
				FontSize = menuLabelFont,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				TextTrimming = TextTrimming.CharacterEllipsis
			};
			content.Children.Add(label);
		}
		Button button = CreateFlatButton(content, (menuMode ? new CornerRadius(menuRadius) : new CornerRadius(topRadius)), (menuMode ? new Thickness(4.0) : new Thickness(0.0)));
		if (menuMode)
		{
			button.Width = menuButtonWidth;
			button.Height = menuButtonHeight;
			button.HorizontalAlignment = HorizontalAlignment.Center;
		}
		else
		{
			button.Width = topButtonWidth;
			button.Height = topButtonHeight;
			button.HorizontalAlignment = HorizontalAlignment.Center;
			button.VerticalAlignment = VerticalAlignment.Center;
		}
		ToolTipService.SetToolTip(button, Localization.T("设置"));
		AutomationProperties.SetName(button, Localization.T("设置"));
		button.Click += delegate
		{
			SelectPage(NavPage.Settings);
		};
		if (menuMode)
		{
			Grid outer = new Grid
			{
				Width = menuButtonWidth,
				Height = menuOuterHeight
			};
			outer.Children.Add(button);
			Border marker = new Border
			{
				Width = Math.Max(3.0, Math.Round(3.0 * scale)),
				Height = Math.Round(24.0 * scale),
				CornerRadius = new CornerRadius(1.5),
				Background = ResourceBrush("AccentFillColorDefaultBrush"),
				HorizontalAlignment = HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(1.0, 0.0, 0.0, 0.0),
				Visibility = Visibility.Collapsed,
				IsHitTestVisible = false
			};
			outer.Children.Add(marker);
			visual = outer;
			return new NavChip
			{
				IsSettings = true,
				Button = button,
				Marker = marker,
				Label = label,
				Icon = icon,
				MenuMode = true
			};
		}
		visual = button;
		return new NavChip
		{
			IsSettings = true,
			Button = button,
			Label = null,
			Icon = icon,
			MenuMode = false
		};
	}

	private void BuildTopBarChips()
	{
		if (_topNavStack == null || _menuNavStack == null)
		{
			return;
		}
		_topNavStack.Children.Clear();
		_menuNavStack.Children.Clear();
		_topChips.Clear();
		_menuChips.Clear();
		_topDrag?.Reset();
		_menuDrag?.Reset();
		foreach (NavItem navItem in _navItems)
		{
			AddNavChip(navItem, menuMode: false);
			AddNavChip(navItem, menuMode: true);
		}
		if (_topSettingsChip != null)
		{
			_topChips.Add(_topSettingsChip);
		}
		if (_menuSettingsChip != null)
		{
			_menuChips.Add(_menuSettingsChip);
		}
		UpdateTopNavSelection();
	}

	private static string ShortTopNavLabel(string title)
	{
		return title switch
		{
			"Power & startup" => "Power", 
			"Desktop & tools" => "Desktop", 
			"Settings & privacy" => "Privacy", 
			"Network & battery" => "Network", 
			"Hardware & Reinstall" => "Hardware", 
			"Startup items" => "Startup", 
			"System maintenance" => "Maintenance", 
			"Quick Settings" => "Quick", 
			_ => title, 
		};
	}

	private void AddNavChip(NavItem item, bool menuMode)
	{
		double scale = (menuMode ? NavScaleFactor : TopNavScale);
		double menuButtonWidth = Math.Round(((Localization.Current == UiLanguage.English) ? 124.0 : 80.0) * scale);
		double menuButtonHeight = Math.Round(48.0 * scale);
		double menuOuterHeight = Math.Round(50.0 * scale);
		double menuIconSize = Math.Round(22.0 * scale);
		double menuFontSize = 11.5 * scale;
		double menuGap = 2.0 * scale;
		double menuRadius = Math.Round(9.0 * scale);
		double topOuterHeight = Math.Round(46.0 * scale);
		double topButtonHeight = Math.Round(36.0 * scale);
		Thickness topPadding = new Thickness(Math.Round(7.0 * scale), Math.Round(6.0 * scale), Math.Round(7.0 * scale), Math.Round(6.0 * scale));
		double topIconSize = Math.Round(18.0 * scale);
		double topFontSize = 13.5 * scale;
		double topGap = 4.0 * scale;
		double topRadius = Math.Round(6.0 * scale);
		StackPanel content = new StackPanel
		{
			Orientation = (menuMode ? Orientation.Vertical : Orientation.Horizontal),
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center,
			Spacing = (menuMode ? menuGap : topGap)
		};
		FrameworkElement icon = CreateNavChipIcon(item, (menuMode ? menuIconSize : topIconSize));
		content.Children.Add(icon);
		string shortTopLabel = (!menuMode && Localization.Current == UiLanguage.English) ? ShortTopNavLabel(item.Title) : item.Title;
		bool rawLabel = shortTopLabel != item.Title;
		TextBlock label = new TextBlock
		{
			Text = shortTopLabel,
			Tag = (rawLabel ? "raw" : null),
			FontSize = (menuMode ? menuFontSize : topFontSize),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis,
			TextWrapping = TextWrapping.NoWrap
		};
		content.Children.Add(label);
		Button button = CreateFlatButton(content, (menuMode ? new CornerRadius(menuRadius) : new CornerRadius(topRadius)), (menuMode ? new Thickness(4.0) : topPadding));
		button.Tag = item;
		if (!menuMode && Localization.Current == UiLanguage.English)
		{
			ToolTipService.SetToolTip(button, item.Title);
		}
		if (menuMode)
		{
			button.Width = menuButtonWidth;
			button.Height = menuButtonHeight;
			button.HorizontalAlignment = HorizontalAlignment.Center;
		}
		else
		{
			button.Height = topButtonHeight;
			button.HorizontalAlignment = HorizontalAlignment.Center;
			button.VerticalAlignment = VerticalAlignment.Center;
		}
		button.Click += delegate
		{
			ActivateNavItem(item);
		};
		Border marker = new Border
		{
			Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
			Visibility = Visibility.Collapsed,
			IsHitTestVisible = false
		};
		Grid outer = new Grid();
		if (menuMode)
		{
			outer.Width = menuButtonWidth;
			outer.Height = menuOuterHeight;
			outer.Children.Add(button);
			marker.Width = Math.Max(3.0, Math.Round(3.0 * scale));
			marker.Height = Math.Round(24.0 * scale);
			marker.CornerRadius = new CornerRadius(1.5);
			marker.HorizontalAlignment = HorizontalAlignment.Left;
			marker.VerticalAlignment = VerticalAlignment.Center;
			marker.Margin = new Thickness(1.0, 0.0, 0.0, 0.0);
			outer.Children.Add(marker);
			_menuNavStack.Children.Add(outer);
		}
		else
		{
			outer.Height = topOuterHeight;
			outer.RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(1.0, GridUnitType.Star)
			});
			outer.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			outer.Children.Add(button);
			marker.Width = Math.Round(18.0 * scale);
			marker.Height = Math.Max(2.0, Math.Round(2.0 * scale));
			marker.CornerRadius = new CornerRadius(1.0);
			marker.HorizontalAlignment = HorizontalAlignment.Center;
			marker.VerticalAlignment = VerticalAlignment.Bottom;
			Grid.SetRow(marker, 1);
			outer.Children.Add(marker);
			_topNavStack.Children.Add(outer);
		}
		NavChip chip = new NavChip
		{
			Item = item,
			IsSettings = false,
			Button = button,
			Container = outer,
			Marker = marker,
			Label = label,
			Icon = icon,
			MenuMode = menuMode,
			RawLabel = rawLabel
		};
		if (menuMode)
		{
			_menuChips.Add(chip);
			_menuDrag?.Attach(item.Key, button, outer, allowDrag: true);
		}
		else
		{
			_topChips.Add(chip);
			_topDrag?.Attach(item.Key, button, outer, allowDrag: true);
		}
	}

	private static FrameworkElement CreateNavChipIcon(NavItem item, double size)
	{
		Geometry? geometry = item.IconGeometry;
		if (geometry != null)
		{
			return new Path
			{
				Data = geometry,
				Width = size,
				Height = size,
				Stretch = Stretch.Uniform,
				VerticalAlignment = VerticalAlignment.Center
			};
		}
		return new FontIcon
		{
			Glyph = item.Glyph,
			FontFamily = item.IconFont,
			FontSize = size,
			VerticalAlignment = VerticalAlignment.Center
		};
	}

	private void ApplyLeftRailLayout()
	{
		if (_leftRailHost == null || _leftNavScroller == null || _leftNavStack == null)
		{
			return;
		}
		bool iconOnly = _compactNav;
		double scale = NavScaleFactor;
		bool english = (Localization.Current == UiLanguage.English);
		_leftRailHost.Width = (iconOnly ? 52.0 : Math.Round((english ? 172.0 : 136.0) * scale));
		if (iconOnly)
		{
			_leftNavScroller.Padding = new Thickness(8.0, 8.0, 8.0, 8.0);
			_leftNavStack.Spacing = 2.0;
		}
		else
		{
			_leftNavScroller.Padding = new Thickness(Math.Round(10.0 * scale), Math.Round(8.0 * scale), Math.Round(2.0 * scale), 0.0);
			_leftNavStack.Spacing = Math.Round(2.0 * scale);
		}
		BuildLeftRailChips();
	}

	private void BuildLeftRailChips()
	{
		if (_leftNavStack == null || _leftRailHost == null)
		{
			return;
		}
		bool iconOnly = _compactNav;
		double scale = NavScaleFactor;
		_leftNavStack.Children.Clear();
		_leftChips.Clear();
		_leftDrag?.Reset();
		if (_leftSettingsVisual != null)
		{
			_leftRailHost.Children.Remove(_leftSettingsVisual);
			_leftSettingsVisual = null;
		}
		_leftSettingsChip = null;
		foreach (NavItem navItem in _navItems)
		{
			AddLeftNavChip(navItem, iconOnly, scale);
		}
		_leftSettingsChip = CreateLeftSettingsChip(iconOnly, scale, out FrameworkElement settingsVisual);
		_leftSettingsVisual = settingsVisual;
		_leftChips.Add(_leftSettingsChip);
		Grid.SetRow(settingsVisual, 1);
		Grid.SetColumn(settingsVisual, 0);
		_leftRailHost.Children.Add(settingsVisual);
		UpdateStaticNavLabels();
		UpdateTopNavSelection();
	}

	private void AddLeftNavChip(NavItem item, bool iconOnly, double scale)
	{
		double iconSize = (iconOnly ? 18.0 : Math.Round(19.0 * scale));
		double fontSize = 14.0 * scale;
		double gap = Math.Round(10.0 * scale);
		double height = (iconOnly ? 36.0 : Math.Round(36.0 * scale));
		double radius = Math.Round(6.0 * scale);
		Thickness padding = (iconOnly ? new Thickness(0.0) : new Thickness(Math.Round(12.0 * scale), 0.0, Math.Round(8.0 * scale), 0.0));
		StackPanel content = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = (iconOnly ? HorizontalAlignment.Center : HorizontalAlignment.Left),
			Spacing = (iconOnly ? 0.0 : gap)
		};
		FrameworkElement icon = CreateNavChipIcon(item, iconSize);
		content.Children.Add(icon);
		TextBlock label = null;
		if (!iconOnly)
		{
			label = new TextBlock
			{
				Text = item.Title,
				FontSize = fontSize,
				HorizontalAlignment = HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Center,
				TextTrimming = TextTrimming.CharacterEllipsis,
				TextWrapping = TextWrapping.NoWrap
			};
			content.Children.Add(label);
		}
		Button button = CreateFlatButton(content, new CornerRadius(radius), padding);
		button.Tag = item;
		button.Height = height;
		button.HorizontalAlignment = HorizontalAlignment.Stretch;
		button.VerticalAlignment = VerticalAlignment.Center;
		button.HorizontalContentAlignment = (iconOnly ? HorizontalAlignment.Center : HorizontalAlignment.Left);
		button.VerticalContentAlignment = VerticalAlignment.Center;
		button.Click += delegate
		{
			ActivateNavItem(item);
		};
		Grid outer = new Grid
		{
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		outer.Children.Add(button);
		NavChip chip = new NavChip
		{
			Item = item,
			IsSettings = false,
			Button = button,
			Container = outer,
			Label = label,
			Icon = icon,
			LeftMode = true
		};
		_leftChips.Add(chip);
		_leftNavStack.Children.Add(outer);
		_leftDrag?.Attach(item.Key, button, outer, allowDrag: true);
	}

	private FrameworkElement CreateNavProxy(string key)
	{
		NavItem? item = _navItems.FirstOrDefault((NavItem n) => n.Key == key);
		StackPanel panel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 7.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		if (item != null)
		{
			FrameworkElement icon = CreateNavChipIcon(item, 16.0);
			Color accentColor = ThemeService.AccentColor(ThemeService.IsLight());
			if (icon is Path path)
			{
				path.Fill = new SolidColorBrush(accentColor);
			}
			else if (icon is FontIcon fontIcon)
			{
				fontIcon.Foreground = new SolidColorBrush(accentColor);
			}
			panel.Children.Add(icon);
			panel.Children.Add(new TextBlock
			{
				Text = item.Title,
				FontSize = 13.5,
				FontWeight = FontWeights.SemiBold,
				Foreground = OfficialTheme.Brush(ActualTheme == ElementTheme.Dark, "TextFillColorPrimaryBrush", "TextFillColorPrimary"),
				VerticalAlignment = VerticalAlignment.Center
			});
		}
		return panel;
	}

	private void OnNavDropped(List<string> keys)
	{
		SettingsService.SetNavOrder(keys);
		List<NavItem> reordered = new List<NavItem>();
		foreach (string key in keys)
		{
			NavItem? found = _navItems.FirstOrDefault((NavItem n) => n.Key == key);
			if (found != null)
			{
				reordered.Add(found);
			}
		}
		foreach (NavItem item in _navItems)
		{
			if (!reordered.Contains(item))
			{
				reordered.Add(item);
			}
		}
		_navItems = reordered;
		BuildTopBarChips();
		BuildLeftRailChips();
		UpdateTopNavSelection();
	}

	private NavChip CreateLeftSettingsChip(bool iconOnly, double scale, out FrameworkElement visual)
	{
		double iconSize = (iconOnly ? 18.0 : Math.Round(19.0 * scale));
		double fontSize = 14.0 * scale;
		double gap = Math.Round(10.0 * scale);
		double height = (iconOnly ? 36.0 : Math.Round(36.0 * scale));
		double radius = Math.Round(6.0 * scale);
		Thickness padding = (iconOnly ? new Thickness(0.0) : new Thickness(Math.Round(12.0 * scale), 0.0, Math.Round(8.0 * scale), 0.0));
		StackPanel content = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = (iconOnly ? HorizontalAlignment.Center : HorizontalAlignment.Left),
			Spacing = (iconOnly ? 0.0 : gap)
		};
		Path icon = new Path
		{
			Data = SettingsIconGeometry,
			Width = iconSize,
			Height = iconSize,
			Stretch = Stretch.Uniform,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		content.Children.Add(icon);
		TextBlock label = null;
		if (!iconOnly)
		{
			label = new TextBlock
			{
				Text = Localization.T("设置"),
				FontSize = fontSize,
				HorizontalAlignment = HorizontalAlignment.Left,
				VerticalAlignment = VerticalAlignment.Center,
				TextTrimming = TextTrimming.CharacterEllipsis
			};
			content.Children.Add(label);
		}
		Button button = CreateFlatButton(content, new CornerRadius(radius), padding);
		button.Height = height;
		button.HorizontalAlignment = HorizontalAlignment.Stretch;
		button.HorizontalContentAlignment = (iconOnly ? HorizontalAlignment.Center : HorizontalAlignment.Left);
		button.VerticalContentAlignment = VerticalAlignment.Center;
		ToolTipService.SetToolTip(button, Localization.T("设置"));
		AutomationProperties.SetName(button, Localization.T("设置"));
		button.Click += delegate
		{
			SelectPage(NavPage.Settings);
		};
		Border wrapper = new Border
		{
			Child = button,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			Margin = (iconOnly ? new Thickness(8.0, 2.0, 8.0, 8.0) : new Thickness(Math.Round(10.0 * scale), Math.Round(2.0 * scale), Math.Round(2.0 * scale), Math.Round(10.0 * scale)))
		};
		visual = wrapper;
		return new NavChip
		{
			IsSettings = true,
			Button = button,
			Label = label,
			Icon = icon,
			LeftMode = true
		};
	}

	private void ActivateNavItem(NavItem item)
	{
		if (_topDrag?.ConsumeSuppressedClick() == true || _menuDrag?.ConsumeSuppressedClick() == true || _leftDrag?.ConsumeSuppressedClick() == true)
		{
			return;
		}
		_suppressSelection = true;
		Nav.SelectedItem = item;
		_suppressSelection = false;
		_current = item;
		ShowPage(item);
	}

	private static bool ChipMatches(NavChip chip, NavItem? current)
	{
		if (chip.IsSettings || current == null)
		{
			return false;
		}
		NavItem? item = chip.Item;
		if (item == null || item.Page != current.Page)
		{
			return false;
		}
		if (item.Page == NavPage.Group)
		{
			return item.GroupIndex == current.GroupIndex;
		}
		return true;
	}

	private void UpdateTopNavSelection()
	{
		bool settingsActive = _current?.Page == NavPage.Settings;
		bool dark = ActualTheme == ElementTheme.Dark;
		Brush accent = ThemeService.AccentBrush(!dark);
		Brush primary = OfficialTheme.Brush(dark, "TextFillColorPrimaryBrush", "TextFillColorPrimary");
		Brush transparent = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
		UpdateNavChips(_topChips, settingsActive, accent, primary, transparent);
		UpdateNavChips(_menuChips, settingsActive, accent, primary, transparent);
		UpdateNavChips(_leftChips, settingsActive, accent, primary, transparent);
		EnsureTopChipVisible();
		if (_topBarHost != null)
		{
			_topBarHost.Background = transparent;
		}
	}

	private void EnsureTopChipVisible()
	{
		if (_topNavScroller == null || _topNavStack == null || !_topNavScroller.IsLoaded)
		{
			return;
		}
		NavChip selected = _topChips.FirstOrDefault((NavChip c) => !c.IsSettings && ChipMatches(c, _current));
		if (selected?.Container == null)
		{
			return;
		}
		FrameworkElement target = selected.Container;
		DispatcherQueue.TryEnqueue(() =>
		{
			try
			{
				if (!target.IsLoaded || _topNavScroller.ScrollableWidth <= 0.5)
				{
					return;
				}
				double left = target.TransformToVisual(_topNavStack).TransformPoint(default).X;
				double viewport = _topNavScroller.ViewportWidth;
				if (left < _topNavScroller.HorizontalOffset || left + target.ActualWidth > _topNavScroller.HorizontalOffset + viewport)
				{
					double desired = left - Math.Max(0.0, (viewport - target.ActualWidth) * 0.5);
					double max = Math.Max(0.0, _topNavScroller.ScrollableWidth);
					_topNavScroller.ChangeView(Math.Clamp(desired, 0.0, max), null, null, false);
				}
			}
			catch
			{
			}
		});
	}

	private void UpdateNavChips(List<NavChip> chips, bool settingsActive, Brush accent, Brush primary, Brush transparent)
	{
		foreach (NavChip chip in chips)
		{
			bool selected = (chip.IsSettings ? settingsActive : ChipMatches(chip, _current));
			if (chip.Marker != null)
			{
				chip.Marker.Background = transparent;
				chip.Marker.Visibility = Visibility.Collapsed;
			}
			Brush foreground = (selected ? accent : primary);
			if (chip.Label != null)
			{
				chip.Label.Foreground = foreground;
				chip.Label.FontWeight = (selected ? FontWeights.SemiBold : FontWeights.Normal);
				chip.Label.Tag = (chip.RawLabel ? (selected ? "yl-accent-raw" : "raw") : (selected ? "yl-accent" : null));
			}
			if (chip.Icon != null)
			{
				ApplyNavIconBrush(chip.Icon, foreground);
				chip.Icon.Tag = (selected ? "yl-accent" : null);
			}
			chip.Button.Resources["ButtonBackground"] = transparent;
			chip.Button.Resources["ButtonBackgroundPointerOver"] = transparent;
			chip.Button.Resources["ButtonBackgroundPressed"] = transparent;
			chip.Button.Background = transparent;
		}
	}

	private static void ApplyNavIconBrush(FrameworkElement icon, Brush brush)
	{
		if (icon is Path path)
		{
			path.Fill = brush;
		}
		else if (icon is FontIcon fontIcon)
		{
			fontIcon.Foreground = brush;
		}
	}

	internal void ApplyNavSize()
	{
		if (_rootGrid == null || _topBarHost == null || _menuRailHost == null)
		{
			return;
		}
		_rootGrid.Children.Remove(_topBarHost);
		_rootGrid.Children.Remove(_menuRailHost);
		if (_leftRailHost != null)
		{
			_rootGrid.Children.Remove(_leftRailHost);
			_leftRailHost = null;
		}
		_topBarHost = null;
		_menuRailHost = null;
		_topNavScroller = null;
		_menuNavScroller = null;
		_topNavStack = null;
		_menuNavStack = null;
		_topDrag = null;
		_menuDrag = null;
		_leftDrag = null;
		_leftNavScroller = null;
		_leftNavStack = null;
		_leftSettingsVisual = null;
		_topSettingsChip = null;
		_menuSettingsChip = null;
		_leftSettingsChip = null;
		_topSettingsButton = null;
		_menuSettingsButton = null;
		_topChips.Clear();
		_menuChips.Clear();
		_leftChips.Clear();
		BuildTopBarHost();
		BuildMenuRailHost();
		BuildLeftRailHost();
		BuildTopBarChips();
		UpdateStaticNavLabels();
		ApplyNavPlacement();
	}

	internal void ApplyNavPlacement()
	{
		if (_topBarHost == null || _menuRailHost == null || _leftRailHost == null || _rootGrid == null || _brandPanel == null || _contentGrid == null)
		{
			return;
		}
		string mode = SettingsService.NavPlacement;
		bool top = mode == "top";
		bool menu = mode == "menu";
		bool left = !top && !menu;
		NavHost.Visibility = Visibility.Collapsed;
		if (_navSeparator != null)
		{
			_navSeparator.Visibility = (left ? Visibility.Visible : Visibility.Collapsed);
		}
		_brandPanel.Visibility = Visibility.Collapsed;
		_topBarHost.Visibility = (top ? Visibility.Visible : Visibility.Collapsed);
		_menuRailHost.Visibility = (menu ? Visibility.Visible : Visibility.Collapsed);
		_leftRailHost.Visibility = (left ? Visibility.Visible : Visibility.Collapsed);
		Grid.SetRow(_contentGrid, 1);
		if (left)
		{
			Grid.SetColumn(_contentGrid, 2);
			Grid.SetColumnSpan(_contentGrid, 1);
			ApplyNavMode(_compactNav);
		}
		else if (top)
		{
			Grid.SetColumn(_contentGrid, 0);
			Grid.SetColumnSpan(_contentGrid, 3);
		}
		else
		{
			Grid.SetColumn(_contentGrid, 2);
			Grid.SetColumnSpan(_contentGrid, 1);
		}
		_host?.SetNavToggleVisible(left);
		UpdateTopNavSelection();
	}

	private void ApplyBrandIcon()
	{
		bool light = ThemeService.IsLight();
		BrandIcon.Source = new BitmapImage(ThemeService.BrandGlyphUri(light));
	}

	private void UpdateStaticNavLabels()
	{
		string settingsText = Localization.T("设置");
		if (_topSettingsChip != null)
		{
			ToolTipService.SetToolTip(_topSettingsChip.Button, settingsText);
			AutomationProperties.SetName(_topSettingsChip.Button, settingsText);
		}
		if (_menuSettingsChip != null)
		{
			ToolTipService.SetToolTip(_menuSettingsChip.Button, settingsText);
			AutomationProperties.SetName(_menuSettingsChip.Button, settingsText);
			if (_menuSettingsChip.Label != null)
			{
				_menuSettingsChip.Label.Text = settingsText;
			}
		}
		if (_leftSettingsChip != null)
		{
			ToolTipService.SetToolTip(_leftSettingsChip.Button, settingsText);
			AutomationProperties.SetName(_leftSettingsChip.Button, settingsText);
			if (_leftSettingsChip.Label != null)
			{
				_leftSettingsChip.Label.Text = settingsText;
			}
		}
	}

	internal void ToggleNav()
	{
		ApplyNavMode(!_compactNav);
	}

	private void ApplyNavMode(bool compact)
	{
		_compactNav = compact;
		if (SettingsService.NavPlacement != "left")
		{
			return;
		}
		ApplyLeftRailLayout();
	}

	private HubPageView CreateAdjustHub()
	{
		HubPageView hubPageView = new HubPageView();
		hubPageView.TabChanged += (int index) =>
		{
			_adjustTab = index;
			if (index == 2)
			{
				_updatePage?.RefreshNow();
			}
		};
		hubPageView.Setup("常用与隐私", string.Empty, _adjustTab, ("常用设置", () => Adopt(TweaksPanel)), ("隐私与推荐", () => Adopt(PrivacyPanel)), ("Windows 更新", () => Adopt(WindowsUpdatePanel)));
		return hubPageView;
	}

	private HubPageView CreateRescueHub()
	{
		HubPageView hubPageView = new HubPageView();
		hubPageView.TabChanged += (int index) =>
		{
			_rescueTab = index;
		};
		hubPageView.Setup("上网与电池", string.Empty, _rescueTab, ("上网急救", () => Adopt(NetDoctorPanel)), ("网络进阶", () => Adopt(NetworkPlusPanel)), ("电池健康", () => Adopt(BatteryPanel)));
		return hubPageView;
	}

	private HubPageView CreateMaintainHub()
	{
		HubPageView hubPageView = new HubPageView();
		hubPageView.TabChanged += (int index) =>
		{
			_maintainTab = index;
		};
		hubPageView.Setup("系统维护", string.Empty, _maintainTab, ("错误日志", () => Adopt(DiagPanel)), ("计划任务", () => Adopt(TasksPanel)), ("还原点", () => Adopt(RestorePanel)), ("服务管理", () => Adopt(ServicesPanel)), ("进程与连接", () => Adopt(ProcsPanel)));
		return hubPageView;
	}

	private HubPageView CreateToolkitHub()
	{
		HubPageView hubPageView = new HubPageView();
		hubPageView.TabChanged += (int index) =>
		{
			_toolkitTab = index;
		};
		hubPageView.Setup("快捷设定", string.Empty, _toolkitTab, ("倒计时", () => Adopt(Countdown)), ("托盘操作", () => Adopt(TrayPanel)), ("全局热键", () => Adopt(HotkeyPanel)));
		return hubPageView;
	}

	private HubPageView CreateHardwareHub()
	{
		HubPageView hubPageView = new HubPageView();
		hubPageView.TabChanged += (int index) =>
		{
			_hardwareTab = index;
		};
		hubPageView.Setup("硬件与重装", string.Empty, _hardwareTab, ("硬件信息", () => Adopt(SysInfoPanel)), ("重装清单", () => Adopt(ReinstallPanel)));
		return hubPageView;
	}

	private static FrameworkElement Adopt(FrameworkElement page)
	{
		if (page is SysInfoView sysInfoView)
		{
			sysInfoView.HideOwnTitle();
		}
		if (page is ReinstallView reinstallView)
		{
			reinstallView.HideOwnTitle();
		}
		if (page is ProcsView procsView)
		{
			procsView.HideOwnTitle();
			return page;
		}
		if (!(page is TogglesView togglesView))
		{
			if (!(page is WindowsUpdateView windowsUpdateView))
			{
				if (!(page is NetDoctorView netDoctorView))
				{
					if (!(page is BatteryView batteryView))
					{
						if (!(page is CountdownView countdownView))
						{
							if (!(page is TrayView trayView))
							{
								if (!(page is HotkeyView hotkeyView))
								{
									if (!(page is NetworkPlusView networkPlusView))
									{
										if (!(page is DiagView diagView))
										{
											if (!(page is TasksView tasksView))
											{
												if (page is RestorePointView restorePointView)
												{
													restorePointView.HideOwnTitle();
												}
											}
											else
											{
												tasksView.HideOwnTitle();
											}
										}
										else
										{
											diagView.HideOwnTitle();
										}
									}
									else
									{
										networkPlusView.HideOwnTitle();
									}
								}
								else
								{
									hotkeyView.HideOwnTitle();
								}
							}
							else
							{
								trayView.HideOwnTitle();
							}
						}
						else
						{
							countdownView.HideOwnTitle();
						}
					}
					else
					{
						batteryView.HideOwnTitle();
					}
				}
				else
				{
					netDoctorView.HideOwnTitle();
				}
			}
			else
			{
				windowsUpdateView.HideOwnTitle();
			}
		}
		else
		{
			togglesView.HideOwnTitle();
		}
		return page;
	}

	private SettingsView CreateSettingsPage()
	{
		SettingsView settingsView = new SettingsView();
		settingsView.Host = _host;
		if (_version.Length > 0)
		{
			settingsView.SetVersion(_version);
		}
		return settingsView;
	}

	private void BuildNav()
	{
		_navItems = CreateNavItems();
		Nav.ItemsSource = _navItems;
		Loaded += (object _, RoutedEventArgs _) =>
		{
			if (!_built)
			{
				_built = true;
				SelectFirst();
			}
		};
	}

	private static List<NavItem> CreateNavItems()
	{
		List<NavItem> list = new List<NavItem>
		{
			new NavItem("概览中心", "\ue2c2", NavPage.Home, -1, null, "home")
		};
		for (int i = 0; i < ToolAction.Groups.Count; i++)
		{
			list.Add(new NavItem(ToolAction.Groups[i].Title, GroupGlyphs[i % GroupGlyphs.Length], NavPage.Group, i, null, "group:" + i));
		}
		list.Add(new NavItem("常用与隐私", "\ue434", NavPage.Adjust, -1, null, "adjust"));
		list.Add(new NavItem("上网与电池", "\ue4ea", NavPage.Rescue, -1, null, "rescue"));
		list.Add(new NavItem("硬件与重装", "\ue610", NavPage.SysInfo, -1, null, "sysinfo"));
		list.Add(new NavItem(ToolAction.StartupItems.Title, "\ue3fe", NavPage.Startup, -1, null, "startup"));
		list.Add(new NavItem("系统维护", "\ue5d4", NavPage.Maintain, -1, null, "maintain"));
		list.Add(new NavItem("快捷设定", "\ue00c", NavPage.Toolkit, -1, null, "toolkit"));
		IReadOnlyList<string> navOrder = SettingsService.NavOrder;
		if (navOrder.Count > 0)
		{
			list = list.OrderBy(delegate(NavItem item)
			{
				int num = -1;
				for (int j = 0; j < navOrder.Count; j++)
				{
					if (navOrder[j] == item.Key)
					{
						num = j;
						break;
					}
				}
				return (num < 0) ? int.MaxValue : num;
			}).ToList();
		}
		return list;
	}

	internal static List<(string Key, string LabelKey)> NavOrderCatalog()
	{
		List<(string, string)> list = new List<(string, string)> { ("home", "概览中心") };
		for (int i = 0; i < ToolAction.Groups.Count; i++)
		{
			list.Add(("group:" + i, ToolAction.Groups[i].Title));
		}
		list.Add(("adjust", "常用与隐私"));
		list.Add(("rescue", "上网与电池"));
		list.Add(("sysinfo", "硬件与重装"));
		list.Add(("startup", ToolAction.StartupItems.Title));
		list.Add(("maintain", "系统维护"));
		list.Add(("toolkit", "快捷设定"));
		return list;
	}

	internal static List<(string HubKey, string[] TabKeys)> HubTabCatalog()
	{
		return new List<(string, string[])>
		{
			("常用与隐私", new string[3] { "常用设置", "隐私与推荐", "Windows 更新" }),
			("上网与电池", new string[3] { "上网急救", "网络进阶", "电池健康" }),
			("系统维护", new string[5] { "错误日志", "计划任务", "还原点", "服务管理", "进程与连接" }),
			("快捷设定", new string[3] { "倒计时", "托盘操作", "全局热键" }),
			("硬件与重装", new string[2] { "硬件信息", "重装清单" })
		};
	}

	internal void ReloadCustomOrder()
	{
		RebuildForLanguage();
	}

	internal void RefreshFontColor()
	{
		TypographyService.ApplyTextColor(this);
		TypographyService.Apply(this);
		SettingsPage?.RefreshFontColorUi();
	}

	internal void RefreshThemeAccent()
	{
		UpdateTopNavSelection();
		if (_current != null && _current.Page != NavPage.Settings)
		{
			ShowPage(_current);
		}
	}

	private SettingsView? SettingsPage => _settingsPage;

	internal void RebuildForLanguage()
	{
		_tweaksPage = null;
		_privacyPage = null;
		_netDoctorPage = null;
		_networkPlusPage = null;
		_reinstallPage = null;
		_servicesPage = null;
		_procsPage = null;
		_startupPage = null;
		_diagPage = null;
		_tasksPage = null;
		_restorePage = null;
		_updatePage = null;
		_adjustHub = null;
		_rescueHub = null;
		_toolkitHub = null;
		_maintainHub = null;
		_hardwareHub = null;
		NavItem current = _current;
		List<NavItem> list = CreateNavItems();
		_navItems = list;
		Nav.ItemsSource = list;
		ApplyNavSize();
		if (current != null && current.Page == NavPage.Settings)
		{
			_suppressSelection = true;
			Nav.SelectedItem = null;
			_suppressSelection = false;
			_current = new NavItem(Localization.T("设置"), "\ue272", NavPage.Settings);
			ApplyNavPlacement();
			SettingsEntryText.Text = Localization.T("设置");
			UpdateStaticNavLabels();
			_settingsPage?.RefreshLanguage();
			ShowPage(_current);
			return;
		}
		int num = ((current != null) ? list.FindIndex((NavItem item) => item.Page == current.Page && (item.Page != NavPage.Group || item.GroupIndex == current.GroupIndex)) : 0);
		_suppressSelection = true;
		Nav.SelectedIndex = ((num >= 0) ? num : 0);
		_suppressSelection = false;
		_current = list[Math.Max(num, 0)];
		ApplyNavPlacement();
		SettingsEntryText.Text = Localization.T("设置");
		UpdateStaticNavLabels();
		_settingsPage?.RefreshLanguage();
		ShowPage(_current);
	}

	private void SelectFirst()
	{
		_suppressSelection = true;
		Nav.SelectedIndex = 0;
		_suppressSelection = false;
		_current = (Nav.ItemsSource as List<NavItem>)?[0];
		ShowPage(_current ?? new NavItem("概览中心", "\ue2c2", NavPage.Home));
	}

	private void OnNavSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_suppressSelection && Nav.SelectedItem is NavItem navItem)
		{
			_current = navItem;
			ShowPage(navItem);
		}
	}

	private void ShowPage(NavItem item)
	{
		UpdateFooterSelection(item.Page == NavPage.Settings);
		GroupScroller.Visibility = Visibility.Visible;
		PageHost.Visibility = Visibility.Collapsed;
		PageHost.Content = null;
		PowerPanel.Visibility = Visibility.Collapsed;
		switch (item.Page)
		{
		case NavPage.Home:
			ShowHome();
			break;
		case NavPage.Group:
			ShowGroup(item.GroupIndex);
			break;
		case NavPage.Adjust:
			ShowEmbedded(AdjustHub);
			ResultText.Text = $"{FeatureCount} 项功能";
			break;
		case NavPage.Rescue:
			ShowEmbedded(RescueHub);
			ResultText.Text = $"{FeatureCount} 项功能";
			break;
		case NavPage.Services:
			ShowEmbedded(ServicesPanel);
			ResultText.Text = $"{FeatureCount} 项功能";
			break;
		case NavPage.Procs:
		{
			ProcsView procsPanel = ProcsPanel;
			ShowEmbedded(procsPanel);
			ResultText.Text = $"{FeatureCount} 项功能";
			procsPanel.LoadAsync();
			break;
		}
		case NavPage.SysInfo:
			ShowEmbedded(HardwareHub);
			ResultText.Text = $"{FeatureCount} 项功能";
			break;
		case NavPage.Startup:
		{
			StartupView startupPanel = StartupPanel;
			ShowEmbedded(startupPanel);
			ResultText.Text = $"{FeatureCount} 项功能";
			startupPanel.LoadAsync();
			break;
		}
		case NavPage.Toolkit:
			ShowEmbedded(ToolkitHub);
			ResultText.Text = $"{FeatureCount} 项功能";
			break;
		case NavPage.Maintain:
			ShowEmbedded(MaintainHub);
			ResultText.Text = $"{FeatureCount} 项功能";
			break;
		case NavPage.Settings:
			ShowEmbedded(SettingsPanel);
			ResultText.Text = $"{FeatureCount} 项功能";
			break;
		case NavPage.Reinstall:
			ShowEmbedded(HardwareHub);
			ResultText.Text = $"{FeatureCount} 项功能";
			break;
		}
		UpdateTopNavSelection();
		Host?.ApplyTypography();
		if (PageHost.Visibility == Visibility.Visible && PageHost.Content is FrameworkElement pageContent)
		{
			FluentMotion.FadeSlideIn(pageContent, 8.0, 160.0);
		}
		else if (GroupScroller.Visibility == Visibility.Visible)
		{
			FluentMotion.FadeSlideIn(GroupScroller, 8.0, 160.0);
		}
	}

	private void ShowEmbedded(FrameworkElement page)
	{
		GroupScroller.Visibility = Visibility.Collapsed;
		PageHost.Content = page;
		PageHost.Visibility = Visibility.Visible;
	}

	private void ShowHome()
	{
		SectionTitle.Text = Localization.T("概览中心");
		SectionCaption.Text = Localization.T("常用功能一键直达，其余功能都在导航栏分类里");
		SectionRepeater.ItemsSource = ToolAction.Quick;
		EmptyHint.Visibility = Visibility.Collapsed;
		ResultText.Text = $"{FeatureCount} 项功能";
		UpdatePaletteButton();
		PaletteButton.Visibility = Visibility.Visible;
		HealthCard.Visibility = Visibility.Visible;
		if (!_healthLoaded)
		{
			_healthLoaded = true;
			RefreshHealthAsync();
		}
	}

	private void UpdatePaletteButton()
	{
		PaletteButtonText.Text = Localization.T("命令面板");
		AutomationProperties.SetName(PaletteButton, Localization.T("命令面板"));
		string commandPanelCombo = HotkeyService.CommandPanelCombo;
		PaletteKeyText.Text = commandPanelCombo;
		PaletteKeyText.Visibility = ((commandPanelCombo.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnPaletteClick(object sender, RoutedEventArgs e)
	{
		Host?.OpenCommandPalette();
	}

	private void SetupHealthCardExtras()
	{
		if (!(HealthRunButton.Parent is StackPanel buttons))
		{
			return;
		}
		_healthFixButton = new Button
		{
			Content = Localization.T("一键修复"),
			Style = HealthRunButton.Style,
			Padding = HealthRunButton.Padding,
			MinWidth = HealthRunButton.MinWidth,
			CornerRadius = HealthRunButton.CornerRadius
		};
		_healthFixButton.Click += OnHealthFixAllClick;
		_healthReportButton = new Button
		{
			Content = Localization.T("导出报告"),
			Style = HealthRunButton.Style,
			Padding = HealthRunButton.Padding,
			MinWidth = HealthRunButton.MinWidth,
			CornerRadius = HealthRunButton.CornerRadius
		};
		_healthReportButton.Click += OnHealthReportClick;
		int index = buttons.Children.IndexOf(HealthRunButton);
		if (index >= 0)
		{
			buttons.Children.Insert(index, _healthFixButton);
		}
		else
		{
			buttons.Children.Add(_healthFixButton);
		}
		buttons.Children.Add(_healthReportButton);
	}

	private void SetHealthButtonsEnabled(bool enabled)
	{
		bool flag = enabled && !_healthBusy;
		HealthRunButton.IsEnabled = flag;
		if (_healthFixButton != null)
		{
			_healthFixButton.IsEnabled = flag;
		}
		if (_healthReportButton != null)
		{
			_healthReportButton.IsEnabled = flag;
		}
	}

	private async Task RefreshHealthAsync()
	{
		HealthSummary.Text = Localization.T("正在体检…");
		SetHealthButtonsEnabled(false);
		try
		{
			_healthItems = await HealthService.RunAsync();
		}
		catch (Exception ex)
		{
			HealthSummary.Text = ex.Message;
			SetHealthButtonsEnabled(true);
			return;
		}
		int item = HealthService.Summary(_healthItems).Attention;
		HealthSummary.Text = ((item == 0) ? Localization.T("全部正常") : Localization.Fmt("{0} 项建议处理", item));
		RenderHealthRows();
		SetHealthButtonsEnabled(true);
	}

	private async void OnHealthFixAllClick(object sender, RoutedEventArgs e)
	{
		if (_healthBusy)
		{
			return;
		}
		List<HealthItem> items = _healthItems ?? new List<HealthItem>();
		List<HealthItem> fixable = items.Where((HealthItem healthItem) => healthItem.Warning && healthItem.ActionKey != null && AutoFixDefs.ContainsKey(healthItem.Id)).ToList();
		if (fixable.Count == 0)
		{
			List<string> list = items.Where((HealthItem healthItem) => healthItem.Warning).Select((HealthItem healthItem) => healthItem.Title).ToList();
			string text = ((list.Count == 0) ? Localization.T("当前体检全部正常，没有需要修复的项目") : Localization.Fmt("没有可以自动修复的项目，请点下面提示的行手动处理：{0}", string.Join("、", list)));
			ShowHealthTip(text);
			return;
		}
		int flags = 0;
		List<string> lines = new List<string>();
		foreach (HealthItem item in fixable)
		{
			var (name, bit, desc) = AutoFixDefs[item.Id];
			flags |= bit;
			lines.Add($"· {Localization.T(name)}：{Localization.T(desc)}");
		}
		string impact = Localization.T("会按顺序执行下面这些修复，完成后自动重新体检：") + "\n\n" + string.Join("\n", lines);
		if (!await ConfirmDialog.AskAsync(XamlRoot, Localization.T("一键修复"), impact, revertible: false))
		{
			return;
		}
		bool fixPower = (flags & 8) != 0;
		bool fixTime = (flags & 16) != 0;
		string? beforePower = (fixPower ? NativeCore.ReadPowerSchemes().FirstOrDefault((PowerScheme scheme) => scheme.Active)?.Guid : null);
		int beforeTime = (fixTime ? ReadTimeServiceStart() : 2);
		_healthBusy = true;
		SetHealthButtonsEnabled(false);
		ShowHealthTip(Localization.T("正在按顺序修复，请稍候…"));
		try
		{
			var (result, steps) = await Task.Run(() => NativeCore.AutoRepairHealth(flags));
			if (!result.IsOk && steps.Count == 0)
			{
				ShowHealthTip(Localization.T(result.Message));
				return;
			}
			if (fixPower && !string.IsNullOrWhiteSpace(beforePower) && !string.Equals(beforePower, BalancedScheme, StringComparison.OrdinalIgnoreCase) && steps.Any((AutoRepairStep step) => step.Id == "power" && step.Ok))
			{
				RepairService.Save("power", "repair-power", beforePower, BalancedScheme);
			}
			if (fixTime && beforeTime != 2 && steps.Any((AutoRepairStep step) => step.Id == "time" && step.Ok))
			{
				RepairService.Save("time", "repair-time", beforeTime.ToString(), "2");
			}
			await RefreshHealthAsync();
			List<string> okNames = steps.Where((AutoRepairStep step) => step.Ok).Select((AutoRepairStep step) => Localization.T(step.Name)).ToList();
			List<string> failedParts = steps.Where((AutoRepairStep step) => !step.Ok).Select((AutoRepairStep step) => string.IsNullOrWhiteSpace(step.Message) ? Localization.T(step.Name) : Localization.Fmt("{0}（{1}）", Localization.T(step.Name), step.Message)).ToList();
			List<string> remaining = (_healthItems ?? new List<HealthItem>()).Where((HealthItem healthItem) => healthItem.Warning).Select((HealthItem healthItem) => healthItem.Title).ToList();
			string tip = ((okNames.Count > 0) ? Localization.Fmt("已修复：{0}。", string.Join("、", okNames)) : Localization.T("这次没有修好任何一项。"));
			if (failedParts.Count > 0)
			{
				tip += Localization.Fmt("没修好：{0}。", string.Join("；", failedParts));
			}
			tip = ((remaining.Count == 0) ? (tip + Localization.T("体检全部正常。")) : (tip + Localization.Fmt("还剩 {0} 项建议处理：{1}。", remaining.Count, string.Join("、", remaining))));
			ShowHealthTip(tip);
		}
		catch (Exception ex)
		{
			ShowHealthTip("一键修复失败：" + ex.Message);
		}
		finally
		{
			_healthBusy = false;
			SetHealthButtonsEnabled(true);
		}
	}

	private async void OnHealthReportClick(object sender, RoutedEventArgs e)
	{
		if (_healthBusy)
		{
			return;
		}
		_healthBusy = true;
		SetHealthButtonsEnabled(false);
		ShowHealthTip(Localization.T("正在生成系统报告…"));
		try
		{
			var (flag, text, _) = await SystemReportService.ExportAsync(_version);
			ShowHealthTip(flag ? text : Localization.T(text));
		}
		catch (Exception ex)
		{
			ShowHealthTip("生成报告失败：" + ex.Message);
		}
		finally
		{
			_healthBusy = false;
			SetHealthButtonsEnabled(true);
		}
	}

	private void RenderHealthRows()
	{
		HealthRows.Children.Clear();
		List<HealthItem> healthItems = _healthItems;
		if (healthItems == null || healthItems.Count <= 0)
		{
			HealthExpandButton.Visibility = Visibility.Collapsed;
			return;
		}
		int item = HealthService.Summary(healthItems).Total;
		List<HealthItem> list = (_healthExpanded ? healthItems : healthItems.Where((HealthItem healthItem) => healthItem.Warning).ToList());
		if (list.Count == 0)
		{
			HealthRows.Children.Add(new TextBlock
			{
				Text = Localization.T("全部正常"),
				FontSize = 11.5,
				Opacity = 0.65
			});
		}
		else
		{
			foreach (HealthItem item2 in list)
			{
				HealthRows.Children.Add(BuildHealthRow(item2));
			}
		}
		HealthExpandButton.Visibility = ((item <= 0) ? Visibility.Collapsed : Visibility.Visible);
		HealthExpandButton.Content = (_healthExpanded ? Localization.T("收起明细") : Localization.Fmt("展开全部 {0} 项", item));
		SyncUndoButton();
		HealthScroller.MaxHeight = (_healthExpanded ? 256.0 : double.PositiveInfinity);
		HealthScroller.VerticalScrollBarVisibility = (_healthExpanded ? ScrollBarVisibility.Hidden : ScrollBarVisibility.Disabled);
	}

	private Grid BuildHealthRow(HealthItem item)
	{
		Grid grid = new Grid
		{
			ColumnSpacing = 12.0
		};
		bool english = Localization.Current == UiLanguage.English;
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(english ? 176.0 : 120.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(english ? 188.0 : 164.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock textBlock = new TextBlock
		{
			Text = item.Title,
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		TextBlock textBlock2 = new TextBlock
		{
			Text = item.Value,
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		bool dark = ActualTheme == ElementTheme.Dark;
		SolidColorBrush? solidColorBrush = item.State switch
		{
			HealthState.Bad => OfficialTheme.Brush(dark, "SystemFillColorCriticalBrush", "SystemFillColorCritical") as SolidColorBrush,
			HealthState.Warn => OfficialTheme.Brush(dark, "SystemFillColorCautionBrush", "SystemFillColorCaution") as SolidColorBrush,
			HealthState.Skip => OfficialTheme.Brush(dark, "SystemFillColorNeutralBrush", "SystemFillColorNeutral") as SolidColorBrush,
			_ => null,
		};
		TextBlock textBlock3 = new TextBlock
		{
			Text = item.Note,
			FontSize = 11.5,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis,
			Foreground = solidColorBrush ?? OfficialTheme.Brush(dark, "TextFillColorSecondaryBrush", "TextFillColorSecondary")
		};
		Grid.SetColumn(textBlock, 0);
		Grid.SetColumn(textBlock2, 1);
		Grid.SetColumn(textBlock3, 2);
		grid.Children.Add(textBlock);
		grid.Children.Add(textBlock2);
		grid.Children.Add(textBlock3);
		string key = item.ActionKey;
		if (key != null && key.Length > 0)
		{
			Button button = new Button
			{
				Content = Localization.T("处理"),
				Style = (Application.Current.Resources.TryGetValue("BtnInline", out var value) ? (value as Style) : null),
				Tag = key,
				MinWidth = 0.0,
				Padding = new Thickness(12.0, 4.0, 12.0, 4.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			button.Click += async (object _, RoutedEventArgs _) =>
			{
				await HandleHealthActionAsync(key);
			};
			Grid.SetColumn(button, 3);
			grid.Children.Add(button);
		}
		return grid;
	}

	private void OnHealthExpandClick(object sender, RoutedEventArgs e)
	{
		_healthExpanded = !_healthExpanded;
		RenderHealthRows();
	}

	private async Task HandleHealthActionAsync(string key)
	{
		switch (key)
		{
		case "startup-items":
			Host?.SelectPage("startup-items");
			return;
		case "restart":
			Host?.SelectPage("countdown");
			return;
		case "battery":
			Host?.SelectPage("battery");
			return;
		case "repair-power":
			await RepairPowerAsync();
			return;
		case "repair-time":
			await RepairTimeAsync();
			return;
		}
		if ((object)Host != null)
		{
			await Host.RunKeyAsync(key);
		}
		await RefreshHealthAsync();
	}

	private async Task RepairPowerAsync()
	{
		PowerScheme active = NativeCore.ReadPowerSchemes().FirstOrDefault((PowerScheme scheme) => scheme.Active);
		if ((object)active == null || string.IsNullOrWhiteSpace(active.Guid))
		{
			ShowHealthTip(Localization.T("读不到当前电源方案，这次修复没有执行"));
		}
		else if (string.Equals(active.Guid, "381b4222-f694-41f0-9685-ff5bb260df2e", StringComparison.OrdinalIgnoreCase))
		{
			ShowHealthTip(Localization.T("电源方案已经是平衡，不需要改"));
		}
		else if (await ConfirmDialog.AskAsync(XamlRoot, Localization.T("改回平衡电源方案"), Localization.Fmt("电源方案会从「{0}」改成「平衡」。平衡方案兼顾性能与功耗，续航和发热都会回到正常水平。", active.Name), revertible: true, Localization.T("可以撤回：点「撤销上次修复」即可换回原来的方案。")))
		{
			NativeResult nativeResult = NativeCore.SetPowerScheme("381b4222-f694-41f0-9685-ff5bb260df2e");
			if (!nativeResult.IsOk)
			{
				ShowHealthTip(RepairFailure(nativeResult));
				return;
			}
			RepairService.Save("power", "repair-power", active.Guid, "381b4222-f694-41f0-9685-ff5bb260df2e");
			ShowHealthTip(Localization.T("已改回平衡方案，可以撤销"));
			await RefreshHealthAsync();
		}
	}

	private async Task RepairTimeAsync()
	{
		int before = ReadTimeServiceStart();
		if (await ConfirmDialog.AskAsync(XamlRoot, Localization.T("重新启用自动校时"), Localization.T("时间服务会被设成自动启动、立即启动，并马上对一次时。系统的日期时间会以网络时间服务器为准。"), revertible: true, Localization.T("可以撤回：点「撤销上次修复」即可把服务的启动类型改回去。")))
		{
			NativeResult nativeResult = NativeCore.EnableTimeSync();
			if (!nativeResult.IsOk)
			{
				ShowHealthTip(RepairFailure(nativeResult));
				return;
			}
			RepairService.Save("time", "repair-time", before.ToString(), "2");
			ShowHealthTip(Localization.T("自动校时已重新启用，可以撤销"));
			await RefreshHealthAsync();
		}
	}

	private static int ReadTimeServiceStart()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\W32Time");
			return (registryKey?.GetValue("Start") is int num) ? num : 2;
		}
		catch
		{
			return 2;
		}
	}

	private async void OnHealthUndoClick(object sender, RoutedEventArgs e)
	{
		RepairRecord repairRecord = RepairService.Latest();
		if ((object)repairRecord == null)
		{
			ShowHealthTip(Localization.T("没有可撤销的修复记录"));
			return;
		}
		var (flag, text) = RepairService.Undo(repairRecord);
		ShowHealthTip(flag ? Localization.Fmt("已撤销 {0} 的修复", repairRecord.Time) : text);
		await RefreshHealthAsync();
	}

	private void ShowHealthTip(string text)
	{
		HealthUndoHint.Text = text;
		HealthUndoHint.Visibility = (string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible);
		SyncUndoButton();
	}

	private static string RepairFailure(NativeResult result)
	{
		if (!NativeCore.IsElevated)
		{
			return Localization.Fmt("{0}。请关掉应龙工具箱，右键「以管理员身份运行」后再试。", result.Message);
		}
		return result.Message;
	}

	private void SyncUndoButton()
	{
		HealthUndoButton.Visibility = (((object)RepairService.Latest() == null) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnHealthRunClick(object sender, RoutedEventArgs e)
	{
		RefreshHealthAsync();
	}

	private void ShowGroup(int index)
	{
		HealthCard.Visibility = Visibility.Collapsed;
		PaletteButton.Visibility = Visibility.Collapsed;
		ActionGroup actionGroup = ToolAction.Groups[index];
		SectionTitle.Text = actionGroup.Title;
		SectionCaption.Text = actionGroup.Caption;
		SectionRepeater.ItemsSource = actionGroup.Items;
		EmptyHint.Visibility = Visibility.Collapsed;
		ResultText.Text = $"{FeatureCount} 项功能";
		bool flag = string.Equals(actionGroup.Key, "power", StringComparison.Ordinal);
		PowerPanel.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		if (flag && !_powerLoaded)
		{
			_powerLoaded = true;
			LoadPower();
		}
	}

	private static List<PowerOption> BuildOptions()
	{
		return MinuteChoices.Select((int m) => new PowerOption(m, (m == 0) ? "从不" : Localization.Fmt("{0} 分钟", m))).ToList();
	}

	private void LoadPower()
	{
		_powerBusy = true;
		List<PowerOption> itemsSource = BuildOptions();
		ComboBox[] array = new ComboBox[4] { AcVideoBox, DcVideoBox, AcSleepBox, DcSleepBox };
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ItemsSource = itemsSource;
		}
		IReadOnlyList<PowerScheme> schemes = PowerService.Schemes();
		List<PowerSchemeOption> list = schemes.Select((PowerScheme scheme) => new PowerSchemeOption(scheme.Guid, scheme.Name)).ToList();
		SchemeBox.ItemsSource = list;
		int val = list.FindIndex((PowerSchemeOption item) => string.Equals(item.Guid, ActiveSchemeGuid(schemes), StringComparison.OrdinalIgnoreCase));
		SchemeBox.SelectedIndex = ((list.Count == 0) ? (-1) : Math.Max(val, 0));
		SchemeBox.IsEnabled = list.Count > 1;
		(uint, uint, uint, uint)? tuple = PowerService.Timeouts();
		if (tuple.HasValue)
		{
			(uint, uint, uint, uint) valueOrDefault = tuple.GetValueOrDefault();
			SelectMinutes(AcVideoBox, PowerService.SecondsToMinutes(valueOrDefault.Item1));
			SelectMinutes(DcVideoBox, PowerService.SecondsToMinutes(valueOrDefault.Item2));
			SelectMinutes(AcSleepBox, PowerService.SecondsToMinutes(valueOrDefault.Item3));
			SelectMinutes(DcSleepBox, PowerService.SecondsToMinutes(valueOrDefault.Item4));
			PowerStatus.Text = "读取于当前方案";
		}
		else
		{
			PowerStatus.Text = "读不到电源设置";
		}
		_powerBusy = false;
	}

	private static string ActiveSchemeGuid(IReadOnlyList<PowerScheme> schemes)
	{
		return schemes.FirstOrDefault((PowerScheme scheme) => scheme.Active)?.Guid ?? string.Empty;
	}

	private static void SelectMinutes(ComboBox box, int minutes)
	{
		int num = (box.ItemsSource as List<PowerOption>)?.FindIndex((PowerOption option) => option.Minutes == minutes) ?? (-1);
		box.SelectedIndex = ((num >= 0) ? num : 0);
	}

	private void OnSchemeChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_powerBusy && SchemeBox.SelectedItem is PowerSchemeOption powerSchemeOption)
		{
			NativeResult nativeResult = PowerService.SetScheme(powerSchemeOption.Guid);
			PowerStatus.Text = (nativeResult.IsOk ? Localization.Fmt("已切换到 {0}", powerSchemeOption.Name) : nativeResult.Message);
		}
	}

	private void OnTimeoutChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_powerBusy && AcVideoBox.SelectedItem is PowerOption powerOption && DcVideoBox.SelectedItem is PowerOption powerOption2 && AcSleepBox.SelectedItem is PowerOption powerOption3 && DcSleepBox.SelectedItem is PowerOption powerOption4)
		{
			NativeResult nativeResult = PowerService.SetTimeouts(PowerService.MinutesToSeconds(powerOption.Minutes), PowerService.MinutesToSeconds(powerOption2.Minutes), PowerService.MinutesToSeconds(powerOption3.Minutes), PowerService.MinutesToSeconds(powerOption4.Minutes));
			PowerStatus.Text = (nativeResult.IsOk ? "已应用到当前电源方案" : nativeResult.Message);
			if (!nativeResult.IsOk)
			{
				LoadPower();
			}
		}
	}

	private void OnOpenPowerOptionsClick(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = "control.exe",
				Arguments = "powercfg.cpl",
				UseShellExecute = true
			});
		}
		catch
		{
		}
	}

	internal void FocusSearch()
	{
		if (_built)
		{
			List<NavItem> obj = Nav.ItemsSource as List<NavItem>;
			NavItem navItem = ((obj != null) ? obj.FirstOrDefault((NavItem item) => item.Page == NavPage.Home) : null);
			if (navItem != null && _current != navItem)
			{
				_suppressSelection = true;
				Nav.SelectedItem = navItem;
				_suppressSelection = false;
				_current = navItem;
				ShowPage(navItem);
			}
			SearchBox.Focus(FocusState.Programmatic);
			SearchBox.SelectAll();
		}
	}

	private void OnFooterSettingsClick(object sender, RoutedEventArgs e)
	{
		SelectPage(NavPage.Settings);
	}

	private void UpdateFooterSelection(bool active)
	{
		SettingsEntry.Background = active ? OfficialTheme.Brush(ActualTheme == ElementTheme.Dark, "SubtleFillColorSecondaryBrush", "SubtleFillColorSecondary") : new SolidColorBrush(Colors.Transparent);
		SettingsEntryText.FontWeight = (active ? FontWeights.SemiBold : FontWeights.Normal);
	}

	internal void SetVersion(string text)
	{
		_version = text;
		_settingsPage?.SetVersion(text);
	}

	internal void SelectPage(string key)
	{
		NavPage page;
		switch (key)
		{
		case "startup-items":
			page = NavPage.Startup;
			break;
		case "sysinfo":
			page = NavPage.SysInfo;
			break;
		case "battery":
		case "battery-health":
			page = NavPage.Battery;
			break;
		case "tray":
			page = NavPage.Tray;
			break;
		case "countdown":
			page = NavPage.Countdown;
			break;
		case "page-settings":
		case "settings":
			page = NavPage.Settings;
			break;
		case "hotkeys":
		case "page-hotkeys":
			page = NavPage.Hotkeys;
			break;
		case "privacy":
		case "page-privacy":
			page = NavPage.Privacy;
			break;
		case "page-netdoctor":
		case "netdoctor":
		case "net":
			page = NavPage.NetDoctor;
			break;
		case "netplus":
		case "page-netplus":
		case "dns":
			page = NavPage.NetPlus;
			break;
		case "diag":
		case "page-diag":
		case "errors":
			page = NavPage.Diag;
			break;
		case "scheduler":
		case "page-tasks":
		case "tasks":
			page = NavPage.Tasks;
			break;
		case "restore-point":
		case "restore":
		case "page-restore":
			page = NavPage.Restore;
			break;
		case "page-maintain":
		case "maintain":
			page = NavPage.Maintain;
			break;
		case "services":
		case "service":
		case "page-services":
			page = NavPage.Services;
			break;
		case "procs":
		case "processes":
		case "page-procs":
			page = NavPage.Procs;
			break;
		case "page-reinstall":
		case "apps":
		case "reinstall":
			page = NavPage.Reinstall;
			break;
		default:
			page = NavPage.Home;
			break;
		}
		SelectPage(page);
	}

	internal void SelectPage(NavPage page)
	{
		if (SearchBox.Text.Length > 0)
		{
			SearchBox.Text = string.Empty;
		}
		switch (page)
		{
		case NavPage.Reinstall:
			SelectHub(NavPage.SysInfo, 1);
			return;
		case NavPage.SysInfo:
			SelectHub(NavPage.SysInfo, 0);
			return;
		case NavPage.Tweaks:
			SelectHub(NavPage.Adjust, 0);
			return;
		case NavPage.Privacy:
			SelectHub(NavPage.Adjust, 1);
			return;
		case NavPage.NetDoctor:
			SelectHub(NavPage.Rescue, 0);
			return;
		case NavPage.NetPlus:
			SelectHub(NavPage.Rescue, 1);
			return;
		case NavPage.Battery:
			SelectHub(NavPage.Rescue, 2);
			return;
		case NavPage.Countdown:
			SelectHub(NavPage.Toolkit, 0);
			return;
		case NavPage.Tray:
			SelectHub(NavPage.Toolkit, 1);
			return;
		case NavPage.Hotkeys:
			SelectHub(NavPage.Toolkit, 2);
			return;
		case NavPage.Diag:
			SelectHub(NavPage.Maintain, 0);
			return;
		case NavPage.Tasks:
			SelectHub(NavPage.Maintain, 1);
			return;
		case NavPage.Restore:
			SelectHub(NavPage.Maintain, 2);
			return;
		case NavPage.Services:
			SelectHub(NavPage.Maintain, 3);
			return;
		case NavPage.Procs:
			SelectHub(NavPage.Maintain, 4);
			return;
		case NavPage.Adjust:
			SelectHub(NavPage.Adjust, -1);
			return;
		case NavPage.Rescue:
			SelectHub(NavPage.Rescue, -1);
			return;
		case NavPage.Toolkit:
			SelectHub(NavPage.Toolkit, -1);
			return;
		case NavPage.Maintain:
			SelectHub(NavPage.Maintain, -1);
			return;
		}
		List<NavItem> obj = Nav.ItemsSource as List<NavItem>;
		NavItem navItem = ((obj != null) ? obj.FirstOrDefault((NavItem item) => item.Page == page) : null);
		if (navItem == null)
		{
			if (page == NavPage.Settings)
			{
				NavItem navItem2 = new NavItem(Localization.T("设置"), "\ue272", NavPage.Settings);
				_suppressSelection = true;
				Nav.SelectedItem = null;
				_suppressSelection = false;
				_current = navItem2;
				ShowPage(navItem2);
			}
		}
		else
		{
			_suppressSelection = true;
			Nav.SelectedItem = navItem;
			_suppressSelection = false;
			_current = navItem;
			ShowPage(navItem);
		}
	}

	private void SelectHub(NavPage page, int tab)
	{
		HubPageView hubPageView = page switch
		{
			NavPage.Adjust => AdjustHub, 
			NavPage.Rescue => RescueHub, 
			NavPage.Maintain => MaintainHub, 
			NavPage.SysInfo => HardwareHub, 
			_ => ToolkitHub, 
		};
		if (tab >= 0)
		{
			hubPageView.Select(tab);
		}
		List<NavItem> obj = Nav.ItemsSource as List<NavItem>;
		NavItem navItem = ((obj != null) ? obj.FirstOrDefault((NavItem item) => item.Page == page) : null);
		if (navItem != null)
		{
			_suppressSelection = true;
			Nav.SelectedItem = navItem;
			_suppressSelection = false;
			_current = navItem;
			ShowPage(navItem);
		}
	}

	private void OnSearchKeyDown(object sender, KeyRoutedEventArgs e)
	{
		if (e.Key == VirtualKey.Escape)
		{
			e.Handled = true;
			if (SearchBox.Text.Length > 0)
			{
				SearchBox.Text = string.Empty;
			}
		}
		else
		{
			if (e.Key != VirtualKey.Enter)
			{
				return;
			}
			e.Handled = true;
			string keyword = (SearchBox.Text ?? string.Empty).Trim();
			if (keyword.Length != 0)
			{
				List<ToolAction> list = ToolAction.All.Where((ToolAction action) => action.Matches(keyword)).ToList();
				if (list.Count == 1 && Host?.RunKeyAsync(list[0].Key) == null)
				{
					_ = Task.CompletedTask;
				}
			}
		}
	}

	private void OnSearchChanged(object sender, TextChangedEventArgs e)
	{
		if (!_built)
		{
			return;
		}
		string keyword = (SearchBox.Text ?? string.Empty).Trim();
		if (keyword.Length == 0)
		{
			ResultText.Visibility = (_compactNav ? Visibility.Collapsed : Visibility.Visible);
			NavItem navItem = _current ?? new NavItem("概览中心", "\ue2c2", NavPage.Home);
			_suppressSelection = true;
			Nav.SelectedItem = navItem;
			_suppressSelection = false;
			ShowPage(navItem);
			return;
		}
		List<ToolAction> list = ToolAction.All.Where((ToolAction action) => action.Matches(keyword)).ToList();
		GroupScroller.Visibility = Visibility.Visible;
		PageHost.Visibility = Visibility.Collapsed;
		PageHost.Content = null;
		SectionTitle.Text = "搜索结果";
		SectionCaption.Text = $"「{keyword}」共 {list.Count} 项";
		SectionRepeater.ItemsSource = list;
		EmptyHint.Visibility = ((list.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		HealthCard.Visibility = Visibility.Collapsed;
		PaletteButton.Visibility = Visibility.Collapsed;
		PowerPanel.Visibility = Visibility.Collapsed;
		ResultText.Text = $"{list.Count} 项匹配";
		_suppressSelection = true;
		Nav.SelectedItem = null;
		_suppressSelection = false;
	}

	private async void OnCardClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag } button && (object)Host != null)
		{
			if (tag == "repair-icons")
			{
				ShowRepairFlyout(button);
			}
			else
			{
				await Host.RunKeyAsync(tag);
			}
		}
	}

	private void ShowRepairFlyout(Button card)
	{
		MenuFlyout flyout = new MenuFlyout();
		Style menuFlyoutPresenterStyle = new Style(typeof(MenuFlyoutPresenter))
		{
			Setters = { (SetterBase)new Setter(FrameworkElement.RequestedThemeProperty, ThemeService.IsLight() ? ElementTheme.Light : ElementTheme.Dark) }
		};
		flyout.MenuFlyoutPresenterStyle = menuFlyoutPresenterStyle;
		Add("@repair.desktop", 1);
		Add("@repair.tray", 2);
		flyout.Items.Add(new MenuFlyoutSeparator());
		Add("@repair.bothOneRestart", 3);
		flyout.ShowAt(card);
		void Add(string key, int flags)
		{
			MenuFlyoutItem menuFlyoutItem = new MenuFlyoutItem
			{
				Text = Localization.T(key)
			};
			menuFlyoutItem.Click += async (object _, RoutedEventArgs _) =>
			{
				await Host.RunRepairIconsAsync(flags);
			};
			flyout.Items.Add(menuFlyoutItem);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/SectionView.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 14:
			target.As<Button>().Click += OnCardClick;
			break;
		case 24:
			NavHost = target.As<Grid>();
			break;
		case 25:
			GroupScroller = target.As<ScrollViewer>();
			break;
		case 26:
			PageHost = target.As<ContentPresenter>();
			break;
		case 27:
			HealthCard = target.As<Border>();
			break;
		case 28:
			PowerPanel = target.As<Border>();
			break;
		case 29:
			SectionRepeater = target.As<ItemsRepeater>();
			break;
		case 30:
			EmptyHint = target.As<TextBlock>();
			break;
		case 31:
			AcSleepBox = target.As<ComboBox>();
			AcSleepBox.SelectionChanged += OnTimeoutChanged;
			break;
		case 32:
			DcSleepBox = target.As<ComboBox>();
			DcSleepBox.SelectionChanged += OnTimeoutChanged;
			break;
		case 33:
			AcVideoBox = target.As<ComboBox>();
			AcVideoBox.SelectionChanged += OnTimeoutChanged;
			break;
		case 34:
			DcVideoBox = target.As<ComboBox>();
			DcVideoBox.SelectionChanged += OnTimeoutChanged;
			break;
		case 35:
			SchemeBox = target.As<ComboBox>();
			SchemeBox.SelectionChanged += OnSchemeChanged;
			break;
		case 36:
			target.As<Button>().Click += OnOpenPowerOptionsClick;
			break;
		case 37:
			PowerStatus = target.As<TextBlock>();
			break;
		case 38:
			HealthScroller = target.As<ScrollViewer>();
			break;
		case 39:
			HealthUndoHint = target.As<TextBlock>();
			break;
		case 40:
			HealthExpandButton = target.As<Button>();
			HealthExpandButton.Click += OnHealthExpandClick;
			break;
		case 41:
			HealthRows = target.As<StackPanel>();
			break;
		case 42:
			HealthUndoButton = target.As<Button>();
			HealthUndoButton.Click += OnHealthUndoClick;
			break;
		case 43:
			HealthRunButton = target.As<Button>();
			HealthRunButton.Click += OnHealthRunClick;
			break;
		case 44:
			HealthSummary = target.As<TextBlock>();
			break;
		case 45:
			PaletteButton = target.As<Button>();
			PaletteButton.Click += OnPaletteClick;
			break;
		case 46:
			PaletteButtonText = target.As<TextBlock>();
			break;
		case 47:
			PaletteKeyText = target.As<TextBlock>();
			break;
		case 48:
			SectionTitle = target.As<TextBlock>();
			break;
		case 49:
			SectionCaption = target.As<TextBlock>();
			break;
		case 50:
			ResultText = target.As<TextBlock>();
			break;
		case 51:
			SearchBox = target.As<TextBox>();
			SearchBox.TextChanged += OnSearchChanged;
			SearchBox.KeyDown += OnSearchKeyDown;
			break;
		case 52:
			BrandIcon = target.As<Image>();
			break;
		case 53:
			BrandTitle = target.As<TextBlock>();
			break;
		case 54:
			Nav = target.As<ListView>();
			Nav.SelectionChanged += OnNavSelectionChanged;
			break;
		case 55:
			FooterCard = target.As<Border>();
			break;
		case 56:
			SettingsEntry = target.As<Button>();
			SettingsEntry.Click += OnFooterSettingsClick;
			break;
		case 57:
			SettingsEntryText = target.As<TextBlock>();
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
			SectionView_obj1_Bindings sectionView_obj1_Bindings = new SectionView_obj1_Bindings();
			result = sectionView_obj1_Bindings;
			sectionView_obj1_Bindings.SetDataRoot(this);
			Bindings = sectionView_obj1_Bindings;
			userControl.Loading += sectionView_obj1_Bindings.Loading;
			break;
		}
		case 3:
		{
			Grid grid2 = (Grid)target;
			SectionView_obj3_Bindings sectionView_obj3_Bindings = new SectionView_obj3_Bindings();
			result = sectionView_obj3_Bindings;
			sectionView_obj3_Bindings.SetDataRoot(grid2.DataContext);
			grid2.DataContextChanged += sectionView_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, sectionView_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, sectionView_obj3_Bindings);
			break;
		}
		case 8:
		{
			Grid grid = (Grid)target;
			SectionView_obj8_Bindings sectionView_obj8_Bindings = new SectionView_obj8_Bindings();
			result = sectionView_obj8_Bindings;
			sectionView_obj8_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += sectionView_obj8_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, sectionView_obj8_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, sectionView_obj8_Bindings);
			break;
		}
		case 14:
		{
			Button button = (Button)target;
			SectionView_obj14_Bindings sectionView_obj14_Bindings = new SectionView_obj14_Bindings();
			result = sectionView_obj14_Bindings;
			sectionView_obj14_Bindings.SetDataRoot(button.DataContext);
			button.DataContextChanged += sectionView_obj14_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(button, sectionView_obj14_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(button, sectionView_obj14_Bindings);
			break;
		}
		}
		return result;
	}
}
