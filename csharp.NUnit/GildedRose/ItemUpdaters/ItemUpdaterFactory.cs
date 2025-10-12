using System.Collections.Generic;

using GildedRoseKata.Models;

namespace GildedRoseKata.ItemUpdaters
{

    public static class ItemUpdaterFactory
    {
        private static readonly Dictionary<string, IItemUpdater> _updaters = new()
    {
        { "Aged Brie", new AgedBrieItem() },
        { "Backstage passes to a TAFKAL80ETC concert", new BackstagePassesItem() },
        { "Sulfuras, Hand of Ragnaros", new SulfurasItem() }
    };

        private static readonly IItemUpdater _defaultUpdater = new NormalItem();

        public static IItemUpdater GetUpdater(string itemName)
        {
            return _updaters.TryGetValue(itemName, out var updater)
                ? updater
                : _defaultUpdater;
        }
    }
}
