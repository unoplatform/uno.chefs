---
uid: Uno.Recipes.FlexPanel
---

# Wrapping Chips with FlexPanel

> **UnoFeatures:** `Toolkit` (add to `<UnoFeatures>` in your `.csproj`).

## Problem

A row of filter chips should wrap onto new lines when the screen is narrow, and fill the available width when it isn't. `ChipGroup` lays its chips out in a horizontal `StackPanel` by default, which never wraps. The usual workaround, an `ItemsRepeater` with a `UniformGridLayout`, forces every chip into an equal-width cell and leaves the last one alone on a half-empty row. It also loses `ChipGroup`'s built-in selection, so selection has to be added back with attached properties.

## Solution

`FlexPanel` from **Uno.Toolkit** lays out its children with CSS Flexbox rules. Because it is a regular `Panel`, it can be the `ItemsPanel` of a `ChipGroup`:

- `Wrap="Wrap"` moves chips onto a new line when they no longer fit.
- `ColumnGap` and `RowGap` space them out.
- `FlexPanel.Grow="1"` on each chip shares a line's leftover width between its chips, so every line fills the width.

`ChipGroup` keeps handling selection, including two-way binding of `SelectedItem` to the model.

```xml
<Page.Resources>
    <ItemsPanelTemplate x:Key="FilterChipsPanel">
        <utu:FlexPanel Wrap="Wrap"
                       ColumnGap="8"
                       RowGap="8" />
    </ItemsPanelTemplate>
    <Style x:Key="FilterChipStyle"
           BasedOn="{StaticResource MaterialChipStyle}"
           TargetType="utu:Chip">
        <Setter Property="Background" Value="{ThemeResource SurfaceBrush}" />
        <Setter Property="Foreground" Value="{ThemeResource OnSurfaceVariantBrush}" />
        <Setter Property="BorderThickness" Value="1" />
        <Setter Property="HorizontalAlignment" Value="Stretch" />
        <Setter Property="utu:FlexPanel.Grow" Value="1" />
    </Style>
    <Style x:Key="FilterChipGroupStyle"
           BasedOn="{StaticResource MaterialBaseChipGroupStyle}"
           TargetType="utu:ChipGroup">
        <Setter Property="ItemsPanel" Value="{StaticResource FilterChipsPanel}" />
        <Setter Property="ItemContainerStyle" Value="{StaticResource FilterChipStyle}" />
        <Setter Property="SelectionMode" Value="SingleOrNone" />
    </Style>
</Page.Resources>
```

```xml
<utu:ChipGroup ItemsSource="{Binding FilterGroups}"
               SelectedItem="{Binding Filter.FilterGroup, Mode=TwoWay}"
               Style="{StaticResource FilterChipGroupStyle}" />
```

`FlexPanel.Grow` is set in the `ItemContainerStyle` because the attached property has to be on the panel's direct children, which are the `Chip` containers that `ChipGroup` generates.

`Grow="1"` alone shares only the leftover space, so chips with longer labels stay wider. For equal-width chips, also set `FlexPanel.Basis="0"`, the equivalent of CSS `flex: 1 1 0`.

### Centered lines of ingredients

The Live Cooking page lists each step's ingredients in lines that wrap and stay centered. A plain `ItemsControl` uses a `FlexPanel` with `JustifyContent="Center"`:

```xml
<ItemsControl ItemsSource="{Binding Ingredients}"
              utu:AutoLayout.CounterAlignment="Stretch"
              utu:AutoLayout.PrimaryAlignment="Stretch">
    <ItemsControl.ItemsPanel>
        <ItemsPanelTemplate>
            <utu:FlexPanel Wrap="Wrap"
                           JustifyContent="Center"
                           ColumnGap="16"
                           RowGap="8" />
        </ItemsPanelTemplate>
    </ItemsControl.ItemsPanel>
</ItemsControl>
```

The list stretches across its `AutoLayout` with `CounterAlignment="Stretch"`. A centered child would be measured without a width limit and could never wrap; `JustifyContent` centers each line instead.

> [!TIP]
> `FlexPanel` doesn't virtualize. Use it for short lists like these filter options, and keep `ItemsRepeater` for long or incrementally loaded lists.

## Source Code

- [Filters Page (FlexPanel items panel and chip styles)](https://github.com/unoplatform/uno.chefs/blob/1725e376dd492daf70071cc31c38496bc2f3d5d1/Chefs/Views/FiltersPage.xaml#L16-L39)
- [Filters Page (ChipGroups)](https://github.com/unoplatform/uno.chefs/blob/1725e376dd492daf70071cc31c38496bc2f3d5d1/Chefs/Views/FiltersPage.xaml#L55-L88)
- [Live Cooking Page (ingredients)](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Views/LiveCookingPage.xaml)

## Documentation

- [FlexPanel documentation](xref:Toolkit.Controls.FlexPanel)
- [Chip and ChipGroup documentation](xref:Toolkit.Controls.Chip)
