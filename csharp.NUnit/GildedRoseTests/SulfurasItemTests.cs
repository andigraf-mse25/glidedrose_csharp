using GildedRoseKata.ItemUpdaters;
using GildedRoseKata.Models;
using NUnit.Framework;

namespace GildedRoseTests.ItemUpdaters;

[TestFixture]
public class SulfurasItemTests
{
    private SulfurasItem _sulfurasItem;

    [SetUp]
    public void SetUp()
    {
        _sulfurasItem = new SulfurasItem();
    }

    [Test]
    public void UpdateQuality_NeverChangesQuality()
    {
        // Arrange
        var item = new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 10, Quality = 80 };

        // Act
        _sulfurasItem.UpdateQuality(item);

        // Assert
        Assert.That(item.Quality, Is.EqualTo(80));
    }

    [Test]
    public void UpdateQuality_NeverChangesSellIn()
    {
        // Arrange
        var item = new Item { Name = "Sulfuras, Hand of Ragnaros", SellIn = 10, Quality = 80 };

        // Act
        _sulfurasItem.UpdateQuality(item);

        // Assert
        Assert.That(item.SellIn, Is.EqualTo(10));
    }
}
