using Chefs.Business.Models;
using Chefs.Presentation;
using CommunityToolkit.Mvvm.Messaging;
using NUnit.Framework;
using Uno.Extensions.Reactive;

namespace Chefs.Tests;

/// <summary>
/// Exercises the real MVUX <see cref="SearchModel"/>: its states and the feeds derived from them.
/// The model is used directly rather than through the generated view-model, which needs a UI dispatcher.
/// </summary>
public class Given_SearchModel
{
	[Test]
	public async Task When_NoFilterAndNoTerm_Then_NotSearched()
	{
		var model = CreateModel();

		Assert.That(await model.HasFilter, Is.False);
		Assert.That(await model.Searched, Is.False);
	}

	[Test]
	public async Task When_OpenedWithAFilter_Then_HasFilterAndSearched()
	{
		var model = CreateModel(new SearchFilter(FilterGroup: FilterGroup.Popular));

		Assert.That(await model.HasFilter, Is.True);
		Assert.That(await model.Searched, Is.True);
	}

	[Test]
	public async Task When_TermEntered_Then_SearchedWithoutFilter()
	{
		var model = CreateModel();

		await model.Term.UpdateAsync(_ => "avocado", CancellationToken.None);

		Assert.That(await model.HasFilter, Is.False);
		Assert.That(await model.Searched, Is.True);
	}

	[Test]
	public async Task When_ResetFilters_Then_FilterCleared()
	{
		var model = CreateModel(new SearchFilter(Difficulty: Difficulty.Beginner, Serves: 2));

		await model.ResetFilters();

		Assert.That(await model.Filter, Is.EqualTo(new SearchFilter()));
		Assert.That(await model.HasFilter, Is.False);
	}

	// Navigation and the recipe service aren't reached by these feeds, so they're left out.
	private static SearchModel CreateModel(SearchFilter? filter = null) =>
		new(filter, navigator: null!, recipeService: null!, messenger: new WeakReferenceMessenger());
}
