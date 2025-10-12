using GildedRoseKata.ItemUpdaters;
using GildedRoseKata.Models;
using NUnit.Framework;

namespace GildedRoseTests.ItemUpdaters;

[TestFixture]
public class AgedBrieItemTests
{
    private AgedBrieItem _agedBrieItem;

    [SetUp]
    public void SetUp()
    {
        _agedBrieItem = new AgedBrieItem();
    }

    [Test]
    public void UpdateQuality_BeforeSellDate_IncreasesQualityByOne()
    {
        // Arrange
        var item = new Item { Name = "Aged Brie", SellIn = 10, Quality = 20 };

        // Act
        _agedBrieItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(21));
        Assert.That(item.SellIn, Is.EqualTo(9));
    }

    [Test]
    public void UpdateQuality_AfterSellDate_IncreasesQualityByTwo()
    {
        // Arrange
        var item = new Item { Name = "Aged Brie", SellIn = 0, Quality = 20 };

        // Act
        _agedBrieItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(22));
    }

    [Test]
    public void UpdateQuality_QualityAt50_DoesNotIncreaseAbove50()
    {
        // Arrange
        var item = new Item { Name = "Aged Brie", SellIn = 5, Quality = 50 };

        // Act
        _agedBrieItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(50));
    }

    [Test]
    public void UpdateQuality_QualityAt49_AfterSellDate_IncreasesTo50()
    {
        // Arrange
        var item = new Item { Name = "Aged Brie", SellIn = 0, Quality = 49 };

        // Act
        _agedBrieItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(50));
    }
}
