using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.XamlTypeInfo;
using Windows.Globalization.NumberFormatting;
using Windows.UI;
using YingLong.Shell.Backdrops;
using YingLong.Shell.Views;

namespace YingLong.Shell.YingLong_Shell_XamlTypeInfo;

[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.0")]
[DebuggerNonUserCode]
internal class XamlTypeInfoProvider
{
	private Dictionary<string, IXamlType> _xamlTypeCacheByName = new Dictionary<string, IXamlType>();

	private Dictionary<Type, IXamlType> _xamlTypeCacheByType = new Dictionary<Type, IXamlType>();

	private Dictionary<string, IXamlMember> _xamlMembers = new Dictionary<string, IXamlMember>();

	private string[] _typeNameTable;

	private Type[] _typeTable;

	private List<IXamlMetadataProvider> _otherProviders;

	private List<IXamlMetadataProvider> OtherProviders
	{
		get
		{
			if (_otherProviders == null)
			{
				List<IXamlMetadataProvider> list = new List<IXamlMetadataProvider>();
				IXamlMetadataProvider item = new XamlControlsXamlMetaDataProvider();
				list.Add(item);
				_otherProviders = list;
			}
			return _otherProviders;
		}
	}

	public IXamlType GetXamlTypeByType(Type type)
	{
		IXamlType value;
		lock (_xamlTypeCacheByType)
		{
			if (_xamlTypeCacheByType.TryGetValue(type, out value))
			{
				return value;
			}
			int num = LookupTypeIndexByType(type);
			if (num != -1)
			{
				value = CreateXamlType(num);
			}
			XamlUserType xamlUserType = value as XamlUserType;
			if (value == null || (xamlUserType != null && xamlUserType.IsReturnTypeStub && !xamlUserType.IsLocalType))
			{
				IXamlType xamlType = CheckOtherMetadataProvidersForType(type);
				if (xamlType != null && (xamlType.IsConstructible || value == null))
				{
					value = xamlType;
				}
			}
			if (value != null)
			{
				_xamlTypeCacheByName.Add(value.FullName, value);
				_xamlTypeCacheByType.Add(value.UnderlyingType, value);
			}
		}
		return value;
	}

	public IXamlType GetXamlTypeByName(string typeName)
	{
		if (string.IsNullOrEmpty(typeName))
		{
			return null;
		}
		IXamlType value;
		lock (_xamlTypeCacheByType)
		{
			if (_xamlTypeCacheByName.TryGetValue(typeName, out value))
			{
				return value;
			}
			int num = LookupTypeIndexByName(typeName);
			if (num != -1)
			{
				value = CreateXamlType(num);
			}
			XamlUserType xamlUserType = value as XamlUserType;
			if (value == null || (xamlUserType != null && xamlUserType.IsReturnTypeStub && !xamlUserType.IsLocalType))
			{
				IXamlType xamlType = CheckOtherMetadataProvidersForName(typeName);
				if (xamlType != null && (xamlType.IsConstructible || value == null))
				{
					value = xamlType;
				}
			}
			if (value != null)
			{
				_xamlTypeCacheByName.Add(value.FullName, value);
				_xamlTypeCacheByType.Add(value.UnderlyingType, value);
			}
		}
		return value;
	}

	public IXamlMember GetMemberByLongName(string longMemberName)
	{
		if (string.IsNullOrEmpty(longMemberName))
		{
			return null;
		}
		IXamlMember value;
		lock (_xamlMembers)
		{
			if (_xamlMembers.TryGetValue(longMemberName, out value))
			{
				return value;
			}
			value = CreateXamlMember(longMemberName);
			if (value != null)
			{
				_xamlMembers.Add(longMemberName, value);
			}
		}
		return value;
	}

	private void InitTypeTables()
	{
		_typeNameTable = new string[77];
		_typeNameTable[0] = "Microsoft.UI.Xaml.Controls.XamlControlsResources";
		_typeNameTable[1] = "Microsoft.UI.Xaml.ResourceDictionary";
		_typeNameTable[2] = "Object";
		_typeNameTable[3] = "Boolean";
		_typeNameTable[4] = "Microsoft.UI.Xaml.Controls.Button";
		_typeNameTable[5] = "YingLong.Shell.Views.SectionView";
		_typeNameTable[6] = "Microsoft.UI.Xaml.Controls.UserControl";
		_typeNameTable[7] = "Microsoft.UI.Xaml.Media.Geometry";
		_typeNameTable[8] = "Microsoft.UI.Xaml.Controls.ProgressRing";
		_typeNameTable[9] = "Microsoft.UI.Xaml.Controls.Control";
		_typeNameTable[10] = "Double";
		_typeNameTable[11] = "Microsoft.UI.Xaml.Controls.ProgressRingTemplateSettings";
		_typeNameTable[12] = "Microsoft.UI.Xaml.DependencyObject";
		_typeNameTable[13] = "YingLong.Shell.MainWindow";
		_typeNameTable[14] = "Microsoft.UI.Xaml.Window";
		_typeNameTable[15] = "YingLong.Shell.Backdrops.BackdropCustomization";
		_typeNameTable[16] = "Microsoft.UI.Xaml.Thickness";
		_typeNameTable[17] = "System.ValueType";
		_typeNameTable[18] = "Microsoft.UI.Xaml.Controls.ProgressBar";
		_typeNameTable[19] = "Microsoft.UI.Xaml.Controls.Primitives.RangeBase";
		_typeNameTable[20] = "Microsoft.UI.Xaml.Controls.ProgressBarTemplateSettings";
		_typeNameTable[21] = "YingLong.Shell.Views.BatteryView";
		_typeNameTable[22] = "YingLong.Shell.Views.CommandPaletteWindow";
		_typeNameTable[23] = "Microsoft.UI.Xaml.Controls.ItemsRepeater";
		_typeNameTable[24] = "Microsoft.UI.Xaml.FrameworkElement";
		_typeNameTable[25] = "Microsoft.UI.Xaml.Controls.Layout";
		_typeNameTable[26] = "Microsoft.UI.Xaml.Media.Brush";
		_typeNameTable[27] = "Microsoft.UI.Xaml.Controls.ItemCollectionTransitionProvider";
		_typeNameTable[28] = "Microsoft.UI.Xaml.Controls.ItemsSourceView";
		_typeNameTable[29] = "Microsoft.UI.Xaml.Controls.UniformGridLayout";
		_typeNameTable[30] = "Microsoft.UI.Xaml.Controls.VirtualizingLayout";
		_typeNameTable[31] = "Microsoft.UI.Xaml.Controls.UniformGridLayoutItemsStretch";
		_typeNameTable[32] = "System.Enum";
		_typeNameTable[33] = "Int32";
		_typeNameTable[34] = "Microsoft.UI.Xaml.Controls.UniformGridLayoutItemsJustification";
		_typeNameTable[35] = "Microsoft.UI.Xaml.Controls.Orientation";
		_typeNameTable[36] = "Microsoft.UI.Xaml.Controls.IndexBasedLayoutOrientation";
		_typeNameTable[37] = "Microsoft.UI.Xaml.Controls.NumberBox";
		_typeNameTable[38] = "Microsoft.UI.Xaml.Controls.NumberBoxSpinButtonPlacementMode";
		_typeNameTable[39] = "Microsoft.UI.Xaml.DataTemplate";
		_typeNameTable[40] = "Windows.Globalization.NumberFormatting.INumberFormatter2";
		_typeNameTable[41] = "String";
		_typeNameTable[42] = "Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase";
		_typeNameTable[43] = "Microsoft.UI.Xaml.Media.SolidColorBrush";
		_typeNameTable[44] = "Microsoft.UI.Xaml.TextReadingOrder";
		_typeNameTable[45] = "Microsoft.UI.Xaml.Controls.NumberBoxValidationMode";
		_typeNameTable[46] = "YingLong.Shell.Views.CountdownView";
		_typeNameTable[47] = "YingLong.Shell.Views.CountdownWindow";
		_typeNameTable[48] = "Microsoft.UI.Xaml.Controls.StackLayout";
		_typeNameTable[49] = "YingLong.Shell.Views.DiagView";
		_typeNameTable[50] = "YingLong.Shell.Views.HotkeyView";
		_typeNameTable[51] = "YingLong.Shell.Views.HubPageView";
		_typeNameTable[52] = "YingLong.Shell.Views.NetDoctorView";
		_typeNameTable[53] = "YingLong.Shell.Views.NetworkPlusView";
		_typeNameTable[54] = "YingLong.Shell.Views.ProcsView";
		_typeNameTable[55] = "YingLong.Shell.Views.ReinstallView";
		_typeNameTable[56] = "YingLong.Shell.Views.RestorePointView";
		_typeNameTable[57] = "YingLong.Shell.Views.ServicesView";
		_typeNameTable[58] = "Microsoft.UI.Xaml.Controls.Expander";
		_typeNameTable[59] = "Microsoft.UI.Xaml.Controls.ContentControl";
		_typeNameTable[60] = "Microsoft.UI.Xaml.Controls.ExpandDirection";
		_typeNameTable[61] = "Microsoft.UI.Xaml.Controls.DataTemplateSelector";
		_typeNameTable[62] = "Microsoft.UI.Xaml.Controls.ExpanderTemplateSettings";
		_typeNameTable[63] = "Microsoft.UI.Xaml.Controls.ColorPicker";
		_typeNameTable[64] = "Windows.UI.Color";
		_typeNameTable[65] = "Microsoft.UI.Xaml.Controls.ColorSpectrumComponents";
		_typeNameTable[66] = "Microsoft.UI.Xaml.Controls.ColorSpectrumShape";
		_typeNameTable[67] = "System.Nullable`1<Windows.UI.Color>";
		_typeNameTable[68] = "YingLong.Shell.Views.SettingsView";
		_typeNameTable[69] = "YingLong.Shell.Views.StartupView";
		_typeNameTable[70] = "YingLong.Shell.Views.SysInfoView";
		_typeNameTable[71] = "YingLong.Shell.Views.TasksView";
		_typeNameTable[72] = "YingLong.Shell.Views.TogglesView";
		_typeNameTable[73] = "YingLong.Shell.Views.TrayView";
		_typeNameTable[74] = "YingLong.Shell.Views.WindowsUpdateView";
		_typeNameTable[75] = "Microsoft.UI.Xaml.Controls.TreeViewNode";
		_typeNameTable[76] = "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>";
		_typeTable = new Type[77];
		_typeTable[0] = typeof(XamlControlsResources);
		_typeTable[1] = typeof(ResourceDictionary);
		_typeTable[2] = typeof(object);
		_typeTable[3] = typeof(bool);
		_typeTable[4] = typeof(Button);
		_typeTable[5] = typeof(SectionView);
		_typeTable[6] = typeof(UserControl);
		_typeTable[7] = typeof(Geometry);
		_typeTable[8] = typeof(ProgressRing);
		_typeTable[9] = typeof(Control);
		_typeTable[10] = typeof(double);
		_typeTable[11] = typeof(ProgressRingTemplateSettings);
		_typeTable[12] = typeof(DependencyObject);
		_typeTable[13] = typeof(MainWindow);
		_typeTable[14] = typeof(Window);
		_typeTable[15] = typeof(BackdropCustomization);
		_typeTable[16] = typeof(Thickness);
		_typeTable[17] = typeof(ValueType);
		_typeTable[18] = typeof(ProgressBar);
		_typeTable[19] = typeof(RangeBase);
		_typeTable[20] = typeof(ProgressBarTemplateSettings);
		_typeTable[21] = typeof(BatteryView);
		_typeTable[22] = typeof(CommandPaletteWindow);
		_typeTable[23] = typeof(ItemsRepeater);
		_typeTable[24] = typeof(FrameworkElement);
		_typeTable[25] = typeof(Layout);
		_typeTable[26] = typeof(Brush);
		_typeTable[27] = typeof(ItemCollectionTransitionProvider);
		_typeTable[28] = typeof(ItemsSourceView);
		_typeTable[29] = typeof(UniformGridLayout);
		_typeTable[30] = typeof(VirtualizingLayout);
		_typeTable[31] = typeof(UniformGridLayoutItemsStretch);
		_typeTable[32] = typeof(Enum);
		_typeTable[33] = typeof(int);
		_typeTable[34] = typeof(UniformGridLayoutItemsJustification);
		_typeTable[35] = typeof(Orientation);
		_typeTable[36] = typeof(IndexBasedLayoutOrientation);
		_typeTable[37] = typeof(NumberBox);
		_typeTable[38] = typeof(NumberBoxSpinButtonPlacementMode);
		_typeTable[39] = typeof(DataTemplate);
		_typeTable[40] = typeof(INumberFormatter2);
		_typeTable[41] = typeof(string);
		_typeTable[42] = typeof(FlyoutBase);
		_typeTable[43] = typeof(SolidColorBrush);
		_typeTable[44] = typeof(TextReadingOrder);
		_typeTable[45] = typeof(NumberBoxValidationMode);
		_typeTable[46] = typeof(CountdownView);
		_typeTable[47] = typeof(CountdownWindow);
		_typeTable[48] = typeof(StackLayout);
		_typeTable[49] = typeof(DiagView);
		_typeTable[50] = typeof(HotkeyView);
		_typeTable[51] = typeof(HubPageView);
		_typeTable[52] = typeof(NetDoctorView);
		_typeTable[53] = typeof(NetworkPlusView);
		_typeTable[54] = typeof(ProcsView);
		_typeTable[55] = typeof(ReinstallView);
		_typeTable[56] = typeof(RestorePointView);
		_typeTable[57] = typeof(ServicesView);
		_typeTable[58] = typeof(Expander);
		_typeTable[59] = typeof(ContentControl);
		_typeTable[60] = typeof(ExpandDirection);
		_typeTable[61] = typeof(DataTemplateSelector);
		_typeTable[62] = typeof(ExpanderTemplateSettings);
		_typeTable[63] = typeof(ColorPicker);
		_typeTable[64] = typeof(Color);
		_typeTable[65] = typeof(ColorSpectrumComponents);
		_typeTable[66] = typeof(ColorSpectrumShape);
		_typeTable[67] = typeof(Color?);
		_typeTable[68] = typeof(SettingsView);
		_typeTable[69] = typeof(StartupView);
		_typeTable[70] = typeof(SysInfoView);
		_typeTable[71] = typeof(TasksView);
		_typeTable[72] = typeof(TogglesView);
		_typeTable[73] = typeof(TrayView);
		_typeTable[74] = typeof(WindowsUpdateView);
		_typeTable[75] = typeof(TreeViewNode);
		_typeTable[76] = typeof(IList<TreeViewNode>);
	}

	private int LookupTypeIndexByName(string typeName)
	{
		if (_typeNameTable == null)
		{
			InitTypeTables();
		}
		for (int i = 0; i < _typeNameTable.Length; i++)
		{
			if (string.CompareOrdinal(_typeNameTable[i], typeName) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	private int LookupTypeIndexByType(Type type)
	{
		if (_typeTable == null)
		{
			InitTypeTables();
		}
		for (int i = 0; i < _typeTable.Length; i++)
		{
			if (type == _typeTable[i])
			{
				return i;
			}
		}
		return -1;
	}

	private object Activate_0_XamlControlsResources()
	{
		return new XamlControlsResources();
	}

	private object Activate_5_SectionView()
	{
		return new SectionView();
	}

	private object Activate_8_ProgressRing()
	{
		return new ProgressRing();
	}

	private object Activate_18_ProgressBar()
	{
		return new ProgressBar();
	}

	private object Activate_21_BatteryView()
	{
		return new BatteryView();
	}

	private object Activate_23_ItemsRepeater()
	{
		return new ItemsRepeater();
	}

	private object Activate_27_ItemCollectionTransitionProvider()
	{
		return new ItemCollectionTransitionProvider();
	}

	private object Activate_29_UniformGridLayout()
	{
		return new UniformGridLayout();
	}

	private object Activate_30_VirtualizingLayout()
	{
		return new VirtualizingLayout();
	}

	private object Activate_37_NumberBox()
	{
		return new NumberBox();
	}

	private object Activate_46_CountdownView()
	{
		return new CountdownView();
	}

	private object Activate_48_StackLayout()
	{
		return new StackLayout();
	}

	private object Activate_49_DiagView()
	{
		return new DiagView();
	}

	private object Activate_50_HotkeyView()
	{
		return new HotkeyView();
	}

	private object Activate_51_HubPageView()
	{
		return new HubPageView();
	}

	private object Activate_52_NetDoctorView()
	{
		return new NetDoctorView();
	}

	private object Activate_53_NetworkPlusView()
	{
		return new NetworkPlusView();
	}

	private object Activate_54_ProcsView()
	{
		return new ProcsView();
	}

	private object Activate_55_ReinstallView()
	{
		return new ReinstallView();
	}

	private object Activate_56_RestorePointView()
	{
		return new RestorePointView();
	}

	private object Activate_57_ServicesView()
	{
		return new ServicesView();
	}

	private object Activate_58_Expander()
	{
		return new Expander();
	}

	private object Activate_63_ColorPicker()
	{
		return new ColorPicker();
	}

	private object Activate_68_SettingsView()
	{
		return new SettingsView();
	}

	private object Activate_69_StartupView()
	{
		return new StartupView();
	}

	private object Activate_70_SysInfoView()
	{
		return new SysInfoView();
	}

	private object Activate_71_TasksView()
	{
		return new TasksView();
	}

	private object Activate_73_TrayView()
	{
		return new TrayView();
	}

	private object Activate_74_WindowsUpdateView()
	{
		return new WindowsUpdateView();
	}

	private object Activate_75_TreeViewNode()
	{
		return new TreeViewNode();
	}

	private void StaticInitializer_0_XamlControlsResources()
	{
		RuntimeHelpers.RunClassConstructor(typeof(XamlControlsResources).TypeHandle);
	}

	private void StaticInitializer_5_SectionView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SectionView).TypeHandle);
	}

	private void StaticInitializer_8_ProgressRing()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressRing).TypeHandle);
	}

	private void StaticInitializer_11_ProgressRingTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressRingTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_13_MainWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MainWindow).TypeHandle);
	}

	private void StaticInitializer_15_BackdropCustomization()
	{
		RuntimeHelpers.RunClassConstructor(typeof(BackdropCustomization).TypeHandle);
	}

	private void StaticInitializer_16_Thickness()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Thickness).TypeHandle);
	}

	private void StaticInitializer_17_ValueType()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ValueType).TypeHandle);
	}

	private void StaticInitializer_18_ProgressBar()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressBar).TypeHandle);
	}

	private void StaticInitializer_20_ProgressBarTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressBarTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_21_BatteryView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(BatteryView).TypeHandle);
	}

	private void StaticInitializer_22_CommandPaletteWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CommandPaletteWindow).TypeHandle);
	}

	private void StaticInitializer_23_ItemsRepeater()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ItemsRepeater).TypeHandle);
	}

	private void StaticInitializer_25_Layout()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Layout).TypeHandle);
	}

	private void StaticInitializer_27_ItemCollectionTransitionProvider()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ItemCollectionTransitionProvider).TypeHandle);
	}

	private void StaticInitializer_28_ItemsSourceView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ItemsSourceView).TypeHandle);
	}

	private void StaticInitializer_29_UniformGridLayout()
	{
		RuntimeHelpers.RunClassConstructor(typeof(UniformGridLayout).TypeHandle);
	}

	private void StaticInitializer_30_VirtualizingLayout()
	{
		RuntimeHelpers.RunClassConstructor(typeof(VirtualizingLayout).TypeHandle);
	}

	private void StaticInitializer_31_UniformGridLayoutItemsStretch()
	{
		RuntimeHelpers.RunClassConstructor(typeof(UniformGridLayoutItemsStretch).TypeHandle);
	}

	private void StaticInitializer_32_Enum()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
	}

	private void StaticInitializer_34_UniformGridLayoutItemsJustification()
	{
		RuntimeHelpers.RunClassConstructor(typeof(UniformGridLayoutItemsJustification).TypeHandle);
	}

	private void StaticInitializer_36_IndexBasedLayoutOrientation()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IndexBasedLayoutOrientation).TypeHandle);
	}

	private void StaticInitializer_37_NumberBox()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NumberBox).TypeHandle);
	}

	private void StaticInitializer_38_NumberBoxSpinButtonPlacementMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NumberBoxSpinButtonPlacementMode).TypeHandle);
	}

	private void StaticInitializer_40_INumberFormatter2()
	{
		RuntimeHelpers.RunClassConstructor(typeof(INumberFormatter2).TypeHandle);
	}

	private void StaticInitializer_45_NumberBoxValidationMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NumberBoxValidationMode).TypeHandle);
	}

	private void StaticInitializer_46_CountdownView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CountdownView).TypeHandle);
	}

	private void StaticInitializer_47_CountdownWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CountdownWindow).TypeHandle);
	}

	private void StaticInitializer_48_StackLayout()
	{
		RuntimeHelpers.RunClassConstructor(typeof(StackLayout).TypeHandle);
	}

	private void StaticInitializer_49_DiagView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DiagView).TypeHandle);
	}

	private void StaticInitializer_50_HotkeyView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(HotkeyView).TypeHandle);
	}

	private void StaticInitializer_51_HubPageView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(HubPageView).TypeHandle);
	}

	private void StaticInitializer_52_NetDoctorView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NetDoctorView).TypeHandle);
	}

	private void StaticInitializer_53_NetworkPlusView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NetworkPlusView).TypeHandle);
	}

	private void StaticInitializer_54_ProcsView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProcsView).TypeHandle);
	}

	private void StaticInitializer_55_ReinstallView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ReinstallView).TypeHandle);
	}

	private void StaticInitializer_56_RestorePointView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(RestorePointView).TypeHandle);
	}

	private void StaticInitializer_57_ServicesView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ServicesView).TypeHandle);
	}

	private void StaticInitializer_58_Expander()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Expander).TypeHandle);
	}

	private void StaticInitializer_60_ExpandDirection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ExpandDirection).TypeHandle);
	}

	private void StaticInitializer_62_ExpanderTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ExpanderTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_63_ColorPicker()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ColorPicker).TypeHandle);
	}

	private void StaticInitializer_64_Color()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Color).TypeHandle);
	}

	private void StaticInitializer_65_ColorSpectrumComponents()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ColorSpectrumComponents).TypeHandle);
	}

	private void StaticInitializer_66_ColorSpectrumShape()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ColorSpectrumShape).TypeHandle);
	}

	private void StaticInitializer_67_Nullable()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Color?).TypeHandle);
	}

	private void StaticInitializer_68_SettingsView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SettingsView).TypeHandle);
	}

	private void StaticInitializer_69_StartupView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(StartupView).TypeHandle);
	}

	private void StaticInitializer_70_SysInfoView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SysInfoView).TypeHandle);
	}

	private void StaticInitializer_71_TasksView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TasksView).TypeHandle);
	}

	private void StaticInitializer_72_TogglesView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TogglesView).TypeHandle);
	}

	private void StaticInitializer_73_TrayView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TrayView).TypeHandle);
	}

	private void StaticInitializer_74_WindowsUpdateView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(WindowsUpdateView).TypeHandle);
	}

	private void StaticInitializer_75_TreeViewNode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TreeViewNode).TypeHandle);
	}

	private void StaticInitializer_76_IList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IList<TreeViewNode>).TypeHandle);
	}

	private void MapAdd_0_XamlControlsResources(object instance, object key, object item)
	{
		((IDictionary<object, object>)instance).Add(key, item);
	}

	private void VectorAdd_76_IList(object instance, object item)
	{
		ICollection<TreeViewNode> collection = (ICollection<TreeViewNode>)instance;
		TreeViewNode item2 = (TreeViewNode)item;
		collection.Add(item2);
	}

	private IXamlType CreateXamlType(int typeIndex)
	{
		XamlSystemBaseType result = null;
		string fullName = _typeNameTable[typeIndex];
		Type type = _typeTable[typeIndex];
		switch (typeIndex)
		{
		case 0:
		{
			XamlUserType xamlUserType51 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.ResourceDictionary"));
			xamlUserType51.Activator = Activate_0_XamlControlsResources;
			xamlUserType51.StaticInitializer = StaticInitializer_0_XamlControlsResources;
			xamlUserType51.DictionaryAdd = MapAdd_0_XamlControlsResources;
			xamlUserType51.AddMemberName("UseCompactResources");
			result = xamlUserType51;
			break;
		}
		case 1:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 2:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 3:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 4:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 5:
		{
			XamlUserType xamlUserType50 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType50.Activator = Activate_5_SectionView;
			xamlUserType50.StaticInitializer = StaticInitializer_5_SectionView;
			xamlUserType50.AddMemberName("SettingsIconGeometry");
			xamlUserType50.SetIsLocalType();
			result = xamlUserType50;
			break;
		}
		case 6:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 7:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 8:
		{
			XamlUserType xamlUserType49 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType49.Activator = Activate_8_ProgressRing;
			xamlUserType49.StaticInitializer = StaticInitializer_8_ProgressRing;
			xamlUserType49.AddMemberName("IsActive");
			xamlUserType49.AddMemberName("IsIndeterminate");
			xamlUserType49.AddMemberName("Maximum");
			xamlUserType49.AddMemberName("Minimum");
			xamlUserType49.AddMemberName("TemplateSettings");
			xamlUserType49.AddMemberName("Value");
			result = xamlUserType49;
			break;
		}
		case 9:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 10:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 11:
		{
			XamlUserType xamlUserType48 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType48.StaticInitializer = StaticInitializer_11_ProgressRingTemplateSettings;
			xamlUserType48.SetIsReturnTypeStub();
			result = xamlUserType48;
			break;
		}
		case 12:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 13:
		{
			XamlUserType xamlUserType47 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType47.StaticInitializer = StaticInitializer_13_MainWindow;
			xamlUserType47.AddMemberName("CurrentCustomization");
			xamlUserType47.SetIsLocalType();
			result = xamlUserType47;
			break;
		}
		case 14:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 15:
		{
			XamlUserType xamlUserType46 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType46.StaticInitializer = StaticInitializer_15_BackdropCustomization;
			xamlUserType46.SetIsReturnTypeStub();
			xamlUserType46.SetIsLocalType();
			result = xamlUserType46;
			break;
		}
		case 16:
		{
			XamlUserType xamlUserType45 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType45.StaticInitializer = StaticInitializer_16_Thickness;
			xamlUserType45.AddMemberName("Left");
			xamlUserType45.AddMemberName("Top");
			xamlUserType45.AddMemberName("Right");
			xamlUserType45.AddMemberName("Bottom");
			result = xamlUserType45;
			break;
		}
		case 17:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				StaticInitializer = StaticInitializer_17_ValueType
			};
			break;
		case 18:
		{
			XamlUserType xamlUserType44 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Primitives.RangeBase"));
			xamlUserType44.Activator = Activate_18_ProgressBar;
			xamlUserType44.StaticInitializer = StaticInitializer_18_ProgressBar;
			xamlUserType44.AddMemberName("IsIndeterminate");
			xamlUserType44.AddMemberName("ShowError");
			xamlUserType44.AddMemberName("ShowPaused");
			xamlUserType44.AddMemberName("TemplateSettings");
			result = xamlUserType44;
			break;
		}
		case 19:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 20:
		{
			XamlUserType xamlUserType43 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType43.StaticInitializer = StaticInitializer_20_ProgressBarTemplateSettings;
			xamlUserType43.SetIsReturnTypeStub();
			result = xamlUserType43;
			break;
		}
		case 21:
		{
			XamlUserType xamlUserType42 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType42.Activator = Activate_21_BatteryView;
			xamlUserType42.StaticInitializer = StaticInitializer_21_BatteryView;
			xamlUserType42.SetIsLocalType();
			result = xamlUserType42;
			break;
		}
		case 22:
		{
			XamlUserType xamlUserType41 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType41.StaticInitializer = StaticInitializer_22_CommandPaletteWindow;
			xamlUserType41.SetIsLocalType();
			result = xamlUserType41;
			break;
		}
		case 23:
		{
			XamlUserType xamlUserType40 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.FrameworkElement"));
			xamlUserType40.Activator = Activate_23_ItemsRepeater;
			xamlUserType40.StaticInitializer = StaticInitializer_23_ItemsRepeater;
			xamlUserType40.SetContentPropertyName("Microsoft.UI.Xaml.Controls.ItemsRepeater.ItemTemplate");
			xamlUserType40.AddMemberName("ItemTemplate");
			xamlUserType40.AddMemberName("Layout");
			xamlUserType40.AddMemberName("Background");
			xamlUserType40.AddMemberName("HorizontalCacheLength");
			xamlUserType40.AddMemberName("ItemTransitionProvider");
			xamlUserType40.AddMemberName("ItemsSource");
			xamlUserType40.AddMemberName("ItemsSourceView");
			xamlUserType40.AddMemberName("VerticalCacheLength");
			result = xamlUserType40;
			break;
		}
		case 24:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 25:
		{
			XamlUserType xamlUserType39 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType39.StaticInitializer = StaticInitializer_25_Layout;
			xamlUserType39.AddMemberName("IndexBasedLayoutOrientation");
			result = xamlUserType39;
			break;
		}
		case 26:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 27:
		{
			XamlUserType xamlUserType38 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType38.StaticInitializer = StaticInitializer_27_ItemCollectionTransitionProvider;
			xamlUserType38.SetIsReturnTypeStub();
			result = xamlUserType38;
			break;
		}
		case 28:
		{
			XamlUserType xamlUserType37 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType37.StaticInitializer = StaticInitializer_28_ItemsSourceView;
			xamlUserType37.SetIsReturnTypeStub();
			result = xamlUserType37;
			break;
		}
		case 29:
		{
			XamlUserType xamlUserType36 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.VirtualizingLayout"));
			xamlUserType36.Activator = Activate_29_UniformGridLayout;
			xamlUserType36.StaticInitializer = StaticInitializer_29_UniformGridLayout;
			xamlUserType36.AddMemberName("MinItemWidth");
			xamlUserType36.AddMemberName("MinItemHeight");
			xamlUserType36.AddMemberName("MinColumnSpacing");
			xamlUserType36.AddMemberName("MinRowSpacing");
			xamlUserType36.AddMemberName("ItemsStretch");
			xamlUserType36.AddMemberName("MaximumRowsOrColumns");
			xamlUserType36.AddMemberName("ItemsJustification");
			xamlUserType36.AddMemberName("Orientation");
			result = xamlUserType36;
			break;
		}
		case 30:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Layout"))
			{
				Activator = Activate_30_VirtualizingLayout,
				StaticInitializer = StaticInitializer_30_VirtualizingLayout
			};
			break;
		case 31:
		{
			XamlUserType xamlUserType35 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType35.StaticInitializer = StaticInitializer_31_UniformGridLayoutItemsStretch;
			xamlUserType35.AddEnumValue("None", UniformGridLayoutItemsStretch.None);
			xamlUserType35.AddEnumValue("Fill", UniformGridLayoutItemsStretch.Fill);
			xamlUserType35.AddEnumValue("Uniform", UniformGridLayoutItemsStretch.Uniform);
			result = xamlUserType35;
			break;
		}
		case 32:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"))
			{
				StaticInitializer = StaticInitializer_32_Enum
			};
			break;
		case 33:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 34:
		{
			XamlUserType xamlUserType34 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType34.StaticInitializer = StaticInitializer_34_UniformGridLayoutItemsJustification;
			xamlUserType34.AddEnumValue("Start", UniformGridLayoutItemsJustification.Start);
			xamlUserType34.AddEnumValue("Center", UniformGridLayoutItemsJustification.Center);
			xamlUserType34.AddEnumValue("End", UniformGridLayoutItemsJustification.End);
			xamlUserType34.AddEnumValue("SpaceAround", UniformGridLayoutItemsJustification.SpaceAround);
			xamlUserType34.AddEnumValue("SpaceBetween", UniformGridLayoutItemsJustification.SpaceBetween);
			xamlUserType34.AddEnumValue("SpaceEvenly", UniformGridLayoutItemsJustification.SpaceEvenly);
			result = xamlUserType34;
			break;
		}
		case 35:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 36:
		{
			XamlUserType xamlUserType33 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType33.StaticInitializer = StaticInitializer_36_IndexBasedLayoutOrientation;
			xamlUserType33.AddEnumValue("None", IndexBasedLayoutOrientation.None);
			xamlUserType33.AddEnumValue("TopToBottom", IndexBasedLayoutOrientation.TopToBottom);
			xamlUserType33.AddEnumValue("LeftToRight", IndexBasedLayoutOrientation.LeftToRight);
			result = xamlUserType33;
			break;
		}
		case 37:
		{
			XamlUserType xamlUserType32 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType32.Activator = Activate_37_NumberBox;
			xamlUserType32.StaticInitializer = StaticInitializer_37_NumberBox;
			xamlUserType32.AddMemberName("Header");
			xamlUserType32.AddMemberName("Value");
			xamlUserType32.AddMemberName("Minimum");
			xamlUserType32.AddMemberName("Maximum");
			xamlUserType32.AddMemberName("SpinButtonPlacementMode");
			xamlUserType32.AddMemberName("AcceptsExpression");
			xamlUserType32.AddMemberName("Description");
			xamlUserType32.AddMemberName("HeaderTemplate");
			xamlUserType32.AddMemberName("IsWrapEnabled");
			xamlUserType32.AddMemberName("LargeChange");
			xamlUserType32.AddMemberName("NumberFormatter");
			xamlUserType32.AddMemberName("PlaceholderText");
			xamlUserType32.AddMemberName("PreventKeyboardDisplayOnProgrammaticFocus");
			xamlUserType32.AddMemberName("SelectionFlyout");
			xamlUserType32.AddMemberName("SelectionHighlightColor");
			xamlUserType32.AddMemberName("SmallChange");
			xamlUserType32.AddMemberName("Text");
			xamlUserType32.AddMemberName("TextReadingOrder");
			xamlUserType32.AddMemberName("ValidationMode");
			result = xamlUserType32;
			break;
		}
		case 38:
		{
			XamlUserType xamlUserType31 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType31.StaticInitializer = StaticInitializer_38_NumberBoxSpinButtonPlacementMode;
			xamlUserType31.AddEnumValue("Hidden", NumberBoxSpinButtonPlacementMode.Hidden);
			xamlUserType31.AddEnumValue("Compact", NumberBoxSpinButtonPlacementMode.Compact);
			xamlUserType31.AddEnumValue("Inline", NumberBoxSpinButtonPlacementMode.Inline);
			result = xamlUserType31;
			break;
		}
		case 39:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 40:
		{
			XamlUserType xamlUserType30 = new XamlUserType(this, fullName, type, null);
			xamlUserType30.StaticInitializer = StaticInitializer_40_INumberFormatter2;
			xamlUserType30.SetIsReturnTypeStub();
			result = xamlUserType30;
			break;
		}
		case 41:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 42:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 43:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 44:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 45:
		{
			XamlUserType xamlUserType29 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType29.StaticInitializer = StaticInitializer_45_NumberBoxValidationMode;
			xamlUserType29.AddEnumValue("InvalidInputOverwritten", NumberBoxValidationMode.InvalidInputOverwritten);
			xamlUserType29.AddEnumValue("Disabled", NumberBoxValidationMode.Disabled);
			result = xamlUserType29;
			break;
		}
		case 46:
		{
			XamlUserType xamlUserType28 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType28.Activator = Activate_46_CountdownView;
			xamlUserType28.StaticInitializer = StaticInitializer_46_CountdownView;
			xamlUserType28.SetIsLocalType();
			result = xamlUserType28;
			break;
		}
		case 47:
		{
			XamlUserType xamlUserType27 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType27.StaticInitializer = StaticInitializer_47_CountdownWindow;
			xamlUserType27.AddMemberName("IconShutdown");
			xamlUserType27.AddMemberName("IconRestart");
			xamlUserType27.AddMemberName("IconAdvancedRestart");
			xamlUserType27.AddMemberName("IconFirmware");
			xamlUserType27.AddMemberName("IconHibernate");
			xamlUserType27.AddMemberName("IconSleep");
			xamlUserType27.SetIsLocalType();
			result = xamlUserType27;
			break;
		}
		case 48:
		{
			XamlUserType xamlUserType26 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.VirtualizingLayout"));
			xamlUserType26.Activator = Activate_48_StackLayout;
			xamlUserType26.StaticInitializer = StaticInitializer_48_StackLayout;
			xamlUserType26.AddMemberName("Spacing");
			xamlUserType26.AddMemberName("Orientation");
			result = xamlUserType26;
			break;
		}
		case 49:
		{
			XamlUserType xamlUserType25 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType25.Activator = Activate_49_DiagView;
			xamlUserType25.StaticInitializer = StaticInitializer_49_DiagView;
			xamlUserType25.SetIsLocalType();
			result = xamlUserType25;
			break;
		}
		case 50:
		{
			XamlUserType xamlUserType24 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType24.Activator = Activate_50_HotkeyView;
			xamlUserType24.StaticInitializer = StaticInitializer_50_HotkeyView;
			xamlUserType24.SetIsLocalType();
			result = xamlUserType24;
			break;
		}
		case 51:
		{
			XamlUserType xamlUserType23 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType23.Activator = Activate_51_HubPageView;
			xamlUserType23.StaticInitializer = StaticInitializer_51_HubPageView;
			xamlUserType23.SetIsLocalType();
			result = xamlUserType23;
			break;
		}
		case 52:
		{
			XamlUserType xamlUserType22 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType22.Activator = Activate_52_NetDoctorView;
			xamlUserType22.StaticInitializer = StaticInitializer_52_NetDoctorView;
			xamlUserType22.SetIsLocalType();
			result = xamlUserType22;
			break;
		}
		case 53:
		{
			XamlUserType xamlUserType21 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType21.Activator = Activate_53_NetworkPlusView;
			xamlUserType21.StaticInitializer = StaticInitializer_53_NetworkPlusView;
			xamlUserType21.SetIsLocalType();
			result = xamlUserType21;
			break;
		}
		case 54:
		{
			XamlUserType xamlUserType20 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType20.Activator = Activate_54_ProcsView;
			xamlUserType20.StaticInitializer = StaticInitializer_54_ProcsView;
			xamlUserType20.SetIsLocalType();
			result = xamlUserType20;
			break;
		}
		case 55:
		{
			XamlUserType xamlUserType19 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType19.Activator = Activate_55_ReinstallView;
			xamlUserType19.StaticInitializer = StaticInitializer_55_ReinstallView;
			xamlUserType19.SetIsLocalType();
			result = xamlUserType19;
			break;
		}
		case 56:
		{
			XamlUserType xamlUserType18 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType18.Activator = Activate_56_RestorePointView;
			xamlUserType18.StaticInitializer = StaticInitializer_56_RestorePointView;
			xamlUserType18.SetIsLocalType();
			result = xamlUserType18;
			break;
		}
		case 57:
		{
			XamlUserType xamlUserType17 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType17.Activator = Activate_57_ServicesView;
			xamlUserType17.StaticInitializer = StaticInitializer_57_ServicesView;
			xamlUserType17.SetIsLocalType();
			result = xamlUserType17;
			break;
		}
		case 58:
		{
			XamlUserType xamlUserType16 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentControl"));
			xamlUserType16.Activator = Activate_58_Expander;
			xamlUserType16.StaticInitializer = StaticInitializer_58_Expander;
			xamlUserType16.AddMemberName("Header");
			xamlUserType16.AddMemberName("IsExpanded");
			xamlUserType16.AddMemberName("ExpandDirection");
			xamlUserType16.AddMemberName("HeaderTemplate");
			xamlUserType16.AddMemberName("HeaderTemplateSelector");
			xamlUserType16.AddMemberName("TemplateSettings");
			result = xamlUserType16;
			break;
		}
		case 59:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 60:
		{
			XamlUserType xamlUserType15 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType15.StaticInitializer = StaticInitializer_60_ExpandDirection;
			xamlUserType15.AddEnumValue("Down", ExpandDirection.Down);
			xamlUserType15.AddEnumValue("Up", ExpandDirection.Up);
			result = xamlUserType15;
			break;
		}
		case 61:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 62:
		{
			XamlUserType xamlUserType14 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType14.StaticInitializer = StaticInitializer_62_ExpanderTemplateSettings;
			xamlUserType14.SetIsReturnTypeStub();
			result = xamlUserType14;
			break;
		}
		case 63:
		{
			XamlUserType xamlUserType13 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType13.Activator = Activate_63_ColorPicker;
			xamlUserType13.StaticInitializer = StaticInitializer_63_ColorPicker;
			xamlUserType13.AddMemberName("IsAlphaEnabled");
			xamlUserType13.AddMemberName("IsAlphaSliderVisible");
			xamlUserType13.AddMemberName("IsHexInputVisible");
			xamlUserType13.AddMemberName("IsColorSliderVisible");
			xamlUserType13.AddMemberName("Color");
			xamlUserType13.AddMemberName("ColorSpectrumComponents");
			xamlUserType13.AddMemberName("ColorSpectrumShape");
			xamlUserType13.AddMemberName("IsAlphaTextInputVisible");
			xamlUserType13.AddMemberName("IsColorChannelTextInputVisible");
			xamlUserType13.AddMemberName("IsColorPreviewVisible");
			xamlUserType13.AddMemberName("IsColorSpectrumVisible");
			xamlUserType13.AddMemberName("IsMoreButtonVisible");
			xamlUserType13.AddMemberName("MaxHue");
			xamlUserType13.AddMemberName("MaxSaturation");
			xamlUserType13.AddMemberName("MaxValue");
			xamlUserType13.AddMemberName("MinHue");
			xamlUserType13.AddMemberName("MinSaturation");
			xamlUserType13.AddMemberName("MinValue");
			xamlUserType13.AddMemberName("Orientation");
			xamlUserType13.AddMemberName("PreviousColor");
			result = xamlUserType13;
			break;
		}
		case 64:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"))
			{
				StaticInitializer = StaticInitializer_64_Color
			};
			break;
		case 65:
		{
			XamlUserType xamlUserType12 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType12.StaticInitializer = StaticInitializer_65_ColorSpectrumComponents;
			xamlUserType12.AddEnumValue("HueValue", ColorSpectrumComponents.HueValue);
			xamlUserType12.AddEnumValue("ValueHue", ColorSpectrumComponents.ValueHue);
			xamlUserType12.AddEnumValue("HueSaturation", ColorSpectrumComponents.HueSaturation);
			xamlUserType12.AddEnumValue("SaturationHue", ColorSpectrumComponents.SaturationHue);
			xamlUserType12.AddEnumValue("SaturationValue", ColorSpectrumComponents.SaturationValue);
			xamlUserType12.AddEnumValue("ValueSaturation", ColorSpectrumComponents.ValueSaturation);
			result = xamlUserType12;
			break;
		}
		case 66:
		{
			XamlUserType xamlUserType11 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType11.StaticInitializer = StaticInitializer_66_ColorSpectrumShape;
			xamlUserType11.AddEnumValue("Box", ColorSpectrumShape.Box);
			xamlUserType11.AddEnumValue("Ring", ColorSpectrumShape.Ring);
			result = xamlUserType11;
			break;
		}
		case 67:
		{
			XamlUserType xamlUserType10 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType10.SetBoxedType(GetXamlTypeByName("Windows.UI.Color"));
			xamlUserType10.BoxInstance = xamlUserType10.BoxType<Color>;
			xamlUserType10.StaticInitializer = StaticInitializer_67_Nullable;
			xamlUserType10.SetIsReturnTypeStub();
			result = xamlUserType10;
			break;
		}
		case 68:
		{
			XamlUserType xamlUserType9 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType9.Activator = Activate_68_SettingsView;
			xamlUserType9.StaticInitializer = StaticInitializer_68_SettingsView;
			xamlUserType9.SetIsLocalType();
			result = xamlUserType9;
			break;
		}
		case 69:
		{
			XamlUserType xamlUserType8 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType8.Activator = Activate_69_StartupView;
			xamlUserType8.StaticInitializer = StaticInitializer_69_StartupView;
			xamlUserType8.AddMemberName("StartupFolderIcon");
			xamlUserType8.SetIsLocalType();
			result = xamlUserType8;
			break;
		}
		case 70:
		{
			XamlUserType xamlUserType7 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType7.Activator = Activate_70_SysInfoView;
			xamlUserType7.StaticInitializer = StaticInitializer_70_SysInfoView;
			xamlUserType7.SetIsLocalType();
			result = xamlUserType7;
			break;
		}
		case 71:
		{
			XamlUserType xamlUserType6 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType6.Activator = Activate_71_TasksView;
			xamlUserType6.StaticInitializer = StaticInitializer_71_TasksView;
			xamlUserType6.SetIsLocalType();
			result = xamlUserType6;
			break;
		}
		case 72:
		{
			XamlUserType xamlUserType5 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType5.StaticInitializer = StaticInitializer_72_TogglesView;
			xamlUserType5.SetIsLocalType();
			result = xamlUserType5;
			break;
		}
		case 73:
		{
			XamlUserType xamlUserType4 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType4.Activator = Activate_73_TrayView;
			xamlUserType4.StaticInitializer = StaticInitializer_73_TrayView;
			xamlUserType4.AddMemberName("TrayIconGeometry");
			xamlUserType4.AddMemberName("MergeIconGeometry");
			xamlUserType4.SetIsLocalType();
			result = xamlUserType4;
			break;
		}
		case 74:
		{
			XamlUserType xamlUserType3 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType3.Activator = Activate_74_WindowsUpdateView;
			xamlUserType3.StaticInitializer = StaticInitializer_74_WindowsUpdateView;
			xamlUserType3.SetIsLocalType();
			result = xamlUserType3;
			break;
		}
		case 75:
		{
			XamlUserType xamlUserType2 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType2.Activator = Activate_75_TreeViewNode;
			xamlUserType2.StaticInitializer = StaticInitializer_75_TreeViewNode;
			xamlUserType2.AddMemberName("Children");
			xamlUserType2.AddMemberName("Content");
			xamlUserType2.AddMemberName("Depth");
			xamlUserType2.AddMemberName("HasChildren");
			xamlUserType2.AddMemberName("HasUnrealizedChildren");
			xamlUserType2.AddMemberName("IsExpanded");
			xamlUserType2.AddMemberName("Parent");
			xamlUserType2.SetIsBindable();
			result = xamlUserType2;
			break;
		}
		case 76:
		{
			XamlUserType xamlUserType = new XamlUserType(this, fullName, type, null);
			xamlUserType.StaticInitializer = StaticInitializer_76_IList;
			xamlUserType.CollectionAdd = VectorAdd_76_IList;
			xamlUserType.SetIsReturnTypeStub();
			result = xamlUserType;
			break;
		}
		}
		return result;
	}

	private IXamlType CheckOtherMetadataProvidersForName(string typeName)
	{
		IXamlType xamlType = null;
		IXamlType result = null;
		foreach (IXamlMetadataProvider otherProvider in OtherProviders)
		{
			xamlType = otherProvider.GetXamlType(typeName);
			if (xamlType != null)
			{
				if (xamlType.IsConstructible)
				{
					return xamlType;
				}
				result = xamlType;
			}
		}
		return result;
	}

	private IXamlType CheckOtherMetadataProvidersForType(Type type)
	{
		IXamlType xamlType = null;
		IXamlType result = null;
		foreach (IXamlMetadataProvider otherProvider in OtherProviders)
		{
			xamlType = otherProvider.GetXamlType(type);
			if (xamlType != null)
			{
				if (xamlType.IsConstructible)
				{
					return xamlType;
				}
				result = xamlType;
			}
		}
		return result;
	}

	private object get_0_XamlControlsResources_UseCompactResources(object instance)
	{
		return ((XamlControlsResources)instance).UseCompactResources;
	}

	private void set_0_XamlControlsResources_UseCompactResources(object instance, object Value)
	{
		((XamlControlsResources)instance).UseCompactResources = (bool)Value;
	}

	private object get_1_SectionView_SettingsIconGeometry(object instance)
	{
		return ((SectionView)instance).SettingsIconGeometry;
	}

	private object get_2_ProgressRing_IsActive(object instance)
	{
		return ((ProgressRing)instance).IsActive;
	}

	private void set_2_ProgressRing_IsActive(object instance, object Value)
	{
		((ProgressRing)instance).IsActive = (bool)Value;
	}

	private object get_3_ProgressRing_IsIndeterminate(object instance)
	{
		return ((ProgressRing)instance).IsIndeterminate;
	}

	private void set_3_ProgressRing_IsIndeterminate(object instance, object Value)
	{
		((ProgressRing)instance).IsIndeterminate = (bool)Value;
	}

	private object get_4_ProgressRing_Maximum(object instance)
	{
		return ((ProgressRing)instance).Maximum;
	}

	private void set_4_ProgressRing_Maximum(object instance, object Value)
	{
		((ProgressRing)instance).Maximum = (double)Value;
	}

	private object get_5_ProgressRing_Minimum(object instance)
	{
		return ((ProgressRing)instance).Minimum;
	}

	private void set_5_ProgressRing_Minimum(object instance, object Value)
	{
		((ProgressRing)instance).Minimum = (double)Value;
	}

	private object get_6_ProgressRing_TemplateSettings(object instance)
	{
		return ((ProgressRing)instance).TemplateSettings;
	}

	private object get_7_ProgressRing_Value(object instance)
	{
		return ((ProgressRing)instance).Value;
	}

	private void set_7_ProgressRing_Value(object instance, object Value)
	{
		((ProgressRing)instance).Value = (double)Value;
	}

	private object get_8_MainWindow_CurrentCustomization(object instance)
	{
		return ((MainWindow)instance).CurrentCustomization;
	}

	private object get_9_Thickness_Left(object instance)
	{
		return ((Thickness)instance).Left;
	}

	private void set_9_Thickness_Left(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Left = (double)Value;
	}

	private object get_10_Thickness_Top(object instance)
	{
		return ((Thickness)instance).Top;
	}

	private void set_10_Thickness_Top(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Top = (double)Value;
	}

	private object get_11_Thickness_Right(object instance)
	{
		return ((Thickness)instance).Right;
	}

	private void set_11_Thickness_Right(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Right = (double)Value;
	}

	private object get_12_Thickness_Bottom(object instance)
	{
		return ((Thickness)instance).Bottom;
	}

	private void set_12_Thickness_Bottom(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Bottom = (double)Value;
	}

	private object get_13_ProgressBar_IsIndeterminate(object instance)
	{
		return ((ProgressBar)instance).IsIndeterminate;
	}

	private void set_13_ProgressBar_IsIndeterminate(object instance, object Value)
	{
		((ProgressBar)instance).IsIndeterminate = (bool)Value;
	}

	private object get_14_ProgressBar_ShowError(object instance)
	{
		return ((ProgressBar)instance).ShowError;
	}

	private void set_14_ProgressBar_ShowError(object instance, object Value)
	{
		((ProgressBar)instance).ShowError = (bool)Value;
	}

	private object get_15_ProgressBar_ShowPaused(object instance)
	{
		return ((ProgressBar)instance).ShowPaused;
	}

	private void set_15_ProgressBar_ShowPaused(object instance, object Value)
	{
		((ProgressBar)instance).ShowPaused = (bool)Value;
	}

	private object get_16_ProgressBar_TemplateSettings(object instance)
	{
		return ((ProgressBar)instance).TemplateSettings;
	}

	private object get_17_ItemsRepeater_ItemTemplate(object instance)
	{
		return ((ItemsRepeater)instance).ItemTemplate;
	}

	private void set_17_ItemsRepeater_ItemTemplate(object instance, object Value)
	{
		((ItemsRepeater)instance).ItemTemplate = Value;
	}

	private object get_18_ItemsRepeater_Layout(object instance)
	{
		return ((ItemsRepeater)instance).Layout;
	}

	private void set_18_ItemsRepeater_Layout(object instance, object Value)
	{
		((ItemsRepeater)instance).Layout = (Layout)Value;
	}

	private object get_19_ItemsRepeater_Background(object instance)
	{
		return ((ItemsRepeater)instance).Background;
	}

	private void set_19_ItemsRepeater_Background(object instance, object Value)
	{
		((ItemsRepeater)instance).Background = (Brush)Value;
	}

	private object get_20_ItemsRepeater_HorizontalCacheLength(object instance)
	{
		return ((ItemsRepeater)instance).HorizontalCacheLength;
	}

	private void set_20_ItemsRepeater_HorizontalCacheLength(object instance, object Value)
	{
		((ItemsRepeater)instance).HorizontalCacheLength = (double)Value;
	}

	private object get_21_ItemsRepeater_ItemTransitionProvider(object instance)
	{
		return ((ItemsRepeater)instance).ItemTransitionProvider;
	}

	private void set_21_ItemsRepeater_ItemTransitionProvider(object instance, object Value)
	{
		((ItemsRepeater)instance).ItemTransitionProvider = (ItemCollectionTransitionProvider)Value;
	}

	private object get_22_ItemsRepeater_ItemsSource(object instance)
	{
		return ((ItemsRepeater)instance).ItemsSource;
	}

	private void set_22_ItemsRepeater_ItemsSource(object instance, object Value)
	{
		((ItemsRepeater)instance).ItemsSource = Value;
	}

	private object get_23_ItemsRepeater_ItemsSourceView(object instance)
	{
		return ((ItemsRepeater)instance).ItemsSourceView;
	}

	private object get_24_ItemsRepeater_VerticalCacheLength(object instance)
	{
		return ((ItemsRepeater)instance).VerticalCacheLength;
	}

	private void set_24_ItemsRepeater_VerticalCacheLength(object instance, object Value)
	{
		((ItemsRepeater)instance).VerticalCacheLength = (double)Value;
	}

	private object get_25_UniformGridLayout_MinItemWidth(object instance)
	{
		return ((UniformGridLayout)instance).MinItemWidth;
	}

	private void set_25_UniformGridLayout_MinItemWidth(object instance, object Value)
	{
		((UniformGridLayout)instance).MinItemWidth = (double)Value;
	}

	private object get_26_UniformGridLayout_MinItemHeight(object instance)
	{
		return ((UniformGridLayout)instance).MinItemHeight;
	}

	private void set_26_UniformGridLayout_MinItemHeight(object instance, object Value)
	{
		((UniformGridLayout)instance).MinItemHeight = (double)Value;
	}

	private object get_27_UniformGridLayout_MinColumnSpacing(object instance)
	{
		return ((UniformGridLayout)instance).MinColumnSpacing;
	}

	private void set_27_UniformGridLayout_MinColumnSpacing(object instance, object Value)
	{
		((UniformGridLayout)instance).MinColumnSpacing = (double)Value;
	}

	private object get_28_UniformGridLayout_MinRowSpacing(object instance)
	{
		return ((UniformGridLayout)instance).MinRowSpacing;
	}

	private void set_28_UniformGridLayout_MinRowSpacing(object instance, object Value)
	{
		((UniformGridLayout)instance).MinRowSpacing = (double)Value;
	}

	private object get_29_UniformGridLayout_ItemsStretch(object instance)
	{
		return ((UniformGridLayout)instance).ItemsStretch;
	}

	private void set_29_UniformGridLayout_ItemsStretch(object instance, object Value)
	{
		((UniformGridLayout)instance).ItemsStretch = (UniformGridLayoutItemsStretch)Value;
	}

	private object get_30_UniformGridLayout_MaximumRowsOrColumns(object instance)
	{
		return ((UniformGridLayout)instance).MaximumRowsOrColumns;
	}

	private void set_30_UniformGridLayout_MaximumRowsOrColumns(object instance, object Value)
	{
		((UniformGridLayout)instance).MaximumRowsOrColumns = (int)Value;
	}

	private object get_31_UniformGridLayout_ItemsJustification(object instance)
	{
		return ((UniformGridLayout)instance).ItemsJustification;
	}

	private void set_31_UniformGridLayout_ItemsJustification(object instance, object Value)
	{
		((UniformGridLayout)instance).ItemsJustification = (UniformGridLayoutItemsJustification)Value;
	}

	private object get_32_UniformGridLayout_Orientation(object instance)
	{
		return ((UniformGridLayout)instance).Orientation;
	}

	private void set_32_UniformGridLayout_Orientation(object instance, object Value)
	{
		((UniformGridLayout)instance).Orientation = (Orientation)Value;
	}

	private object get_33_Layout_IndexBasedLayoutOrientation(object instance)
	{
		return ((Layout)instance).IndexBasedLayoutOrientation;
	}

	private object get_34_NumberBox_Header(object instance)
	{
		return ((NumberBox)instance).Header;
	}

	private void set_34_NumberBox_Header(object instance, object Value)
	{
		((NumberBox)instance).Header = Value;
	}

	private object get_35_NumberBox_Value(object instance)
	{
		return ((NumberBox)instance).Value;
	}

	private void set_35_NumberBox_Value(object instance, object Value)
	{
		((NumberBox)instance).Value = (double)Value;
	}

	private object get_36_NumberBox_Minimum(object instance)
	{
		return ((NumberBox)instance).Minimum;
	}

	private void set_36_NumberBox_Minimum(object instance, object Value)
	{
		((NumberBox)instance).Minimum = (double)Value;
	}

	private object get_37_NumberBox_Maximum(object instance)
	{
		return ((NumberBox)instance).Maximum;
	}

	private void set_37_NumberBox_Maximum(object instance, object Value)
	{
		((NumberBox)instance).Maximum = (double)Value;
	}

	private object get_38_NumberBox_SpinButtonPlacementMode(object instance)
	{
		return ((NumberBox)instance).SpinButtonPlacementMode;
	}

	private void set_38_NumberBox_SpinButtonPlacementMode(object instance, object Value)
	{
		((NumberBox)instance).SpinButtonPlacementMode = (NumberBoxSpinButtonPlacementMode)Value;
	}

	private object get_39_NumberBox_AcceptsExpression(object instance)
	{
		return ((NumberBox)instance).AcceptsExpression;
	}

	private void set_39_NumberBox_AcceptsExpression(object instance, object Value)
	{
		((NumberBox)instance).AcceptsExpression = (bool)Value;
	}

	private object get_40_NumberBox_Description(object instance)
	{
		return ((NumberBox)instance).Description;
	}

	private void set_40_NumberBox_Description(object instance, object Value)
	{
		((NumberBox)instance).Description = Value;
	}

	private object get_41_NumberBox_HeaderTemplate(object instance)
	{
		return ((NumberBox)instance).HeaderTemplate;
	}

	private void set_41_NumberBox_HeaderTemplate(object instance, object Value)
	{
		((NumberBox)instance).HeaderTemplate = (DataTemplate)Value;
	}

	private object get_42_NumberBox_IsWrapEnabled(object instance)
	{
		return ((NumberBox)instance).IsWrapEnabled;
	}

	private void set_42_NumberBox_IsWrapEnabled(object instance, object Value)
	{
		((NumberBox)instance).IsWrapEnabled = (bool)Value;
	}

	private object get_43_NumberBox_LargeChange(object instance)
	{
		return ((NumberBox)instance).LargeChange;
	}

	private void set_43_NumberBox_LargeChange(object instance, object Value)
	{
		((NumberBox)instance).LargeChange = (double)Value;
	}

	private object get_44_NumberBox_NumberFormatter(object instance)
	{
		return ((NumberBox)instance).NumberFormatter;
	}

	private void set_44_NumberBox_NumberFormatter(object instance, object Value)
	{
		((NumberBox)instance).NumberFormatter = (INumberFormatter2)Value;
	}

	private object get_45_NumberBox_PlaceholderText(object instance)
	{
		return ((NumberBox)instance).PlaceholderText;
	}

	private void set_45_NumberBox_PlaceholderText(object instance, object Value)
	{
		((NumberBox)instance).PlaceholderText = (string)Value;
	}

	private object get_46_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus(object instance)
	{
		return ((NumberBox)instance).PreventKeyboardDisplayOnProgrammaticFocus;
	}

	private void set_46_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus(object instance, object Value)
	{
		((NumberBox)instance).PreventKeyboardDisplayOnProgrammaticFocus = (bool)Value;
	}

	private object get_47_NumberBox_SelectionFlyout(object instance)
	{
		return ((NumberBox)instance).SelectionFlyout;
	}

	private void set_47_NumberBox_SelectionFlyout(object instance, object Value)
	{
		((NumberBox)instance).SelectionFlyout = (FlyoutBase)Value;
	}

	private object get_48_NumberBox_SelectionHighlightColor(object instance)
	{
		return ((NumberBox)instance).SelectionHighlightColor;
	}

	private void set_48_NumberBox_SelectionHighlightColor(object instance, object Value)
	{
		((NumberBox)instance).SelectionHighlightColor = (SolidColorBrush)Value;
	}

	private object get_49_NumberBox_SmallChange(object instance)
	{
		return ((NumberBox)instance).SmallChange;
	}

	private void set_49_NumberBox_SmallChange(object instance, object Value)
	{
		((NumberBox)instance).SmallChange = (double)Value;
	}

	private object get_50_NumberBox_Text(object instance)
	{
		return ((NumberBox)instance).Text;
	}

	private void set_50_NumberBox_Text(object instance, object Value)
	{
		((NumberBox)instance).Text = (string)Value;
	}

	private object get_51_NumberBox_TextReadingOrder(object instance)
	{
		return ((NumberBox)instance).TextReadingOrder;
	}

	private void set_51_NumberBox_TextReadingOrder(object instance, object Value)
	{
		((NumberBox)instance).TextReadingOrder = (TextReadingOrder)Value;
	}

	private object get_52_NumberBox_ValidationMode(object instance)
	{
		return ((NumberBox)instance).ValidationMode;
	}

	private void set_52_NumberBox_ValidationMode(object instance, object Value)
	{
		((NumberBox)instance).ValidationMode = (NumberBoxValidationMode)Value;
	}

	private object get_53_CountdownWindow_IconShutdown(object instance)
	{
		return ((CountdownWindow)instance).IconShutdown;
	}

	private object get_54_CountdownWindow_IconRestart(object instance)
	{
		return ((CountdownWindow)instance).IconRestart;
	}

	private object get_55_CountdownWindow_IconAdvancedRestart(object instance)
	{
		return ((CountdownWindow)instance).IconAdvancedRestart;
	}

	private object get_56_CountdownWindow_IconFirmware(object instance)
	{
		return ((CountdownWindow)instance).IconFirmware;
	}

	private object get_57_CountdownWindow_IconHibernate(object instance)
	{
		return ((CountdownWindow)instance).IconHibernate;
	}

	private object get_58_CountdownWindow_IconSleep(object instance)
	{
		return ((CountdownWindow)instance).IconSleep;
	}

	private object get_59_StackLayout_Spacing(object instance)
	{
		return ((StackLayout)instance).Spacing;
	}

	private void set_59_StackLayout_Spacing(object instance, object Value)
	{
		((StackLayout)instance).Spacing = (double)Value;
	}

	private object get_60_StackLayout_Orientation(object instance)
	{
		return ((StackLayout)instance).Orientation;
	}

	private void set_60_StackLayout_Orientation(object instance, object Value)
	{
		((StackLayout)instance).Orientation = (Orientation)Value;
	}

	private object get_61_Expander_Header(object instance)
	{
		return ((Expander)instance).Header;
	}

	private void set_61_Expander_Header(object instance, object Value)
	{
		((Expander)instance).Header = Value;
	}

	private object get_62_Expander_IsExpanded(object instance)
	{
		return ((Expander)instance).IsExpanded;
	}

	private void set_62_Expander_IsExpanded(object instance, object Value)
	{
		((Expander)instance).IsExpanded = (bool)Value;
	}

	private object get_63_Expander_ExpandDirection(object instance)
	{
		return ((Expander)instance).ExpandDirection;
	}

	private void set_63_Expander_ExpandDirection(object instance, object Value)
	{
		((Expander)instance).ExpandDirection = (ExpandDirection)Value;
	}

	private object get_64_Expander_HeaderTemplate(object instance)
	{
		return ((Expander)instance).HeaderTemplate;
	}

	private void set_64_Expander_HeaderTemplate(object instance, object Value)
	{
		((Expander)instance).HeaderTemplate = (DataTemplate)Value;
	}

	private object get_65_Expander_HeaderTemplateSelector(object instance)
	{
		return ((Expander)instance).HeaderTemplateSelector;
	}

	private void set_65_Expander_HeaderTemplateSelector(object instance, object Value)
	{
		((Expander)instance).HeaderTemplateSelector = (DataTemplateSelector)Value;
	}

	private object get_66_Expander_TemplateSettings(object instance)
	{
		return ((Expander)instance).TemplateSettings;
	}

	private object get_67_ColorPicker_IsAlphaEnabled(object instance)
	{
		return ((ColorPicker)instance).IsAlphaEnabled;
	}

	private void set_67_ColorPicker_IsAlphaEnabled(object instance, object Value)
	{
		((ColorPicker)instance).IsAlphaEnabled = (bool)Value;
	}

	private object get_68_ColorPicker_IsAlphaSliderVisible(object instance)
	{
		return ((ColorPicker)instance).IsAlphaSliderVisible;
	}

	private void set_68_ColorPicker_IsAlphaSliderVisible(object instance, object Value)
	{
		((ColorPicker)instance).IsAlphaSliderVisible = (bool)Value;
	}

	private object get_69_ColorPicker_IsHexInputVisible(object instance)
	{
		return ((ColorPicker)instance).IsHexInputVisible;
	}

	private void set_69_ColorPicker_IsHexInputVisible(object instance, object Value)
	{
		((ColorPicker)instance).IsHexInputVisible = (bool)Value;
	}

	private object get_70_ColorPicker_IsColorSliderVisible(object instance)
	{
		return ((ColorPicker)instance).IsColorSliderVisible;
	}

	private void set_70_ColorPicker_IsColorSliderVisible(object instance, object Value)
	{
		((ColorPicker)instance).IsColorSliderVisible = (bool)Value;
	}

	private object get_71_ColorPicker_Color(object instance)
	{
		return ((ColorPicker)instance).Color;
	}

	private void set_71_ColorPicker_Color(object instance, object Value)
	{
		((ColorPicker)instance).Color = (Color)Value;
	}

	private object get_72_ColorPicker_ColorSpectrumComponents(object instance)
	{
		return ((ColorPicker)instance).ColorSpectrumComponents;
	}

	private void set_72_ColorPicker_ColorSpectrumComponents(object instance, object Value)
	{
		((ColorPicker)instance).ColorSpectrumComponents = (ColorSpectrumComponents)Value;
	}

	private object get_73_ColorPicker_ColorSpectrumShape(object instance)
	{
		return ((ColorPicker)instance).ColorSpectrumShape;
	}

	private void set_73_ColorPicker_ColorSpectrumShape(object instance, object Value)
	{
		((ColorPicker)instance).ColorSpectrumShape = (ColorSpectrumShape)Value;
	}

	private object get_74_ColorPicker_IsAlphaTextInputVisible(object instance)
	{
		return ((ColorPicker)instance).IsAlphaTextInputVisible;
	}

	private void set_74_ColorPicker_IsAlphaTextInputVisible(object instance, object Value)
	{
		((ColorPicker)instance).IsAlphaTextInputVisible = (bool)Value;
	}

	private object get_75_ColorPicker_IsColorChannelTextInputVisible(object instance)
	{
		return ((ColorPicker)instance).IsColorChannelTextInputVisible;
	}

	private void set_75_ColorPicker_IsColorChannelTextInputVisible(object instance, object Value)
	{
		((ColorPicker)instance).IsColorChannelTextInputVisible = (bool)Value;
	}

	private object get_76_ColorPicker_IsColorPreviewVisible(object instance)
	{
		return ((ColorPicker)instance).IsColorPreviewVisible;
	}

	private void set_76_ColorPicker_IsColorPreviewVisible(object instance, object Value)
	{
		((ColorPicker)instance).IsColorPreviewVisible = (bool)Value;
	}

	private object get_77_ColorPicker_IsColorSpectrumVisible(object instance)
	{
		return ((ColorPicker)instance).IsColorSpectrumVisible;
	}

	private void set_77_ColorPicker_IsColorSpectrumVisible(object instance, object Value)
	{
		((ColorPicker)instance).IsColorSpectrumVisible = (bool)Value;
	}

	private object get_78_ColorPicker_IsMoreButtonVisible(object instance)
	{
		return ((ColorPicker)instance).IsMoreButtonVisible;
	}

	private void set_78_ColorPicker_IsMoreButtonVisible(object instance, object Value)
	{
		((ColorPicker)instance).IsMoreButtonVisible = (bool)Value;
	}

	private object get_79_ColorPicker_MaxHue(object instance)
	{
		return ((ColorPicker)instance).MaxHue;
	}

	private void set_79_ColorPicker_MaxHue(object instance, object Value)
	{
		((ColorPicker)instance).MaxHue = (int)Value;
	}

	private object get_80_ColorPicker_MaxSaturation(object instance)
	{
		return ((ColorPicker)instance).MaxSaturation;
	}

	private void set_80_ColorPicker_MaxSaturation(object instance, object Value)
	{
		((ColorPicker)instance).MaxSaturation = (int)Value;
	}

	private object get_81_ColorPicker_MaxValue(object instance)
	{
		return ((ColorPicker)instance).MaxValue;
	}

	private void set_81_ColorPicker_MaxValue(object instance, object Value)
	{
		((ColorPicker)instance).MaxValue = (int)Value;
	}

	private object get_82_ColorPicker_MinHue(object instance)
	{
		return ((ColorPicker)instance).MinHue;
	}

	private void set_82_ColorPicker_MinHue(object instance, object Value)
	{
		((ColorPicker)instance).MinHue = (int)Value;
	}

	private object get_83_ColorPicker_MinSaturation(object instance)
	{
		return ((ColorPicker)instance).MinSaturation;
	}

	private void set_83_ColorPicker_MinSaturation(object instance, object Value)
	{
		((ColorPicker)instance).MinSaturation = (int)Value;
	}

	private object get_84_ColorPicker_MinValue(object instance)
	{
		return ((ColorPicker)instance).MinValue;
	}

	private void set_84_ColorPicker_MinValue(object instance, object Value)
	{
		((ColorPicker)instance).MinValue = (int)Value;
	}

	private object get_85_ColorPicker_Orientation(object instance)
	{
		return ((ColorPicker)instance).Orientation;
	}

	private void set_85_ColorPicker_Orientation(object instance, object Value)
	{
		((ColorPicker)instance).Orientation = (Orientation)Value;
	}

	private object get_86_ColorPicker_PreviousColor(object instance)
	{
		return ((ColorPicker)instance).PreviousColor;
	}

	private void set_86_ColorPicker_PreviousColor(object instance, object Value)
	{
		((ColorPicker)instance).PreviousColor = (Color?)Value;
	}

	private object get_87_StartupView_StartupFolderIcon(object instance)
	{
		return ((StartupView)instance).StartupFolderIcon;
	}

	private object get_88_TrayView_TrayIconGeometry(object instance)
	{
		return ((TrayView)instance).TrayIconGeometry;
	}

	private object get_89_TrayView_MergeIconGeometry(object instance)
	{
		return ((TrayView)instance).MergeIconGeometry;
	}

	private object get_90_TreeViewNode_Children(object instance)
	{
		return ((TreeViewNode)instance).Children;
	}

	private object get_91_TreeViewNode_Content(object instance)
	{
		return ((TreeViewNode)instance).Content;
	}

	private void set_91_TreeViewNode_Content(object instance, object Value)
	{
		((TreeViewNode)instance).Content = Value;
	}

	private object get_92_TreeViewNode_Depth(object instance)
	{
		return ((TreeViewNode)instance).Depth;
	}

	private object get_93_TreeViewNode_HasChildren(object instance)
	{
		return ((TreeViewNode)instance).HasChildren;
	}

	private object get_94_TreeViewNode_HasUnrealizedChildren(object instance)
	{
		return ((TreeViewNode)instance).HasUnrealizedChildren;
	}

	private void set_94_TreeViewNode_HasUnrealizedChildren(object instance, object Value)
	{
		((TreeViewNode)instance).HasUnrealizedChildren = (bool)Value;
	}

	private object get_95_TreeViewNode_IsExpanded(object instance)
	{
		return ((TreeViewNode)instance).IsExpanded;
	}

	private void set_95_TreeViewNode_IsExpanded(object instance, object Value)
	{
		((TreeViewNode)instance).IsExpanded = (bool)Value;
	}

	private object get_96_TreeViewNode_Parent(object instance)
	{
		return ((TreeViewNode)instance).Parent;
	}

	private IXamlMember CreateXamlMember(string longMemberName)
	{
		XamlMember xamlMember = null;
		switch (longMemberName)
		{
		case "Microsoft.UI.Xaml.Controls.XamlControlsResources.UseCompactResources":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.XamlControlsResources");
			xamlMember = new XamlMember(this, "UseCompactResources", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_0_XamlControlsResources_UseCompactResources;
			xamlMember.Setter = set_0_XamlControlsResources_UseCompactResources;
			break;
		case "YingLong.Shell.Views.SectionView.SettingsIconGeometry":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.Views.SectionView");
			xamlMember = new XamlMember(this, "SettingsIconGeometry", "Microsoft.UI.Xaml.Media.Geometry");
			xamlMember.Getter = get_1_SectionView_SettingsIconGeometry;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.IsActive":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "IsActive", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_2_ProgressRing_IsActive;
			xamlMember.Setter = set_2_ProgressRing_IsActive;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.IsIndeterminate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "IsIndeterminate", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_3_ProgressRing_IsIndeterminate;
			xamlMember.Setter = set_3_ProgressRing_IsIndeterminate;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.Maximum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "Maximum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_4_ProgressRing_Maximum;
			xamlMember.Setter = set_4_ProgressRing_Maximum;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.Minimum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "Minimum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_5_ProgressRing_Minimum;
			xamlMember.Setter = set_5_ProgressRing_Minimum;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ProgressRingTemplateSettings");
			xamlMember.Getter = get_6_ProgressRing_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.Value":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "Value", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_7_ProgressRing_Value;
			xamlMember.Setter = set_7_ProgressRing_Value;
			break;
		case "YingLong.Shell.MainWindow.CurrentCustomization":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.MainWindow");
			xamlMember = new XamlMember(this, "CurrentCustomization", "YingLong.Shell.Backdrops.BackdropCustomization");
			xamlMember.Getter = get_8_MainWindow_CurrentCustomization;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Thickness.Left":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Left", "Double");
			xamlMember.Getter = get_9_Thickness_Left;
			xamlMember.Setter = set_9_Thickness_Left;
			break;
		case "Microsoft.UI.Xaml.Thickness.Top":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Top", "Double");
			xamlMember.Getter = get_10_Thickness_Top;
			xamlMember.Setter = set_10_Thickness_Top;
			break;
		case "Microsoft.UI.Xaml.Thickness.Right":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Right", "Double");
			xamlMember.Getter = get_11_Thickness_Right;
			xamlMember.Setter = set_11_Thickness_Right;
			break;
		case "Microsoft.UI.Xaml.Thickness.Bottom":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Bottom", "Double");
			xamlMember.Getter = get_12_Thickness_Bottom;
			xamlMember.Setter = set_12_Thickness_Bottom;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.IsIndeterminate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "IsIndeterminate", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_13_ProgressBar_IsIndeterminate;
			xamlMember.Setter = set_13_ProgressBar_IsIndeterminate;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.ShowError":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "ShowError", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_14_ProgressBar_ShowError;
			xamlMember.Setter = set_14_ProgressBar_ShowError;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.ShowPaused":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "ShowPaused", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_15_ProgressBar_ShowPaused;
			xamlMember.Setter = set_15_ProgressBar_ShowPaused;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ProgressBarTemplateSettings");
			xamlMember.Getter = get_16_ProgressBar_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.ItemTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "ItemTemplate", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_17_ItemsRepeater_ItemTemplate;
			xamlMember.Setter = set_17_ItemsRepeater_ItemTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.Layout":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "Layout", "Microsoft.UI.Xaml.Controls.Layout");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_18_ItemsRepeater_Layout;
			xamlMember.Setter = set_18_ItemsRepeater_Layout;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.Background":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "Background", "Microsoft.UI.Xaml.Media.Brush");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_19_ItemsRepeater_Background;
			xamlMember.Setter = set_19_ItemsRepeater_Background;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.HorizontalCacheLength":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "HorizontalCacheLength", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_20_ItemsRepeater_HorizontalCacheLength;
			xamlMember.Setter = set_20_ItemsRepeater_HorizontalCacheLength;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.ItemTransitionProvider":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "ItemTransitionProvider", "Microsoft.UI.Xaml.Controls.ItemCollectionTransitionProvider");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_21_ItemsRepeater_ItemTransitionProvider;
			xamlMember.Setter = set_21_ItemsRepeater_ItemTransitionProvider;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.ItemsSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "ItemsSource", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_22_ItemsRepeater_ItemsSource;
			xamlMember.Setter = set_22_ItemsRepeater_ItemsSource;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.ItemsSourceView":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "ItemsSourceView", "Microsoft.UI.Xaml.Controls.ItemsSourceView");
			xamlMember.Getter = get_23_ItemsRepeater_ItemsSourceView;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.VerticalCacheLength":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "VerticalCacheLength", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_24_ItemsRepeater_VerticalCacheLength;
			xamlMember.Setter = set_24_ItemsRepeater_VerticalCacheLength;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.MinItemWidth":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "MinItemWidth", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_25_UniformGridLayout_MinItemWidth;
			xamlMember.Setter = set_25_UniformGridLayout_MinItemWidth;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.MinItemHeight":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "MinItemHeight", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_26_UniformGridLayout_MinItemHeight;
			xamlMember.Setter = set_26_UniformGridLayout_MinItemHeight;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.MinColumnSpacing":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "MinColumnSpacing", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_27_UniformGridLayout_MinColumnSpacing;
			xamlMember.Setter = set_27_UniformGridLayout_MinColumnSpacing;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.MinRowSpacing":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "MinRowSpacing", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_28_UniformGridLayout_MinRowSpacing;
			xamlMember.Setter = set_28_UniformGridLayout_MinRowSpacing;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.ItemsStretch":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "ItemsStretch", "Microsoft.UI.Xaml.Controls.UniformGridLayoutItemsStretch");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_29_UniformGridLayout_ItemsStretch;
			xamlMember.Setter = set_29_UniformGridLayout_ItemsStretch;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.MaximumRowsOrColumns":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "MaximumRowsOrColumns", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_30_UniformGridLayout_MaximumRowsOrColumns;
			xamlMember.Setter = set_30_UniformGridLayout_MaximumRowsOrColumns;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.ItemsJustification":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "ItemsJustification", "Microsoft.UI.Xaml.Controls.UniformGridLayoutItemsJustification");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_31_UniformGridLayout_ItemsJustification;
			xamlMember.Setter = set_31_UniformGridLayout_ItemsJustification;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.Orientation":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "Orientation", "Microsoft.UI.Xaml.Controls.Orientation");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_32_UniformGridLayout_Orientation;
			xamlMember.Setter = set_32_UniformGridLayout_Orientation;
			break;
		case "Microsoft.UI.Xaml.Controls.Layout.IndexBasedLayoutOrientation":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Layout");
			xamlMember = new XamlMember(this, "IndexBasedLayoutOrientation", "Microsoft.UI.Xaml.Controls.IndexBasedLayoutOrientation");
			xamlMember.Getter = get_33_Layout_IndexBasedLayoutOrientation;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Header":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Header", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_34_NumberBox_Header;
			xamlMember.Setter = set_34_NumberBox_Header;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Value":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Value", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_35_NumberBox_Value;
			xamlMember.Setter = set_35_NumberBox_Value;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Minimum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Minimum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_36_NumberBox_Minimum;
			xamlMember.Setter = set_36_NumberBox_Minimum;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Maximum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Maximum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_37_NumberBox_Maximum;
			xamlMember.Setter = set_37_NumberBox_Maximum;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SpinButtonPlacementMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SpinButtonPlacementMode", "Microsoft.UI.Xaml.Controls.NumberBoxSpinButtonPlacementMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_38_NumberBox_SpinButtonPlacementMode;
			xamlMember.Setter = set_38_NumberBox_SpinButtonPlacementMode;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.AcceptsExpression":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "AcceptsExpression", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_39_NumberBox_AcceptsExpression;
			xamlMember.Setter = set_39_NumberBox_AcceptsExpression;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Description":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Description", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_40_NumberBox_Description;
			xamlMember.Setter = set_40_NumberBox_Description;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.HeaderTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "HeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_41_NumberBox_HeaderTemplate;
			xamlMember.Setter = set_41_NumberBox_HeaderTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.IsWrapEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "IsWrapEnabled", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_42_NumberBox_IsWrapEnabled;
			xamlMember.Setter = set_42_NumberBox_IsWrapEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.LargeChange":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "LargeChange", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_43_NumberBox_LargeChange;
			xamlMember.Setter = set_43_NumberBox_LargeChange;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.NumberFormatter":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "NumberFormatter", "Windows.Globalization.NumberFormatting.INumberFormatter2");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_44_NumberBox_NumberFormatter;
			xamlMember.Setter = set_44_NumberBox_NumberFormatter;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.PlaceholderText":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "PlaceholderText", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_45_NumberBox_PlaceholderText;
			xamlMember.Setter = set_45_NumberBox_PlaceholderText;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.PreventKeyboardDisplayOnProgrammaticFocus":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "PreventKeyboardDisplayOnProgrammaticFocus", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_46_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus;
			xamlMember.Setter = set_46_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SelectionFlyout":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SelectionFlyout", "Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_47_NumberBox_SelectionFlyout;
			xamlMember.Setter = set_47_NumberBox_SelectionFlyout;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SelectionHighlightColor":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SelectionHighlightColor", "Microsoft.UI.Xaml.Media.SolidColorBrush");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_48_NumberBox_SelectionHighlightColor;
			xamlMember.Setter = set_48_NumberBox_SelectionHighlightColor;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SmallChange":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SmallChange", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_49_NumberBox_SmallChange;
			xamlMember.Setter = set_49_NumberBox_SmallChange;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Text":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Text", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_50_NumberBox_Text;
			xamlMember.Setter = set_50_NumberBox_Text;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.TextReadingOrder":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "TextReadingOrder", "Microsoft.UI.Xaml.TextReadingOrder");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_51_NumberBox_TextReadingOrder;
			xamlMember.Setter = set_51_NumberBox_TextReadingOrder;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.ValidationMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "ValidationMode", "Microsoft.UI.Xaml.Controls.NumberBoxValidationMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_52_NumberBox_ValidationMode;
			xamlMember.Setter = set_52_NumberBox_ValidationMode;
			break;
		case "YingLong.Shell.Views.CountdownWindow.IconShutdown":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.Views.CountdownWindow");
			xamlMember = new XamlMember(this, "IconShutdown", "Microsoft.UI.Xaml.Media.Geometry");
			xamlMember.Getter = get_53_CountdownWindow_IconShutdown;
			xamlMember.SetIsReadOnly();
			break;
		case "YingLong.Shell.Views.CountdownWindow.IconRestart":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.Views.CountdownWindow");
			xamlMember = new XamlMember(this, "IconRestart", "Microsoft.UI.Xaml.Media.Geometry");
			xamlMember.Getter = get_54_CountdownWindow_IconRestart;
			xamlMember.SetIsReadOnly();
			break;
		case "YingLong.Shell.Views.CountdownWindow.IconAdvancedRestart":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.Views.CountdownWindow");
			xamlMember = new XamlMember(this, "IconAdvancedRestart", "Microsoft.UI.Xaml.Media.Geometry");
			xamlMember.Getter = get_55_CountdownWindow_IconAdvancedRestart;
			xamlMember.SetIsReadOnly();
			break;
		case "YingLong.Shell.Views.CountdownWindow.IconFirmware":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.Views.CountdownWindow");
			xamlMember = new XamlMember(this, "IconFirmware", "Microsoft.UI.Xaml.Media.Geometry");
			xamlMember.Getter = get_56_CountdownWindow_IconFirmware;
			xamlMember.SetIsReadOnly();
			break;
		case "YingLong.Shell.Views.CountdownWindow.IconHibernate":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.Views.CountdownWindow");
			xamlMember = new XamlMember(this, "IconHibernate", "Microsoft.UI.Xaml.Media.Geometry");
			xamlMember.Getter = get_57_CountdownWindow_IconHibernate;
			xamlMember.SetIsReadOnly();
			break;
		case "YingLong.Shell.Views.CountdownWindow.IconSleep":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.Views.CountdownWindow");
			xamlMember = new XamlMember(this, "IconSleep", "Microsoft.UI.Xaml.Media.Geometry");
			xamlMember.Getter = get_58_CountdownWindow_IconSleep;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.StackLayout.Spacing":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.StackLayout");
			xamlMember = new XamlMember(this, "Spacing", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_59_StackLayout_Spacing;
			xamlMember.Setter = set_59_StackLayout_Spacing;
			break;
		case "Microsoft.UI.Xaml.Controls.StackLayout.Orientation":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.StackLayout");
			xamlMember = new XamlMember(this, "Orientation", "Microsoft.UI.Xaml.Controls.Orientation");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_60_StackLayout_Orientation;
			xamlMember.Setter = set_60_StackLayout_Orientation;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.Header":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "Header", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_61_Expander_Header;
			xamlMember.Setter = set_61_Expander_Header;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.IsExpanded":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_62_Expander_IsExpanded;
			xamlMember.Setter = set_62_Expander_IsExpanded;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.ExpandDirection":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "ExpandDirection", "Microsoft.UI.Xaml.Controls.ExpandDirection");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_63_Expander_ExpandDirection;
			xamlMember.Setter = set_63_Expander_ExpandDirection;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.HeaderTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "HeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_64_Expander_HeaderTemplate;
			xamlMember.Setter = set_64_Expander_HeaderTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.HeaderTemplateSelector":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "HeaderTemplateSelector", "Microsoft.UI.Xaml.Controls.DataTemplateSelector");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_65_Expander_HeaderTemplateSelector;
			xamlMember.Setter = set_65_Expander_HeaderTemplateSelector;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ExpanderTemplateSettings");
			xamlMember.Getter = get_66_Expander_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.IsAlphaEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "IsAlphaEnabled", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_67_ColorPicker_IsAlphaEnabled;
			xamlMember.Setter = set_67_ColorPicker_IsAlphaEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.IsAlphaSliderVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "IsAlphaSliderVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_68_ColorPicker_IsAlphaSliderVisible;
			xamlMember.Setter = set_68_ColorPicker_IsAlphaSliderVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.IsHexInputVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "IsHexInputVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_69_ColorPicker_IsHexInputVisible;
			xamlMember.Setter = set_69_ColorPicker_IsHexInputVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.IsColorSliderVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "IsColorSliderVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_70_ColorPicker_IsColorSliderVisible;
			xamlMember.Setter = set_70_ColorPicker_IsColorSliderVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.Color":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "Color", "Windows.UI.Color");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_71_ColorPicker_Color;
			xamlMember.Setter = set_71_ColorPicker_Color;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.ColorSpectrumComponents":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "ColorSpectrumComponents", "Microsoft.UI.Xaml.Controls.ColorSpectrumComponents");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_72_ColorPicker_ColorSpectrumComponents;
			xamlMember.Setter = set_72_ColorPicker_ColorSpectrumComponents;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.ColorSpectrumShape":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "ColorSpectrumShape", "Microsoft.UI.Xaml.Controls.ColorSpectrumShape");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_73_ColorPicker_ColorSpectrumShape;
			xamlMember.Setter = set_73_ColorPicker_ColorSpectrumShape;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.IsAlphaTextInputVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "IsAlphaTextInputVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_74_ColorPicker_IsAlphaTextInputVisible;
			xamlMember.Setter = set_74_ColorPicker_IsAlphaTextInputVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.IsColorChannelTextInputVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "IsColorChannelTextInputVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_75_ColorPicker_IsColorChannelTextInputVisible;
			xamlMember.Setter = set_75_ColorPicker_IsColorChannelTextInputVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.IsColorPreviewVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "IsColorPreviewVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_76_ColorPicker_IsColorPreviewVisible;
			xamlMember.Setter = set_76_ColorPicker_IsColorPreviewVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.IsColorSpectrumVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "IsColorSpectrumVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_77_ColorPicker_IsColorSpectrumVisible;
			xamlMember.Setter = set_77_ColorPicker_IsColorSpectrumVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.IsMoreButtonVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "IsMoreButtonVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_78_ColorPicker_IsMoreButtonVisible;
			xamlMember.Setter = set_78_ColorPicker_IsMoreButtonVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.MaxHue":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "MaxHue", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_79_ColorPicker_MaxHue;
			xamlMember.Setter = set_79_ColorPicker_MaxHue;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.MaxSaturation":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "MaxSaturation", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_80_ColorPicker_MaxSaturation;
			xamlMember.Setter = set_80_ColorPicker_MaxSaturation;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.MaxValue":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "MaxValue", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_81_ColorPicker_MaxValue;
			xamlMember.Setter = set_81_ColorPicker_MaxValue;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.MinHue":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "MinHue", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_82_ColorPicker_MinHue;
			xamlMember.Setter = set_82_ColorPicker_MinHue;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.MinSaturation":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "MinSaturation", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_83_ColorPicker_MinSaturation;
			xamlMember.Setter = set_83_ColorPicker_MinSaturation;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.MinValue":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "MinValue", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_84_ColorPicker_MinValue;
			xamlMember.Setter = set_84_ColorPicker_MinValue;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.Orientation":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "Orientation", "Microsoft.UI.Xaml.Controls.Orientation");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_85_ColorPicker_Orientation;
			xamlMember.Setter = set_85_ColorPicker_Orientation;
			break;
		case "Microsoft.UI.Xaml.Controls.ColorPicker.PreviousColor":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ColorPicker");
			xamlMember = new XamlMember(this, "PreviousColor", "System.Nullable`1<Windows.UI.Color>");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_86_ColorPicker_PreviousColor;
			xamlMember.Setter = set_86_ColorPicker_PreviousColor;
			break;
		case "YingLong.Shell.Views.StartupView.StartupFolderIcon":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.Views.StartupView");
			xamlMember = new XamlMember(this, "StartupFolderIcon", "Microsoft.UI.Xaml.Media.Geometry");
			xamlMember.Getter = get_87_StartupView_StartupFolderIcon;
			xamlMember.SetIsReadOnly();
			break;
		case "YingLong.Shell.Views.TrayView.TrayIconGeometry":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.Views.TrayView");
			xamlMember = new XamlMember(this, "TrayIconGeometry", "Microsoft.UI.Xaml.Media.Geometry");
			xamlMember.Getter = get_88_TrayView_TrayIconGeometry;
			xamlMember.SetIsReadOnly();
			break;
		case "YingLong.Shell.Views.TrayView.MergeIconGeometry":
			_ = (XamlUserType)GetXamlTypeByName("YingLong.Shell.Views.TrayView");
			xamlMember = new XamlMember(this, "MergeIconGeometry", "Microsoft.UI.Xaml.Media.Geometry");
			xamlMember.Getter = get_89_TrayView_MergeIconGeometry;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Children":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Children", "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>");
			xamlMember.Getter = get_90_TreeViewNode_Children;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Content":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Content", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_91_TreeViewNode_Content;
			xamlMember.Setter = set_91_TreeViewNode_Content;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Depth":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Depth", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_92_TreeViewNode_Depth;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasChildren":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "HasChildren", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_93_TreeViewNode_HasChildren;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasUnrealizedChildren":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "HasUnrealizedChildren", "Boolean");
			xamlMember.Getter = get_94_TreeViewNode_HasUnrealizedChildren;
			xamlMember.Setter = set_94_TreeViewNode_HasUnrealizedChildren;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.IsExpanded":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_95_TreeViewNode_IsExpanded;
			xamlMember.Setter = set_95_TreeViewNode_IsExpanded;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Parent":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Parent", "Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember.Getter = get_96_TreeViewNode_Parent;
			xamlMember.SetIsReadOnly();
			break;
		}
		return xamlMember;
	}
}
