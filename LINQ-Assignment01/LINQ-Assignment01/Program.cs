
using LINQ.DataSources;

namespace LINQ_Assignment01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1: Get all products from the "Seafood" category. Print name and price.
            Console.WriteLine("=== Q1: Seafood Products ===");
            var q1 = Source.ProductList
                .Where(p => p.Category == "Seafood")
                .Select(p => new { p.ProductName, p.UnitPrice });

            foreach (var item in q1)
                Console.WriteLine($"{item.ProductName} - {item.UnitPrice:C2}");
            #endregion

            #region Q2: Get a list of only the product names from ProductList.
            Console.WriteLine("\n=== Q2: Product Names ===");
            var q2 = Source.ProductList
                .Select(p => p.ProductName)
                .ToList();

            foreach (var name in q2)
                Console.WriteLine(name);
            #endregion

            #region Q3: Sort all products by UnitPrice (ascending). Print name and price.
            Console.WriteLine("\n=== Q3: Products Sorted by UnitPrice (ASC) ===");
            var q3 = Source.ProductList
                .OrderBy(p => p.UnitPrice)
                .Select(p => new { p.ProductName, p.UnitPrice });

            foreach (var item in q3)
                Console.WriteLine($"{item.ProductName} - {item.UnitPrice:C2}");
            #endregion

            #region Q4: Get all products where UnitPrice is between 10 and 30.
            Console.WriteLine("\n=== Q4: Products with UnitPrice between 10 and 30 ===");
            var q4 = Source.ProductList
                .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var item in q4)
                Console.WriteLine(item);
            #endregion

            #region Q5: Get all products in stock (UnitsInStock > 0) in "Condiments" category.
            Console.WriteLine("\n=== Q5: In-Stock Condiments Products ===");
            // Note: Category in Source.cs is "Spices & Condiments"
            var q5 = Source.ProductList
                .Where(p => p.UnitsInStock > 0 && p.Category.Contains("Condiments"));

            foreach (var item in q5)
                Console.WriteLine(item);
            #endregion

            #region Q6: Anonymous type with Name, Price, StockStatus.
            Console.WriteLine("\n=== Q6: Anonymous Type with StockStatus ===");
            var q6 = Source.ProductList
                .Select(p => new
                {
                    Name = p.ProductName,
                    Price = p.UnitPrice,
                    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
                });

            foreach (var item in q6)
                Console.WriteLine($"{item.Name} | {item.Price:C2} | {item.StockStatus}");
            #endregion

            #region Q7: Print each product's name with its 1-based position.
            Console.WriteLine("\n=== Q7: Products with 1-Based Position ===");
            var q7 = Source.ProductList
                .Select((p, index) => $"{index + 1}. {p.ProductName}");

            foreach (var item in q7)
                Console.WriteLine(item);
            #endregion

            #region Q8: Sort ProductList by Category ASC, then by UnitPrice DESC.
            Console.WriteLine("\n=== Q8: Sorted by Category ASC, then UnitPrice DESC ===");
            var q8 = Source.ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            foreach (var item in q8)
                Console.WriteLine($"{item.Category} | {item.ProductName} | {item.UnitPrice:C2}");
            #endregion

            #region Q9: Get "Beverages" products sorted by UnitsInStock DESC. Print name and stock.
            Console.WriteLine("\n=== Q9: Beverages Sorted by Stock DESC ===");
            var q9 = Source.ProductList
                .Where(p => p.Category == "Beverages")
                .OrderByDescending(p => p.UnitsInStock)
                .Select(p => new { p.ProductName, p.UnitsInStock });

            foreach (var item in q9)
                Console.WriteLine($"{item.ProductName} - Stock: {item.UnitsInStock}");
            #endregion

            #region Q10: QUERY SYNTAX with compound from clause: orders in 1997 or later.
            Console.WriteLine("\n=== Q10: Orders Placed in 1997 or Later (Query Syntax) ===");
            var q10 = Source.CustomerList
                         .SelectMany(c => c.Orders, (c, o) => new { c, o })
                         .Where(x => x.o.OrderDate.Year >= 1997)
                         .Select(x => new { x.c.CustomerID, x.o.OrderDate });

            foreach (var item in q10)
                Console.WriteLine($"CustomerID: {item.CustomerID} | OrderDate: {item.OrderDate:yyyy-MM-dd}");
            #endregion

            #region Q11: Show position number alongside ProductName.
            Console.WriteLine("\n=== Q11: Position Number Alongside ProductName ===");
            var q11 = Source.ProductList
                .Select((p, index) => new { Position = index + 1, p.ProductName });

            foreach (var item in q11)
                Console.WriteLine($"Position: {item.Position} - {item.ProductName}");
            #endregion

            #region Q12: Sort first by word length, then case-insensitive alphabetical sort.
            Console.WriteLine("\n=== Q12: Sort Words by Length then Case-Insensitive ===");
            string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var q12 = arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var word in q12)
                Console.WriteLine(word);
            #endregion

            #region Q13: Digits whose second letter is 'i', reversed from original order.
            Console.WriteLine("\n=== Q13: Digits with Second Letter 'i' (Reversed) ===");
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var q13 = digits
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse()
                .ToList();

            foreach (var digit in q13)
                Console.WriteLine(digit);
            #endregion
        }
    }
}
