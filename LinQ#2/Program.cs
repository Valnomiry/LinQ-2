using static LinQ_2.DataSources.Source;

namespace LinQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //LinQ
            //1.Get top 3 most expensive products
            var expansiveProduct = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            foreach (var product in expansiveProduct)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            }

            //2.show page 2 of products, with page size = 5
            var page2Products = ProductList.Skip(5).Take(5);
            Console.WriteLine("\n\nPage 2 Products:");
            foreach (var product in page2Products)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            }

            //3.Take products from the list as long as Their UnitPrice is less than
            //$25(list is ordered by price).
            Console.WriteLine("\n\nCheap Products:");
            var cheapProducts = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            foreach (var product in cheapProducts)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            }

            //4.Check if ALL products in the "Seafood" category are in stock
            Console.WriteLine("\n\nAll Seafood Products in Stock:");
            var allSeafoodProducts = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            Console.WriteLine(allSeafoodProducts);

            //5.Check if the ID list contains 9
            int[] ids = { 3, 9, 13, 18 };
            Console.WriteLine("\n\nID List Contains 9:");
            var idListContains9 = ids.Contains(9);
            Console.WriteLine(idListContains9);

            //6.Group all products by Category and print each group with its
            //product count.
            Console.WriteLine("\n\nProducts by Category:");
            var productsByCategory = ProductList.GroupBy(p => p.Category).Select(g => new { Category = g.Key, Count = g.Count() });
            foreach (var product in productsByCategory)
            {
                Console.WriteLine($"{product.Category} - {product.Count}");
            }

            //7.Group products by Category and project only product names per
            //group
            Console.WriteLine("\n\nProducts by Category:");

            //8.Find all categories that have MORE THAN 3 products
            Console.WriteLine("\n\nCategories with More Than 3 Products:");
            var categoriesWithMoreThan3Products = ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3).Select(g => g.Key);
            foreach (var category in categoriesWithMoreThan3Products)
            {
                Console.WriteLine(category);
            }

            //9.Using QUERY SYNTAX, group customers by Country, and for each
            //group select { Country, Count, TotalOrderValue }.
            Console.WriteLine("\n\nCustomers by Country:");
            var customersByCountry = CustomerList.GroupBy(c => c.Country).Select(g => new { Country = g.Key, Count = g.Count(), TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total)) });
            foreach (var customer in customersByCountry)
            {
                Console.WriteLine($"{customer.Country} - {customer.Count} - {customer.TotalOrderValue:C2}");
            }

            //10.Calculate the total number of units in stock across all products
            Console.WriteLine("\n\nTotal Units in Stock:");
            var totalUnitsInStock = ProductList.Sum(p => p.UnitsInStock);
            Console.WriteLine(totalUnitsInStock);

            //11.Find the CHEAPEST and MOST EXPENSIVE product prices
            Console.WriteLine("\n\nCheapest Product Price:");
            var cheapestProductPrice = ProductList.Min(p => p.UnitPrice);
            Console.WriteLine(cheapestProductPrice);
            Console.WriteLine("\n\nMost Expensive Product Price:");
            var mostExpensiveProductPrice = ProductList.Max(p => p.UnitPrice);
            Console.WriteLine(mostExpensiveProductPrice);


            //12.Get a distinct list of all product categories
            Console.WriteLine("\n\nDistinct Product Categories:");
            var distinctProductCategories = ProductList.Select(p => p.Category).Distinct();
            foreach (var category in distinctProductCategories)
            {
                Console.WriteLine(category);
            }


            //13.find product IDs that are in setA but NOT in setB
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            Console.WriteLine("\n\nProduct IDs in SetA but Not in SetB:");
            var productIdsInSetAButNotInSetB = setA.Except(setB);
            foreach (var id in productIdsInSetAButNotInSetB)
            {
                Console.WriteLine(id);
            }


            //14.Find countries that appear in list1 but NOT in list2
            //            (case -insensitive).
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            Console.WriteLine("\n\nCountries in List1 but Not in List2:");
            var countriesInList1ButNotInList2 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            foreach (var country in countriesInList1ButNotInList2)
            {
                Console.WriteLine(country);
            }


            //15.Build a Dictionary<int, Product> keyed by ProductID. Then
            //retrieve and print the product with ID = 18.
            Console.WriteLine("\n\nProduct Dictionary:");
            Dictionary<int, Product> productDictionary = ProductList.ToDictionary(p => p.ProductID);
            Console.WriteLine("\n\nProduct with ID = 18:");
            var productWithId18 = productDictionary[18];
            Console.WriteLine(productWithId18);

            //16.Get the first product whose price is greater than $50.
            Console.WriteLine("\n\nFirst Product with Price Greater Than $50:");
            var firstProductWithPriceGreaterThan50 = ProductList.First(p => p.UnitPrice > 50);
            Console.WriteLine(firstProductWithPriceGreaterThan50);

            //17.Try to get the first product with a price > $500.it returns null
            //instead of throwing.
            Console.WriteLine("\n\nFirst Product with Price Greater Than $500:");
            var firstProductWithPriceGreaterThan500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine(firstProductWithPriceGreaterThan500);

            //18.Generate a multiplication table row for 7
            Console.WriteLine("\n\nMultiplication Table for 7:");
            var multiplicationTableFor7 = Enumerable.Range(1, 10).Select(i => i * 7);
            foreach (var number in multiplicationTableFor7)
            {
                Console.WriteLine(number);
            }

            //19.Generate even numbers between 1 and 30.
            Console.WriteLine("even numbers between 1 and 30");
            var evenNumbersBetween1And30 = Enumerable.Range(1, 30).Where(i => i % 2 == 0);
            foreach (var number in evenNumbersBetween1And30)
            {
                Console.WriteLine(number);
            }

            //20.Concatenate the first 3 product names with the first 3
            //customer company names into a single sequence.
            Console.WriteLine("\n\nFirst 3 Product Names and First 3 Customer Company Names:");
            var first3ProductNames = ProductList.Take(3).Select(p => p.ProductName);
            var first3CustomerCompanyNames = CustomerList.Take(3).Select(c => c.CompanyName);
            var concatenatedSequence = first3ProductNames.Concat(first3CustomerCompanyNames);
            foreach (var name in concatenatedSequence)
            {
                Console.WriteLine(name);
            }

            //21.Pair each product with a customer(by position) and produce
            //a string "ProductName sold to CompanyName".
            Console.WriteLine("\n\nProduct Names and Customer Company Names:");
            var productNamesAndCustomerCompanyNames = ProductList.Zip(CustomerList, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
            foreach (var name in productNamesAndCustomerCompanyNames)
            {
                Console.WriteLine(name);
            }

        }
    }
}
