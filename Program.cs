using System.Text.Json;

namespace BudgetManager
{
    internal class Program
    {

        public class Item
        {
            public string Category { get; set; }
            public decimal Price { get; set; }
            public DateTime Date { get; set; }

            public Item (string category, decimal price)
            {
                Category = category;
                Price = price;
                Date = DateTime.Now;
            }
        }
        public class BudgetManager
        {
            List<Item> items;

            private enum Category
            {
                HOUSEHOLD,
                FOOD,
                ELECTRONICS,
                CLOTHING,
                EQUIPMENT
            }
            public BudgetManager(string jsonPath)
            {
                try
                {
                    string json = File.ReadAllText(jsonPath);
                    items = JsonSerializer.Deserialize<List<Item>>(json);
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine($"{jsonPath} was not found in your directory.");
                    Console.WriteLine("Press to continue...");
                    Console.ReadLine();
                    Environment.Exit(1);
                }
              
            }

            public void GetCategoricalTotal()
            {
                Console.WriteLine("What category would you like to total: ");
                Console.WriteLine(" 1 - Household Appliances");
                Console.WriteLine(" 2 - Food");
                Console.WriteLine(" 3 - Electronics");
                Console.WriteLine(" 4 - Clothing");
                Console.WriteLine(" 5 - Equipment");
                Console.Write("Your choice: ");

                try
                {
                    int selectionInt = Convert.ToInt32(Console.ReadLine());
                    if (selectionInt <= 0 || selectionInt >= 6)
                    {
                        Console.WriteLine("Please choose a valid category number. Returning to main.");
                        return;
                    }
                    string selection = ReturnCategoryString(selectionInt);

                    List<Item> itemsInCategory = items.Where(item => item.Category == selection).ToList();

                    decimal total = 0;

                    foreach (Item item in itemsInCategory)
                    {
                        total += item.Price;
                    }

                    Console.WriteLine($"{selection} Total: " + total.ToString("F2"));
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
            public void AddExpense()
            {

                Console.WriteLine("Choose a category to add an item to: ");
                Console.WriteLine(" 1 - Household Appliances");
                Console.WriteLine(" 2 - Food");
                Console.WriteLine(" 3 - Electronics");
                Console.WriteLine(" 4 - Clothing");
                Console.WriteLine(" 5 - Equipment");
                Console.Write("Your choice: ");

                try
                {
                    int selection = Convert.ToInt32(Console.ReadLine());
                    if(selection <= 0 || selection >= 6)
                    {
                        Console.WriteLine("Please choose a valid category number. Returning to main.");
                        return;
                    }
                    string newCategory = ReturnCategoryString(selection);
                    Console.Clear();
                    Console.WriteLine(newCategory);

                    if (newCategory == null || newCategory == "")
                    {
                        Console.WriteLine("Error: No entry detected. Returning to main menu.");
                        return;
                    }


                    Console.Write("Price for the item: ");
                    string newPrice = Console.ReadLine();
                    Console.Clear();
                    try
                    {
                        decimal priceInt = Convert.ToInt32(newPrice);
                        if (priceInt < 0)
                        {
                            Console.WriteLine("Invalid price. Price must be over 0");
                            return;
                        }
                        Item newExpense = new Item(newCategory, priceInt);
                        items.Add(newExpense);

                        string json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText("budget.txt", json);

                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Please enter price in numbers with or without decimals");
                        return;                    
                    }

                }
                catch (FormatException) 
                {
                    Console.WriteLine("Please choose from the options above in a number");
                    return;        
                }

                }
            private string ReturnCategoryString(int category)
            {
                int selection = category - 1;
                switch (selection) {
                    case ((int)Category.HOUSEHOLD):
                    return "Household Appliances";
                    case ((int)Category.FOOD):
                        return "Food";
                    case ((int)Category.ELECTRONICS):
                        return "Electronics";
                    case ((int)Category.CLOTHING):
                        return "Clothing";
                    case ((int)Category.EQUIPMENT):
                        return "Equipment";
                    default:
                        return "";
                }

            }
        }
        static void Main(string[] args)
        {
            //Creating dummy data and a json
            //using (StreamWriter sw = new StreamWriter("budget.txt"))
            //{
            //    DateTime dateTime = DateTime.Now;
            //    string json = "[" +
            //        "\n  {" +
            //        "\n    \"Category\": \"Household Appliances\"," +
            //        "\n    \"Price\": \"50.50\"," +
            //        "\n    \"DateTime\": \"2025-10-26 15:45:12\"" +
            //        "\n  }" +
            //        "\n]";
            //    sw.Write(json);

            //    Console.WriteLine("Saved to json: budget.txt");
            //}

            BudgetManager personal = new BudgetManager("budget.txt");

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("Choose an option to handle your budget: ");
                Console.WriteLine(" 1 - Add new item to budget list");
                Console.WriteLine(" 2 - Check total for a category of items currently");
                Console.WriteLine(" 3 - Exit applications");
                Console.Write("Your choice: ");

                string selection = Console.ReadLine();
                int selectionToInt;

                try
                {
                    selectionToInt = Convert.ToInt32(selection);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Could not convert input into a valid number choice. Try again.");
                    selectionToInt = 0;
                }

                switch (selectionToInt)
                {
                    case (1):
                        personal.AddExpense();
                        Console.WriteLine("Press to continue...");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    case (2):
                        personal.GetCategoricalTotal();
                        Console.WriteLine("Press to continue...");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    case (3):
                        isRunning = false;
                        Console.Clear();
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("Please choose from the options");
                        Console.WriteLine("Press to continue...");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                }
            }
        }
    }
}
