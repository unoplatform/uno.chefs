using Chefs.Business.Models;
using Chefs.Presentation;
using NUnit.Framework;
using Uno.Extensions.Reactive;

namespace Chefs.Tests;

public class Given_FilterModel
{
	[Test]
	public async Task When_Opened_Then_ShowsTheCurrentFilter()
	{
		var current = new SearchFilter(Time: Time.Under30min, Serves: 4);
		var model = CreateModel(current);

		Assert.That(await model.Filter, Is.EqualTo(current));
	}

	[Test]
	public async Task When_Reset_Then_EveryCriterionCleared()
	{
		var model = CreateModel(new SearchFilter(FilterGroup.Trending, Time.Under15min, Difficulty.Difficult, Serves: 2));

		await model.Reset(CancellationToken.None);

		Assert.That(await model.Filter, Is.EqualTo(new SearchFilter()));
	}

	[Test]
	public void When_Opened_Then_OffersEveryOption()
	{
		var model = CreateModel(new SearchFilter());

		Assert.Multiple(() =>
		{
			Assert.That(model.FilterGroups, Is.EquivalentTo(new[] { FilterGroup.Popular, FilterGroup.Trending, FilterGroup.Recent }));
			Assert.That(model.Times, Is.EquivalentTo(new[] { Time.Under15min, Time.Under30min, Time.Under60min }));
			Assert.That(model.Difficulties, Is.EquivalentTo(new[] { Difficulty.Beginner, Difficulty.Intermediate, Difficulty.Difficult }));
			Assert.That(model.Serves, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
		});
	}

	// Navigation and the recipe service aren't reached by these members, so they're left out.
	private static FilterModel CreateModel(SearchFilter filter) =>
		new(filter, navigator: null!, recipeService: null!);
}
