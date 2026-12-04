---
uid: Uno.Recipes.ItemsRepeaterExtensions
---

# Enabling Selection in ItemsRepeater Control

> **UnoFeatures:** `Toolkit` (add to `<UnoFeatures>` in your `.csproj`).

## Problem

While the [`ItemsRepeater` control](https://learn.microsoft.com/en-us/windows/apps/design/controls/items-repeater) provides a flexible system for creating custom layouts, it lacks built-in support for common selection policies. For example, the `ListView` control has built-in support for single and multiple selection modes, but the ItemsRepeater control does not.

## Solution

The `ItemsRepeater` extensions library provides attached properties that enable common selection policies on the `ItemsRepeater` control. This allows you to easily implement single, multiple, and single-or-none selection modes on the `ItemsRepeater` control.

In Chefs, the Create/Update Cookbook page lets the user pick several recipes from a virtualized, incrementally loaded grid, so it keeps an `ItemsRepeater` and adds multiple selection to it:

```xml
<muxc:ItemsRepeater ItemTemplate="{StaticResource CookbookRecipeTemplate}"
                    ItemsSource="{Binding Data}"
                    utu:ItemsRepeaterExtensions.SelectionMode="Multiple"
                    utu:ItemsRepeaterExtensions.SupportsIncrementalLoading="True"
                    Layout="{StaticResource ResponsiveGridLayout}" />
```

> [!TIP]
> For a short list of options, such as the search filters, a `ChipGroup` already has selection built in. See [Wrapping Chips with FlexPanel](xref:Uno.Recipes.FlexPanel).

## Source Code

- [Create/Update Cookbook Page (recipes ItemsRepeater)](https://github.com/unoplatform/uno.chefs/blob/1725e376dd492daf70071cc31c38496bc2f3d5d1/Chefs/Views/CreateUpdateCookbookPage.xaml#L111-L116)

## Documentation

- [ItemsRepeater Extensions documentation](xref:Toolkit.Helpers.ItemRepeaterExtensions)
