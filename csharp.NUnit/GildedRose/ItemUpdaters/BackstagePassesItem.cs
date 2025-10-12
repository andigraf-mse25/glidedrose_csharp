using GildedRoseKata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseKata.ItemUpdaters
{
    public class BackstagePassesItem : IItemUpdater
    {
        public void UpdateQuality(Item item)
        {
            // Quality increases as concert approaches
            if (item.Quality < 50)
            {
                item.Quality++;

                // 10 days or less: +1 extra quality
                if (item.SellIn < 11 && item.Quality < 50)
                {
                    item.Quality++;
                }

                // 5 days or less: +1 additional quality
                if (item.SellIn < 6 && item.Quality < 50)
                {
                    item.Quality++;
                }
            }

            // Decrease SellIn
            item.SellIn--;

            // After concert, quality drops to 0
            if (item.SellIn < 0)
            {
                item.Quality = 0;
            }
        }
    }
}
