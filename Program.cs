using System;
using System.Collections.Generic;
using System.IO;

class Product
{
    public string Name;
    public string Code;
    public string Description;
    public decimal Price;
}

class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>();
        Console.WriteLine("Choose input method:");
        Console.WriteLine("1 - Enter products through console");
        Console.WriteLine("2 - Read products from CSV file");
        Console.Write("Your choice: ");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            ReadFromConsole(products);
        }
        else if (choice == "2")
        {
            ReadFromCsv(products);
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }

        Console.WriteLine("\nValid Products Added:");
        foreach (var p in products)
        {
            Console.WriteLine($"{p.Name} - {p.Code} - {p.Price}");
        }
    }

    static void ReadFromConsole(List<Product> products)
    {
        while (true)
        {
            Console.Write("Enter product name (or type 'done' to finish): ");
            string name = Console.ReadLine();
            if (name.ToLower() == "done")
                break;

            Console.Write("Enter product code: ");
            string code = Console.ReadLine();

            Console.Write("Enter product description: ");
            string desc = Console.ReadLine();

            Console.Write("Enter product price: ");
            decimal price;
            if (!decimal.TryParse(Console.ReadLine(), out price))
            {
                Console.WriteLine("Invalid price. Product skipped.");
                continue;
            }

            if (!ValidateProduct(products, name, code, desc, price))
                continue;

            products.Add(new Product { Name = name, Code = code, Description = desc, Price = price });
        }
    }

    static void ReadFromCsv(List<Product> products)
    {
        while (true)
        {
            Console.Write("Enter CSV file path: ");
            string path = Console.ReadLine();

            try
            {
                string[] lines = File.ReadAllLines(path);

                foreach (var line in lines)
                {
                    string[] parts = line.Split(',');

                    if (parts.Length != 4)
                    {
                        Console.WriteLine($"Invalid line skipped: {line}");
                        continue;
                    }

                    string name = parts[0];
                    string code = parts[1];
                    string desc = parts[2];
                    decimal price;

                    if (!decimal.TryParse(parts[3], out price))
                    {
                        Console.WriteLine($"Invalid price for product: {name}");
                        continue;
                    }

                    if (!ValidateProduct(products, name, code, desc, price))
                        continue;

                    products.Add(new Product { Name = name, Code = code, Description = desc, Price = price });
                }

                break;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("File not found. Try again.");
            }
            catch (IOException)
            {
                Console.WriteLine("Error reading the file. Try another file.");
            }
            catch
            {
                Console.WriteLine("Corrupt or unreadable CSV file.");
            }
        }
    }

    static bool ValidateProduct(List<Product> products, string name, string code, string desc, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
        {
            Console.WriteLine("Invalid name. Product skipped.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(code) || code.Length > 50)
        {
            Console.WriteLine("Invalid code. Product skipped.");
            return false;
        }

        foreach (var p in products)
        {
            if (p.Code == code)
            {
                Console.WriteLine("Duplicate code. Product skipped.");
                return false;
            }
        }

        if (desc.Length > 500)
        {
            Console.WriteLine("Description too long. Product skipped.");
            return false;
        }

        return true;
    }
}
