using System;

class Program
{
    static void Main()
    {
        var manager = new WareHouseManager();
        manager.SeedData();

        Console.WriteLine("\nGrocery Items:");
        manager.PrintAllItems(manager.Groceries);

        Console.WriteLine("\nElectronic Items:");
        manager.PrintAllItems(manager.Electronics);

        Console.WriteLine("\nTesting exceptions...");
        try
        {
            manager.Electronics.AddItem(new ElectronicItem(1, "Tablet", 5, "Apple", 12));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        manager.RemoveItemById(manager.Groceries, 99);
        try
        {
            manager.Electronics.UpdateQuantity(1, -5);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
