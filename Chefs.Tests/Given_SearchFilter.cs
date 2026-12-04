using Chefs.Business.Models;
using Chefs.Client.Models;
using NUnit.Framework;

namespace Chefs.Tests;

public class Given_SearchFilter
{
	[Test]
	public void When_Default_Then_HasNoFilter()
	{
		Assert.That(new SearchFilter().HasFilter, Is.False);
	}

	[Test]
	public void When_AnyCriterionSet_Then_HasFilter()
	{
		Assert.Multiple(() =>
		{
			Assert.That(new SearchFilter(FilterGroup: FilterGroup.Popular).HasFilter, Is.True);
			Assert.That(new SearchFilter(Time: Time.Under30min).HasFilter, Is.True);
			Assert.That(new SearchFilter(Difficulty: Difficulty.Beginner).HasFilter, Is.True);
			Assert.That(new SearchFilter(Serves: 2).HasFilter, Is.True);
		});
	}

	[Test]
	public void When_NoCriteria_Then_MatchesEveryRecipe()
	{
		Assert.That(new SearchFilter().Match(CreateRecipe()), Is.True);
	}

	[TestCase(Time.Under15min, 10, true)]
	[TestCase(Time.Under15min, 20, false)]
	[TestCase(Time.Under30min, 29, true)]
	[TestCase(Time.Under30min, 30, false)]
	[TestCase(Time.Under60min, 45, true)]
	public void When_TimeFilter_Then_MatchesShorterRecipes(Time time, int cookMinutes, bool expected)
	{
		var recipe = CreateRecipe(cookTime: TimeSpan.FromMinutes(cookMinutes));

		Assert.That(new SearchFilter(Time: time).Match(recipe), Is.EqualTo(expected));
	}

	[Test]
	public void When_DifficultyAndServesFilter_Then_AllCriteriaMustMatch()
	{
		var filter = new SearchFilter(Difficulty: Difficulty.Beginner, Serves: 2);

		Assert.Multiple(() =>
		{
			Assert.That(filter.Match(CreateRecipe(difficulty: Difficulty.Beginner, serves: 2)), Is.True);
			Assert.That(filter.Match(CreateRecipe(difficulty: Difficulty.Beginner, serves: 4)), Is.False);
			Assert.That(filter.Match(CreateRecipe(difficulty: Difficulty.Difficult, serves: 2)), Is.False);
		});
	}

	internal static Recipe CreateRecipe(TimeSpan? cookTime = null, Difficulty difficulty = Difficulty.Beginner, int serves = 2) =>
		new(new RecipeData
		{
			Id = Guid.NewGuid(),
			Name = "Test recipe",
			Serves = serves,
			CookTime = new TimeSpanObject { Ticks = (cookTime ?? TimeSpan.FromMinutes(20)).Ticks },
			Difficulty = (int)difficulty,
			Category = new CategoryData { Id = 1, Name = "Test" },
		});
}
