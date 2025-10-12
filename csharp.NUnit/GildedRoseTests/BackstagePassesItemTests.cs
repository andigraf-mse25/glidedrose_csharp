using GildedRoseKata.ItemUpdaters;
using GildedRoseKata.Models;
using NUnit.Framework;

namespace GildedRoseTests.ItemUpdaters;

[TestFixture]
public class BackstagePassesItemTests
{
    private BackstagePassesItem _backstagePassesItem;

    [SetUp]
    public void SetUp()
    {
        _backstagePassesItem = new BackstagePassesItem();
    }

    [Test]
    public void UpdateQuality_MoreThan10Days_IncreasesQualityByOne()
    {
        // Arrange
        var item = new Item { Name = "Backstage passes", SellIn = 15, Quality = 20 };

        // Act
        _backstagePassesItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(21));
    }

    [Test]
    public void UpdateQuality_10DaysOrLess_IncreasesQualityByTwo()
    {
        // Arrange
        var item = new Item { Name = "Backstage passes", SellIn = 10, Quality = 20 };

        // Act
        _backstagePassesItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(22));
    }

    [Test]
    public void UpdateQuality_5DaysOrLess_IncreasesQualityByThree()
    {
        // Arrange
        var item = new Item { Name = "Backstage passes", SellIn = 5, Quality = 20 };

        // Act
        _backstagePassesItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(23));
    }

    [Test]
    public void UpdateQuality_AfterConcert_QualityDropsToZero()
    {
        // Arrange
        var item = new Item { Name = "Backstage passes", SellIn = 0, Quality = 20 };

        // Act
        _backstagePassesItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(0));
    }

    [Test]
    public void UpdateQuality_QualityNearMax_DoesNotExceed50()
    {
        // Arrange
        var item = new Item { Name = "Backstage passes", SellIn = 5, Quality = 49 };

        // Act
        _backstagePassesItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(50));
    }
}
