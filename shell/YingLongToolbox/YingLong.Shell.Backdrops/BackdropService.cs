using System;
using Microsoft.UI.Composition;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using WinRT;
using YingLong.Shell.Services;

namespace YingLong.Shell.Backdrops;

public sealed class BackdropService : IDisposable
{
	private sealed class Context
	{
		public required Window Window { get; init; }

		public required ISystemBackdropController Controller { get; init; }

		public required SystemBackdropConfiguration Configuration { get; init; }

		public FrameworkElement? Root { get; init; }

		public bool CustomApplied { get; set; }

		public bool IsDisposed { get; private set; }

		public void OnActivated(object sender, WindowActivatedEventArgs args)
		{
			if (!IsDisposed)
			{
				Configuration.IsInputActive = args.WindowActivationState != WindowActivationState.Deactivated;
			}
		}

		public void OnThemeChanged(FrameworkElement sender, object args)
		{
			if (!IsDisposed)
			{
				Configuration.Theme = (SystemBackdropTheme)sender.ActualTheme;
			}
		}

		public void OnClosed(object sender, WindowEventArgs args)
		{
			if (!IsDisposed)
			{
				Dispose();
			}
		}

		public void Dispose()
		{
			if (!IsDisposed)
			{
				IsDisposed = true;
				Window.Activated -= OnActivated;
				Window.Closed -= OnClosed;
				FrameworkElement? root = Root;
				if ((object)root != null)
				{
					root.ActualThemeChanged -= OnThemeChanged;
				}
				Controller.Dispose();
			}
		}
	}

	private Context? _context;

	public static bool IsMicaSupported => MicaController.IsSupported();

	public static bool IsAcrylicSupported => DesktopAcrylicController.IsSupported();

	public bool IsAttached => _context != null;

	public bool IsCustomApplied => _context != null && _context.CustomApplied;

	public static BackdropType TypeFromKey(string key)
	{
		return key switch
		{
			"mica-alt" => BackdropType.MicaAlt, 
			"acrylic" => BackdropType.Acrylic, 
			"acrylic-thin" => BackdropType.AcrylicThin, 
			_ => BackdropType.Mica, 
		};
	}

	public static BackdropCustomization CustomizationFromSettings()
	{
		AppSettings current = SettingsService.Current;
		if (!current.UseCustomTint || (current.TintOpacity <= 0.0001 && current.LuminosityOpacity <= 0.0001 && ThemeService.IsLight()))
		{
			return new BackdropCustomization(UseCustomTint: false, BackdropSettings.DefaultTintColor, 0.6, 0.3);
		}
		return new BackdropCustomization(UseCustomTint: true, BackdropSettings.ParseColor(current.TintColor, BackdropSettings.DefaultTintColor), current.TintOpacity, current.LuminosityOpacity);
	}

	public void Apply(Window window, BackdropType type, BackdropCustomization customization)
	{
		Remove();
		switch (type)
		{
		case BackdropType.Mica:
		case BackdropType.MicaAlt:
			if (IsMicaSupported)
			{
				MicaController controller2 = new MicaController
				{
					Kind = ((type == BackdropType.MicaAlt) ? MicaKind.BaseAlt : MicaKind.Base)
				};
				if (customization.HasEffectiveTint)
				{
					ApplyTo(controller2, customization);
				}
				Attach(window, controller2, customization.HasEffectiveTint);
			}
			break;
		case BackdropType.Acrylic:
		case BackdropType.AcrylicThin:
			if (IsAcrylicSupported)
			{
				DesktopAcrylicController controller = new DesktopAcrylicController
				{
					Kind = ((type != BackdropType.AcrylicThin) ? DesktopAcrylicKind.Base : DesktopAcrylicKind.Thin)
				};
				if (customization.HasEffectiveTint)
				{
					ApplyTo(controller, customization);
				}
				Attach(window, controller, customization.HasEffectiveTint);
			}
			break;
		}
	}

	public void UpdateCustomization(BackdropCustomization customization)
	{
		if (_context == null || !customization.HasEffectiveTint)
		{
			return;
		}
		ISystemBackdropController controller = _context.Controller;
		if (!(controller is MicaController controller2))
		{
			if (controller is DesktopAcrylicController controller3)
			{
				ApplyTo(controller3, customization);
				_context.CustomApplied = true;
			}
		}
		else
		{
			ApplyTo(controller2, customization);
			_context.CustomApplied = true;
		}
	}

	public void Remove()
	{
		_context?.Dispose();
		_context = null;
	}

	public void SyncTheme(bool dark)
	{
		if (_context != null && !_context.IsDisposed)
		{
			_context.Configuration.Theme = ((!dark) ? SystemBackdropTheme.Light : SystemBackdropTheme.Dark);
		}
	}

	public void Dispose()
	{
		Remove();
	}

	private static void ApplyTo(MicaController controller, BackdropCustomization customization)
	{
		controller.TintColor = customization.TintColor;
		controller.TintOpacity = (float)customization.TintOpacity;
		controller.LuminosityOpacity = (float)customization.LuminosityOpacity;
		controller.FallbackColor = customization.FallbackColor;
	}

	private static void ApplyTo(DesktopAcrylicController controller, BackdropCustomization customization)
	{
		controller.TintColor = customization.TintColor;
		controller.TintOpacity = (float)customization.TintOpacity;
		controller.LuminosityOpacity = (float)customization.LuminosityOpacity;
		controller.FallbackColor = customization.FallbackColor;
	}

	private void Attach(Window window, ISystemBackdropController controller, bool customApplied)
	{
		try
		{
			FrameworkElement frameworkElement = window.Content as FrameworkElement;
			SystemBackdropConfiguration systemBackdropConfiguration = new SystemBackdropConfiguration
			{
				IsInputActive = true,
				Theme = (SystemBackdropTheme)(frameworkElement?.ActualTheme ?? ElementTheme.Default)
			};
			ICompositionSupportsSystemBackdrop systemBackdropTarget = CastExtensions.As<ICompositionSupportsSystemBackdrop>(window);
			if (!(controller is MicaController micaController))
			{
				if (!(controller is DesktopAcrylicController desktopAcrylicController))
				{
					controller.Dispose();
					return;
				}
				desktopAcrylicController.AddSystemBackdropTarget(systemBackdropTarget);
				desktopAcrylicController.SetSystemBackdropConfiguration(systemBackdropConfiguration);
			}
			else
			{
				micaController.AddSystemBackdropTarget(systemBackdropTarget);
				micaController.SetSystemBackdropConfiguration(systemBackdropConfiguration);
			}
			_context = new Context
			{
				Window = window,
				Controller = controller,
				Configuration = systemBackdropConfiguration,
				Root = frameworkElement,
				CustomApplied = customApplied
			};
			window.Activated += _context.OnActivated;
			window.Closed += _context.OnClosed;
			if ((object)frameworkElement != null)
			{
				frameworkElement.ActualThemeChanged += _context.OnThemeChanged;
			}
		}
		catch
		{
			controller.Dispose();
			_context = null;
		}
	}
}
