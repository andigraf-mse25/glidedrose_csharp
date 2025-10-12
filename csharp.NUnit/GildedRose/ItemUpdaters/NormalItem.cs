using GildedRoseKata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseKata.ItemUpdaters
{
    public class NormalItem : IItemUpdater
    {
        public void UpdateQuality(Item item)
        {
            // Decrease quality before sell date
            if (item.Quality > 0)
            {
                item.Quality--;
            }

            // Decrease SellIn
            item.SellIn--;

            // After sell date, quality degrades twice as fast
            if (item.SellIn < 0 && item.Quality > 0)
            {
                item.Quality--;
            }
        }
    }
}
