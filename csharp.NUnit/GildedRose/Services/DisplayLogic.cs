using GildedRoseKata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseKata.Services
{
    public class InventoryDisplay
    {
        public void DisplayDay(int dayNumber, IList<Item> items)
        {
            DisplayHeader(dayNumber);
            DisplayItems(items);
            Console.WriteLine();
        }

        private void DisplayHeader(int dayNumber)
        {
            Console.WriteLine($"-------- day {dayNumber} --------");
            Console.WriteLine("name, sellIn, quality");
        }

        private void DisplayItems(IList<Item> items)
        {
            foreach (var item in items)
            {
                Console.WriteLine($"{item.Name}, {item.SellIn}, {item.Quality}");
            }
        }
    }
}
