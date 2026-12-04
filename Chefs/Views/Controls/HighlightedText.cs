using System.Text.RegularExpressions;
using Microsoft.UI.Xaml.Documents;

namespace Chefs.Views.Controls;

/// <summary>
/// Fills a <see cref="RichTextBlock"/> with <see cref="Text"/>, emphasizing every occurrence of the
/// <see cref="Terms"/> (for example, the ingredients a recipe step mentions).
/// </summary>
public static class HighlightedText
{
	public static DependencyProperty TextProperty { get; } = DependencyProperty.RegisterAttached(
		"Text", typeof(string), typeof(HighlightedText), new PropertyMetadata(null, OnChanged));

	public static string? GetText(RichTextBlock element) => (string?)element.GetValue(TextProperty);

	public static void SetText(RichTextBlock element, string? value) => element.SetValue(TextProperty, value);

	public static DependencyProperty TermsProperty { get; } = DependencyProperty.RegisterAttached(
		"Terms", typeof(IEnumerable<string>), typeof(HighlightedText), new PropertyMetadata(null, OnTermsChanged));

	public static IEnumerable<string>? GetTerms(RichTextBlock element) => (IEnumerable<string>?)element.GetValue(TermsProperty);

	public static void SetTerms(RichTextBlock element, IEnumerable<string>? value) => element.SetValue(TermsProperty, value);

	public static DependencyProperty HighlightForegroundProperty { get; } = DependencyProperty.RegisterAttached(
		"HighlightForeground", typeof(Brush), typeof(HighlightedText), new PropertyMetadata(null, OnChanged));

	public static Brush? GetHighlightForeground(RichTextBlock element) => (Brush?)element.GetValue(HighlightForegroundProperty);

	public static void SetHighlightForeground(RichTextBlock element, Brush? value) => element.SetValue(HighlightForegroundProperty, value);

	// The pattern built from Terms, kept so that a change of Text or HighlightForeground doesn't compile it again.
	private static DependencyProperty PatternProperty { get; } = DependencyProperty.RegisterAttached(
		"Pattern", typeof(Regex), typeof(HighlightedText), new PropertyMetadata(null));

	private static void OnTermsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		d.SetValue(PatternProperty, BuildPattern(e.NewValue as IEnumerable<string>));
		OnChanged(d, e);
	}

	private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is RichTextBlock richTextBlock)
		{
			Update(richTextBlock);
		}
	}

	private static void Update(RichTextBlock richTextBlock)
	{
		richTextBlock.Blocks.Clear();

		var text = GetText(richTextBlock);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}

		var paragraph = new Paragraph();
		var pattern = (Regex?)richTextBlock.GetValue(PatternProperty);
		var position = 0;

		if (pattern is not null)
		{
			foreach (Match match in pattern.Matches(text))
			{
				if (match.Index > position)
				{
					paragraph.Inlines.Add(new Run { Text = text[position..match.Index] });
				}

				// Color only: a different weight would need another font file, which WebAssembly downloads on first use.
				var highlight = new Run { Text = match.Value };
				if (GetHighlightForeground(richTextBlock) is { } foreground)
				{
					highlight.Foreground = foreground;
				}

				paragraph.Inlines.Add(highlight);
				position = match.Index + match.Length;
			}
		}

		if (position < text.Length)
		{
			paragraph.Inlines.Add(new Run { Text = text[position..] });
		}

		richTextBlock.Blocks.Add(paragraph);
	}

	// One case-insensitive, whole-word pattern for all the terms, longest first so "olive oil" wins over "oil".
	private static Regex? BuildPattern(IEnumerable<string>? terms)
	{
		var alternatives = terms?
			.Where(term => !string.IsNullOrWhiteSpace(term))
			.Select(term => term.Trim())
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.OrderByDescending(term => term.Length)
			.Select(Regex.Escape)
			.ToList();

		return alternatives is { Count: > 0 }
			? new Regex($@"\b(?:{string.Join('|', alternatives)})\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)
			: null;
	}
}
