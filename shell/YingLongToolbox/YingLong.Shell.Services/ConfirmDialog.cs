using System;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace YingLong.Shell.Services;

public static class ConfirmDialog
{
	public static async Task<bool> AskAsync(XamlRoot? root, string actionName, string impact, bool revertible, string? revertHint = null, string confirmText = "@continue", string cancelText = "@cancel")
	{
		if ((object)root == null)
		{
			return false;
		}
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 8.0,
			MaxWidth = 380.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = Localization.T(impact),
			FontSize = 12.5,
			TextWrapping = TextWrapping.Wrap
		});
		Brush brush = Resource("SystemFillColorSuccessBrush") ?? Resource("TextFillColorSecondaryBrush");
		Brush brush2 = Resource("SystemFillColorCriticalBrush") ?? Resource("TextFillColorSecondaryBrush");
		stackPanel.Children.Add(new TextBlock
		{
			Text = Localization.T((!revertible) ? "此操作不可恢复。" : (string.IsNullOrEmpty(revertHint) ? "可以撤回：出问题能从这里恢复。" : revertHint)),
			FontSize = 10.5,
			TextWrapping = TextWrapping.Wrap,
			Foreground = (revertible ? brush : brush2)
		});
		ContentDialog contentDialog = new ContentDialog();
		contentDialog.XamlRoot = root;
		contentDialog.Title = Localization.Fmt("确认要执行「{0}」吗？", Localization.T(actionName));
		contentDialog.Content = stackPanel;
		contentDialog.PrimaryButtonText = Localization.T(confirmText);
		contentDialog.CloseButtonText = Localization.T(cancelText);
		contentDialog.DefaultButton = ContentDialogButton.Close;
		ContentDialog contentDialog2 = contentDialog;
		DialogTheme.Follow(contentDialog2, root);
		try
		{
			return await contentDialog2.ShowAsync() == ContentDialogResult.Primary;
		}
		catch
		{
			return false;
		}
	}

	private static Brush? Resource(string key)
	{
		if (!Application.Current.Resources.TryGetValue(key, out var value) || !(value is Brush result))
		{
			return null;
		}
		return result;
	}
}
