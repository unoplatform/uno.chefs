---
uid: Uno.Recipes.HighlightedText
---

# Highlighting Words with RichTextBlock

## Problem

While cooking, a step's instructions are easier to follow when the ingredients it mentions stand out. A `TextBlock` bound to a single string can't style part of its text.

## Solution

Since Uno Platform 7, `RichTextBlock` is supported on Skia, the renderer every Uno Platform target now uses. Chefs fills one from the step's text with a small attached-property helper, `HighlightedText`. It splits the text into `Run`s and colors every occurrence of the step's ingredients.

```xml
<RichTextBlock ctrl:HighlightedText.Text="{Binding Description}"
               ctrl:HighlightedText.Terms="{Binding Ingredients}"
               ctrl:HighlightedText.HighlightForeground="{ThemeResource PrimaryBrush}"
               Foreground="{ThemeResource OnSurfaceBrush}"
               FontFamily="{ThemeResource TitleMediumFontFamily}"
               FontSize="{ThemeResource TitleMediumFontSize}"
               FontWeight="Medium"
               IsTextSelectionEnabled="False"
               TextAlignment="Center"
               TextWrapping="Wrap" />
```

`TextBlock` styles such as `TitleMedium` don't apply to a `RichTextBlock`, so the font family, size and weight are set from the same theme resources.

The helper matches the terms case-insensitively and as whole words, longest first, so "olive oil" wins over "oil":

```csharp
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
```

> [!TIP]
> Chefs highlights with color only. A different `FontWeight` for the highlighted runs needs another weight of the font, which WebAssembly downloads the first time it is used, briefly drawing a fallback font until it arrives.

## Source Code

- [Live Cooking Page (RichTextBlock)](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Views/LiveCookingPage.xaml)
- [HighlightedText helper](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Views/Controls/HighlightedText.cs)

## Documentation

- [RichTextBlock (WinUI)](https://learn.microsoft.com/windows/apps/design/controls/rich-text-block)
