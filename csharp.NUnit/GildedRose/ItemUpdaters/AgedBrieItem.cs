using GildedRoseKata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseKata.ItemUpdaters
{
    public class AgedBrieItem : IItemUpdater
    {
        public void UpdateQuality(Item item)
        {
            // Quality increases as it ages
            if (item.Quality < 50)
            {
                item.Quality++;
            }

            // Decrease SellIn
            item.SellIn--;

            // After sell date, quality increases twice as fast
            if (item.SellIn < 0 && item.Quality < 50)
            {
                item.Quality++;
            }
        }
    }
}