using GildedRoseKata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseKata.ItemUpdaters
{
    public class SulfurasItem : IItemUpdater
    {
        public void UpdateQuality(Item item)
        {
            // Legendary item no decay of Quality
        }
    }
}
