using System;
using InventorySystem;

class Program
{
    static void Main()
    {
        string filePath = "inventory.json";

        /
        var app = new InventoryApp(filePath);
        app.SeedSampleData();
        app.SaveData();
        Console.WriteLine(" Data saved to file.\n");

        
        var newAppSession = new InventoryApp(filePath);
        newAppSession.LoadData();
        Console.WriteLine(" Inventory loaded from file:\n");
        newAppSession.PrintAllItems();
    }
}
