using GildedRoseKata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseKata.ItemUpdaters
{
    public interface IItemUpdater
    {
        void UpdateQuality(Item item);
    }
}
