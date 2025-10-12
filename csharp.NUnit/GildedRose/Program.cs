using GildedRoseKata.Configuration;
using GildedRoseKata.Models;
using GildedRoseKata.Services;
using System.Collections.Generic;
using System;

public class Program
{
    public static void Main(string[] args)
    {
        var program = new Program();
        program.Run(args);
    }

    public void Run(string[] args)
    {
        Console.WriteLine("OMGHAI!");

        var config = new AppConfiguration();
        var display = new InventoryDisplay();
        var simulator = new InventorySimulator(display);

        string filePath = config.GetFilePath();
        IList<Item> items = InventoryLoader.LoadItemsFromJson(filePath);
        int days = config.ParseDays(args);

        simulator.RunSimulation(items, days);
    }
}
