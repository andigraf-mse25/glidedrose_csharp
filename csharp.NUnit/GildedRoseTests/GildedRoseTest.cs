using System.Collections.Generic;
using GildedRoseKata;
using GildedRoseKata.Models;
using NUnit.Framework;

namespace GildedRoseTests;

[TestFixture]
public class GildedRoseTest
{
    [Test]
    public void UpdateQuality_WithMultipleItems_UpdatesAllItems()
    {
        // Arrange
        var items = new List<Item>
        {
            new Item { Name = "Normal Item", SellIn = 10, Quality = 20 },
            new Item { Name = "Aged Brie", SellIn = 5, Quality = 10 }
        };
        var app = new GildedRose(items);

        // Act
        app.UpdateQuality();

        // Assert
        Assert.That(items[0].Quality, Is.EqualTo(19));
        Assert.That(items[1].Quality, Is.EqualTo(11));
    }

    [Test]
    public void UpdateQuality_EmptyList_DoesNotThrowException()
    {
        // Arrange
        var items = new List<Item>();
        var app = new GildedRose(items);

        // Act & Assert
        Assert.DoesNotThrow(() => app.UpdateQuality());
    }
}
