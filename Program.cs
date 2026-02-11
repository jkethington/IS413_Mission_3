//This is the beginning of my food pantry application. it will add food, remove food, and list food items in the pantry.

using Mission_3_FoodPantry;
using System;
using System.ComponentModel;
using System.Xml.Linq;
List<foodItem> inventory = new List<foodItem>();

Console.WriteLine("Welcome to the Food Pantry Application!");
bool Running = true;

while (Running == true)
    {
    Console.WriteLine("Please select an option (1-4):");
    Console.WriteLine("1. Add Food Item");
    Console.WriteLine("2. Remove Food Item");
    Console.WriteLine("3. List Food Items");
    Console.WriteLine("4. Exit");

    bool isValid = int.TryParse(Console.ReadLine(), out int option);

    if (isValid && option >= 1 && option <= 4)
    {
        if (option == 1)
        {
            // Call the addItems method from FoodPantryFunctions
            Console.WriteLine("Enter the name of the food item to add:");
            string itemName = Console.ReadLine();
            Console.WriteLine("Enter the catagory of the food item to add:");
            string itemCategory = Console.ReadLine();
            Console.WriteLine("Enter the quantity of the food item to add:");
            int itemQuantity = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the expiration date of the food item to add (MM/DD/YYYY):");
            DateTime itemExpiration = DateTime.Parse(Console.ReadLine());

            foodItem newItem = new foodItem(itemName, itemCategory, itemQuantity, itemExpiration);
            inventory.Add(newItem);
        }
        else if (option == 2)
        {
            // Call the removeItems method from FoodPantryFunctions
            Console.WriteLine("Enter the name of the food item to remove:");
            string itemNameToRemove = Console.ReadLine();
            foodItem itemToRemove = inventory.Find(item => item.Name.Equals(itemNameToRemove, StringComparison.OrdinalIgnoreCase));

            if (itemToRemove != null)
            {
                inventory.Remove(itemToRemove);
                Console.WriteLine($"Removed {itemNameToRemove} from inventory.");
            }
            else
            {
                Console.WriteLine($"Item {itemNameToRemove} not found in inventory.");
            }
        }
        else if (option == 3)
            {
            // List each item
                if(inventory.Count == 0)
                {
                    Console.WriteLine("Inventory is empty.");
                }
                else
                {
                    Console.WriteLine("\nCurrent Inventory:");
                    foreach (foodItem item in inventory)
                    {
                        Console.WriteLine("------------------------");
                        Console.WriteLine($"Name: {item.Name}");
                        Console.WriteLine($"Category: {item.Category}");
                        Console.WriteLine($"Quantity: {item.Quantity}");
                        Console.WriteLine($"Expiration Date: {item.expirationDate.ToShortDateString()}");
                    }
                    Console.WriteLine("------------------------");
                }
            }
        else if (option == 4)
                {
                    Running = false;
                    Console.WriteLine("Exiting the application. Goodbye!");
                }
        }
    else
        {
            Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");

        }
    }