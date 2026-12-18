using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ABI.System.Collections;

namespace WinRT.YingLongToolboxGenericHelpers;

internal static class GlobalVtableLookup
{
	[ModuleInitializer]
	internal static void InitializeGlobalVtableLookup()
	{
		ComWrappersSupport.RegisterTypeComInterfaceEntriesLookup(LookupVtableEntries);
		ComWrappersSupport.RegisterTypeRuntimeClassNameLookup(LookupRuntimeClassName);
	}

	private static ComWrappers.ComInterfaceEntry[] LookupVtableEntries(Type type)
	{
		switch (type.ToString())
		{
		case "System.Collections.ObjectModel.ReadOnlyCollection`1[(System.String, System.String)`2[System.String,System.String]]":
		case "(System.String Id, System.String Title, System.String Description)[]":
		case "System.Collections.Generic.List`1[(System.String, System.String)`2[System.String,System.String]]":
		case "(System.String, System.String)[]":
		case "System.Text.Json.JsonElement[]":
			return new ComWrappers.ComInterfaceEntry[2]
			{
				new ComWrappers.ComInterfaceEntry
				{
					IID = IListMethods.IID,
					Vtable = IListMethods.AbiToProjectionVftablePtr
				},
				new ComWrappers.ComInterfaceEntry
				{
					IID = IEnumerableMethods.IID,
					Vtable = IEnumerableMethods.AbiToProjectionVftablePtr
				}
			};
		case "System.Collections.ObjectModel.ReadOnlyDictionary`2[System.Int32,YingLong.Shell.Services.TrayService+TrayIconSpec]":
		case "ABI.System.Collections.Generic.ConstantSplittableMap`2[System.Int32,YingLong.Shell.Services.TrayService+TrayIconSpec]":
		case "System.Collections.Generic.Dictionary`2[System.Int32,YingLong.Shell.Services.TrayService+TrayIconSpec]":
			return new ComWrappers.ComInterfaceEntry[1]
			{
				new ComWrappers.ComInterfaceEntry
				{
					IID = IEnumerableMethods.IID,
					Vtable = IEnumerableMethods.AbiToProjectionVftablePtr
				}
			};
		default:
			return null;
		}
	}

	private static string LookupRuntimeClassName(Type type)
	{
		switch (type.ToString())
		{
		case "System.Collections.ObjectModel.ReadOnlyCollection`1[(System.String, System.String)`2[System.String,System.String]]":
		case "(System.String Id, System.String Title, System.String Description)[]":
		case "System.Collections.Generic.List`1[(System.String, System.String)`2[System.String,System.String]]":
		case "(System.String, System.String)[]":
		case "System.Text.Json.JsonElement[]":
			return "Microsoft.UI.Xaml.Interop.IBindableVector";
		case "System.Collections.ObjectModel.ReadOnlyDictionary`2[System.Int32,YingLong.Shell.Services.TrayService+TrayIconSpec]":
		case "ABI.System.Collections.Generic.ConstantSplittableMap`2[System.Int32,YingLong.Shell.Services.TrayService+TrayIconSpec]":
		case "System.Collections.Generic.Dictionary`2[System.Int32,YingLong.Shell.Services.TrayService+TrayIconSpec]":
			return "Microsoft.UI.Xaml.Interop.IBindableIterable";
		default:
			return null;
		}
	}
}
