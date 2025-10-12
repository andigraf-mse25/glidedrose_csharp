using GildedRoseKata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseKata.Services
{
    public class InventorySimulator
    {
        private readonly InventoryDisplay _display;

        public InventorySimulator(InventoryDisplay display)
        {
            _display = display;
        }

        public void RunSimulation(IList<Item> items, int days)
        {
            var gildedRose = new GildedRose(items);

            for (int day = 0; day < days; day++)
            {
                _display.DisplayDay(day, items);
                gildedRose.UpdateQuality();
            }
        }
    }

}
