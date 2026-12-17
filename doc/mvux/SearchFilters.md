---
uid: Uno.Recipes.SearchFilters
---

# Filtering Search Results

> **UnoFeatures:** `MVUX` (add to `<UnoFeatures>` in your `.csproj`).

## Problem

Filtering search results requires updating the displayed results every time the filters are changed. Managing each filter's state and updating the results accordingly can prove to be quite difficult.

## Solution

**Uno.Extensions.MVUX** provides a seamless way to filter live search results using `IState<string>` and `SelectAsync` on the IState to react to state changes. This allows for a dynamic and responsive search experience.

For more details on implementing the search itself, see [How to Build a Real-Time Search with MVUX](xref:Uno.Recipes.ReactiveSearch).

### Using Custom Filter Logic

#### 1. `FilterModel.cs`

```csharp
public partial record FilterModel
{
    private readonly INavigator _navigator;
    private readonly IRecipeService _recipeService;

    public FilterModel(SearchFilter filters, INavigator navigator, IRecipeService recipeService)
    {
        _navigator = navigator;
        _recipeService = recipeService;
        Filter = State.Value(this, () => filters);
    }
    public IState<SearchFilter> Filter { get; }
    public IEnumerable<FilterGroup> FilterGroups => Enum.GetValues(typeof(FilterGroup)).Cast<FilterGroup>();
    public IEnumerable<Time> Times => Enum.GetValues(typeof(Time)).Cast<Time>();
    public IEnumerable<Difficulty> Difficulties => Enum.GetValues(typeof(Difficulty)).Cast<Difficulty>();
    public IEnumerable<int> Serves => new int[] { 1, 2, 3, 4, 5 };
    public IListFeed<Category> Categories => ListFeed.Async(_recipeService.GetCategories);

    public async ValueTask ApplySearchFilter(SearchFilter filter) =>
        await _navigator.NavigateBackWithResultAsync(this, data: filter);

    public async ValueTask Reset(CancellationToken ct) =>
        await Filter.UpdateAsync(current => new SearchFilter(), ct);
}
```

#### 2. `FiltersPage.xaml`

For each recipe filter, we define a `ChipGroup` that displays the possible values that filter can take. Its `SelectedItem` is bound two-way to the matching property of the `Filter` state, so picking a chip updates the filter and **Reset** clears the chips. The page-level `FilterChipGroupStyle` makes the chips wrap with a `FlexPanel`; see [Wrapping Chips with FlexPanel](xref:Uno.Recipes.FlexPanel).

```xml
<utu:ChipGroup ItemsSource="{Binding FilterGroups}"
               SelectedItem="{Binding Filter.FilterGroup, Mode=TwoWay}"
               Style="{StaticResource FilterChipGroupStyle}" />
```

When the user is done selecting filters for their search, they invoke the `ApplySearchFilter()` method as seen above. This uses `NavigateBackWithResultAsync()` from `Uno.Extensions.Navigation`. This will redirect the user to the previous page (the search page) while injecting the chosen filters into the search model. See [How to Navigate with Code Behind](xref:Uno.Recipes.NavigationCodeBehind) for more information.

## Source Code

- [FilterModel.cs](https://github.com/unoplatform/uno.chefs/blob/139edc9eab65b322e219efb7572583551c40ad32/Chefs/Presentation/FilterModel.cs)
- [FiltersPage.xaml](https://github.com/unoplatform/uno.chefs/blob/1725e376dd492daf70071cc31c38496bc2f3d5d1/Chefs/Views/FiltersPage.xaml)

## Documentation

- [MVUX FeedView](xref:Uno.Extensions.Mvux.FeedView)
