using GildedRoseKata.ItemUpdaters;
using GildedRoseKata.Models;
using NUnit.Framework;

namespace GildedRoseTests.ItemUpdaters;

[TestFixture]
public class NormalItemTests
{
    private NormalItem _normalItem;

    [SetUp]
    public void SetUp()
    {
        _normalItem = new NormalItem();
    }

    [Test]
    public void UpdateQuality_BeforeSellDate_DecreasesQualityByOne()
    {
        // Arrange
        var item = new Item { Name = "Normal Item", SellIn = 10, Quality = 20 };

        // Act
        _normalItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(19));
        Assert.That(item.SellIn, Is.EqualTo(9));
    }

    [Test]
    public void UpdateQuality_AfterSellDate_DecreasesQualityByTwo()
    {
        // Arrange
        var item = new Item { Name = "Normal Item", SellIn = 0, Quality = 20 };

        // Act
        _normalItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(18));
        Assert.That(item.SellIn, Is.EqualTo(-1));
    }

    [Test]
    public void UpdateQuality_QualityIsZero_DoesNotDecreaseBelowZero()
    {
        // Arrange
        var item = new Item { Name = "Normal Item", SellIn = 5, Quality = 0 };

        // Act
        _normalItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(0));
    }

    [Test]
    public void UpdateQuality_QualityIsOne_AfterSellDate_DecreasesToZero()
    {
        // Arrange
        var item = new Item { Name = "Normal Item", SellIn = -1, Quality = 1 };

        // Act
        _normalItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(0));
    }
}
