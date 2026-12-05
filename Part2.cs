using LINQ.Models;
using static LINQ.DataSources.Source;
namespace LINQ
{
	internal class Part2
	{
		public static void Run()
		{
			var top3 = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
			foreach (var p in top3)
			    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

			var page2 = ProductList.Skip(5).Take(5);
			foreach (var p in page2)
			    Console.WriteLine(p.ProductName);

			var cheap = ProductList.TakeWhile(p => p.UnitPrice < 25);
			foreach (var p in cheap)
			    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

			bool allSeafoodInStock = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
			Console.WriteLine(allSeafoodInStock);

			int[] ids = { 3, 9, 13, 18 };
			Console.WriteLine(ids.Contains(9));

			var groups = ProductList.GroupBy(p => p.Category);
			foreach (var g in groups)
			    Console.WriteLine($"{g.Key}: {g.Count()}");

			var namesPerGroup = ProductList.GroupBy(p => p.Category)
			    .Select(g => new { Category = g.Key, Names = g.Select(p => p.ProductName) });
			foreach (var g in namesPerGroup)
			{
			    Console.WriteLine(g.Category);
			    foreach (var n in g.Names)
			        Console.WriteLine($"  {n}");
			}

			var bigCategories = ProductList.GroupBy(p => p.Category)
			    .Where(g => g.Count() > 3)
			    .Select(g => g.Key);
			foreach (var c in bigCategories)
			    Console.WriteLine(c);

			var countryTotals = from c in CustomerList
			                    group c by c.Country into g
			                    select new
			                    {
			                        Country = g.Key,
			                        Count = g.Count(),
			                        TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
			                    };
			foreach (var x in countryTotals)
			    Console.WriteLine($"{x.Country} - {x.Count} - {x.TotalOrderValue}");

			int totalUnits = ProductList.Sum(p => p.UnitsInStock);
			Console.WriteLine(totalUnits);

			decimal minPrice = ProductList.Min(p => p.UnitPrice);
			decimal maxPrice = ProductList.Max(p => p.UnitPrice);
			Console.WriteLine($"{minPrice} - {maxPrice}");

			var categories = ProductList.Select(p => p.Category).Distinct();
			foreach (var c in categories)
			    Console.WriteLine(c);

			int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
			int[] setB = { 3, 6, 9, 12, 15, 13 };
			var onlyInA = setA.Except(setB);
			foreach (var n in onlyInA)
			    Console.WriteLine(n);

			string[] list1 = { "Germany", "France", "UK", "Spain" };
			string[] list2 = { "france", "SPAIN", "Italy" };
			var onlyInList1 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
			foreach (var c in onlyInList1)
			    Console.WriteLine(c);

			var dict = ProductList.ToDictionary(p => p.ProductID);
			var product18 = dict[18];
			Console.WriteLine($"{product18.ProductID} - {product18.ProductName}");

			var firstOver50 = ProductList.First(p => p.UnitPrice > 50);
			Console.WriteLine(firstOver50.ProductName);

			var firstOver500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
			if (firstOver500 == null)
			    Console.WriteLine("null");
			else
			    Console.WriteLine(firstOver500.ProductName);

			var row7 = Enumerable.Range(1, 10).Select(i => $"7 x {i} = {7 * i}");
			foreach (var r in row7)
			    Console.WriteLine(r);

			var evens = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
			foreach (var n in evens)
			    Console.WriteLine(n);

			var combined = ProductList.Take(3).Select(p => p.ProductName)
			    .Concat(CustomerList.Take(3).Select(c => c.CustomerName));
			foreach (var s in combined)
			    Console.WriteLine(s);

			var sold = ProductList.Zip(CustomerList, (p, c) => $"{p.ProductName} sold to {c.CustomerName}");
			foreach (var s in sold)
			    Console.WriteLine(s);
		}
	}
}
