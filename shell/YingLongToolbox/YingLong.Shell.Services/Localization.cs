using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace YingLong.Shell.Services;

internal static class Localization
{
	private sealed class TextMemory
	{
		public string Source = string.Empty;

		public string Output = string.Empty;
	}

	private static readonly Dictionary<string, string> Cache = new Dictionary<string, string>(StringComparer.Ordinal);

	public static readonly HashSet<string> MissingKeys = new HashSet<string>(StringComparer.Ordinal);

	private static readonly List<(Regex Regex, string Format)> EnglishPatterns = BuildPatterns(LocalizationTables.EnglishPatterns);

	private static readonly List<(Regex Regex, string Format)> TraditionalPatterns = BuildPatterns(LocalizationTables.TraditionalPatterns);

	private static readonly Dictionary<string, string> ReverseEnglish = BuildReverse(LocalizationTables.English);

	private static readonly Dictionary<string, string> ReverseTraditional = BuildReverse(LocalizationTables.Traditional);

	private static readonly List<WeakReference<FrameworkElement>> Roots = new List<WeakReference<FrameworkElement>>();

	private static DispatcherQueueTimer? _timer;

	private static readonly ConditionalWeakTable<DependencyObject, TextMemory> Sources = new ConditionalWeakTable<DependencyObject, TextMemory>();

	public static UiLanguage Current { get; private set; } = UiLanguage.Simplified;

	public static event Action? Changed;

	public static string Code(UiLanguage language)
	{
		return language switch
		{
			UiLanguage.Traditional => "zh-Hant", 
			UiLanguage.English => "en-US", 
			_ => "zh-Hans", 
		};
	}

	public static string DisplayName(UiLanguage language)
	{
		return language switch
		{
			UiLanguage.Traditional => "繁體中文", 
			UiLanguage.English => "English", 
			_ => "简体中文", 
		};
	}

	public static UiLanguage Parse(string? code)
	{
		if (code != null)
		{
			int length = code.Length;
			if (length <= 5)
			{
				if (length != 2)
				{
					if (length == 5)
					{
						char c = code[3];
						if (c != 'H')
						{
							if (c != 'T')
							{
								if (c == 'U' && code == "en-US")
								{
									goto IL_00cf;
								}
							}
							else if (code == "zh-TW")
							{
								goto IL_00cb;
							}
						}
						else if (code == "zh-HK")
						{
							goto IL_00cb;
						}
					}
				}
				else if (code == "en")
				{
					goto IL_00cf;
				}
			}
			else if (length != 7)
			{
				if (length == 11 && code == "traditional")
				{
					goto IL_00cb;
				}
			}
			else
			{
				char c = code[0];
				if (c != 'e')
				{
					if (c == 'z' && code == "zh-Hant")
					{
						goto IL_00cb;
					}
				}
				else if (code == "english")
				{
					goto IL_00cf;
				}
			}
		}
		return UiLanguage.Simplified;
		IL_00cf:
		return UiLanguage.English;
		IL_00cb:
		return UiLanguage.Traditional;
	}

	public static void Initialize(string? code, DispatcherQueue? queue = null)
	{
		Current = Parse(code);
		StartTimer(queue);
	}

	public static void SetLanguage(UiLanguage language)
	{
		if (Current != language)
		{
			Current = language;
			Cache.Clear();
			Changed?.Invoke();
			Sweep();
		}
	}

	public static string Fmt(string template, params object[] args)
	{
		string text = T(template);
		try
		{
			return (args.Length == 0) ? text : string.Format(text, args);
		}
		catch (FormatException)
		{
			return text;
		}
	}

	public static string T(string? text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		if (text.StartsWith('@'))
		{
			if ((Current switch
			{
				UiLanguage.English => LocalizationTables.English, 
				UiLanguage.Traditional => LocalizationTables.Traditional, 
				_ => LocalizationTables.Simplified, 
			}).TryGetValue(text, out var value))
			{
				return value;
			}
			MissingKeys.Add(text);
			return text;
		}
		if (Cache.TryGetValue(text, out string value2))
		{
			return value2;
		}
		string text2 = Translate(text);
		Cache[text] = text2;
		return text2;
	}

	public static void RegisterRoot(FrameworkElement? root)
	{
		if ((object)root != null)
		{
			StartTimer(root.DispatcherQueue);
			Roots.RemoveAll((WeakReference<FrameworkElement> reference) => !reference.TryGetTarget(out FrameworkElement _));
			Roots.Add(new WeakReference<FrameworkElement>(root));
			Sweep();
		}
	}

	public static void Sweep()
	{
		foreach (WeakReference<FrameworkElement> root in Roots)
		{
			if (root.TryGetTarget(out var target))
			{
				try
				{
					Walk(target);
				}
				catch
				{
				}
			}
		}
	}

	private static void Walk(DependencyObject node)
	{
		ApplyTo(node);
		int childrenCount = VisualTreeHelper.GetChildrenCount(node);
		for (int i = 0; i < childrenCount; i++)
		{
			Walk(VisualTreeHelper.GetChild(node, i));
		}
	}

	private static void ApplyTo(DependencyObject node)
	{
		TextBlock textBlock = node as TextBlock;
		if ((object)textBlock == null)
		{
			ToggleSwitch toggleSwitch = node as ToggleSwitch;
			if ((object)toggleSwitch == null)
			{
				Expander expander = node as Expander;
				if ((object)expander == null)
				{
					TextBox textBox = node as TextBox;
					if ((object)textBox == null)
					{
						ContentControl contentControl = node as ContentControl;
						if ((object)contentControl != null && contentControl.Content is string current)
						{
							Set(node, current, (string value) =>
							{
								contentControl.Content = value;
							});
						}
					}
					else
					{
						Set(node, textBox.PlaceholderText, (string value) =>
						{
							textBox.PlaceholderText = value;
						});
					}
				}
				else
				{
					Set(node, expander.Header as string, (string value) =>
					{
						expander.Header = value;
					});
				}
			}
			else
			{
				Set(node, toggleSwitch.Header as string, (string value) =>
				{
					toggleSwitch.Header = value;
				});
				Set(node, toggleSwitch.OnContent as string, (string value) =>
				{
					toggleSwitch.OnContent = value;
				});
				Set(node, toggleSwitch.OffContent as string, (string value) =>
				{
					toggleSwitch.OffContent = value;
				});
			}
		}
		else if (!(textBlock.Tag is string text) || (text != "raw" && text != "yl-accent-raw"))
		{
			Set(node, textBlock.Text, (string value) =>
			{
				textBlock.Text = value;
			});
		}
	}

	private static void Set(DependencyObject node, string? current, Action<string> assign)
	{
		if (!string.IsNullOrEmpty(current))
		{
			string text;
			if (Sources.TryGetValue(node, out TextMemory value))
			{
				text = ((!string.Equals(current, value.Output, StringComparison.Ordinal) && !string.Equals(current, value.Source, StringComparison.Ordinal)) ? BackToSource(current) : value.Source);
			}
			else
			{
				text = BackToSource(current);
			}
			string text2 = T(text);
			Sources.AddOrUpdate(node, new TextMemory
			{
				Source = text,
				Output = text2
			});
			if (!string.Equals(text2, current, StringComparison.Ordinal))
			{
				assign(text2);
			}
		}
	}

	private static string Translate(string text)
	{
		if (text.IndexOf('\n') >= 0)
		{
			string[] array = text.Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = TranslateLine(array[i]);
			}
			return string.Join('\n', array);
		}
		return TranslateLine(text);
	}

	private static string TranslateLine(string line)
	{
		string text = line.TrimEnd('\r');
		if (Current == UiLanguage.Simplified)
		{
			return BackToSource(text);
		}
		text = BackToSource(text);
		if (((Current == UiLanguage.English) ? LocalizationTables.English : LocalizationTables.Traditional).TryGetValue(text, out var value))
		{
			return value;
		}
		foreach (var item3 in (Current == UiLanguage.English) ? EnglishPatterns : TraditionalPatterns)
		{
			Regex item = item3.Regex;
			string item2 = item3.Format;
			Match match = item.Match(text);
			if (!match.Success)
			{
				continue;
			}
			string text2 = item2;
			string[] groupNames = item.GetGroupNames();
			foreach (string text3 in groupNames)
			{
				if (text3.StartsWith('p') && match.Groups[text3].Success)
				{
					text2 = text2.Replace("${" + text3 + "}", T(match.Groups[text3].Value), StringComparison.Ordinal);
				}
			}
			return text2;
		}
		return text;
	}

	private static List<(Regex Regex, string Format)> BuildPatterns((string Pattern, string Format)[] source)
	{
		return source.Select(((string Pattern, string Format) entry) => (new Regex(entry.Pattern, RegexOptions.CultureInvariant), Format: entry.Format)).ToList();
	}

	private static Dictionary<string, string> BuildReverse(Dictionary<string, string> table)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, string> item in table)
		{
			dictionary.TryAdd(item.Value, item.Key);
		}
		return dictionary;
	}

	private static string BackToSource(string text)
	{
		if (ReverseEnglish.TryGetValue(text, out string value))
		{
			if (!LocalizationTables.Simplified.TryGetValue(value, out var value2))
			{
				return value;
			}
			return value2;
		}
		if (ReverseTraditional.TryGetValue(text, out string value3))
		{
			if (!LocalizationTables.Simplified.TryGetValue(value3, out var value4))
			{
				return value3;
			}
			return value4;
		}
		return text;
	}

	private static void StartTimer(DispatcherQueue? queue)
	{
		if ((object)_timer != null)
		{
			return;
		}
		if ((object)queue == null)
		{
			queue = DispatcherQueue.GetForCurrentThread();
		}
		if ((object)queue != null)
		{
			_timer = queue.CreateTimer();
			_timer.Interval = TimeSpan.FromMilliseconds(400L);
			_timer.Tick += (DispatcherQueueTimer _, object _) =>
			{
				Sweep();
			};
			_timer.Start();
		}
	}
}
