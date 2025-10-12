using GildedRoseKata.Models;
using GildedRoseKata.ItemUpdaters;
using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    IList<Item> Items;

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {
            IItemUpdater updater = ItemUpdaterFactory.GetUpdater(item.Name);
            updater.UpdateQuality(item);
        }
    }
}
