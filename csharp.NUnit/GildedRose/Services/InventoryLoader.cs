using GildedRoseKata.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GildedRoseKata.Services
{
    internal class InventoryLoader
    {
        public static IList<Item> LoadItemsFromJson(string filePath)
        {
            try
            {
                // Step 1: Read all the text from the JSON file
                string jsonString = File.ReadAllText(filePath);

                // Step 2: Deserialize (convert) the JSON into a List<Item>
                var items = JsonSerializer.Deserialize<List<Item>>(jsonString);

                // Step 3: Return the list (or empty list if null)
                return items ?? new List<Item>();
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Error: Could not find file '{filePath}'");
                return new List<Item>();
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error: Invalid JSON format - {ex.Message}");
                return new List<Item>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return new List<Item>();
            }
        }
    }
}
