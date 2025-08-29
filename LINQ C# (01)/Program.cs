namespace LINQ_C___01_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Transformation Operators

            #region Q1

            //var res = ListGenerator.ProductList?.Select(n => n.ProductName?.Length > 0);

            //foreach (var product in res)
            //{
            //    Console.WriteLine(product);
            //}

            #endregion

            #region Q2

            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var res = words.Select(w => new { upper = w.ToUpper(), lower = w.ToLower() });

            //foreach (var product in res)
            //{
            //    Console.WriteLine(product);
            //}

            #endregion

            #region Q3

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var pairs = numbersA
            //    .SelectMany(a => numbersB, (a, b) => new { A = a, B = b })
            //    .Where(pair => pair.A < pair.B);

            //foreach (var pair in pairs)
            //{
            //    Console.WriteLine($"{pair.A} is less than  {pair.B}");
            //}

            #endregion

            #region Q4

            //var res = ListGenerator.OrderList.Where(o => o.Total < 500);

            //foreach (var order in res)
            //{
            //    Console.WriteLine(order);
            //}

            #endregion

            #region Q5

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Select((value, index) => new
            //{
            //    Value = value,
            //    IsMatch = (value == index)
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Value}: {item.IsMatch}");
            //}

            #endregion

            #endregion

            #region  Restriction Operators

            #region Q1

            //var outOfStock = ListGenerator.ProductList?.Where(p => p.UnitsInStock == 0);

            //foreach (var product in outOfStock)
            //{
            //    Console.WriteLine(product);
            //}

            #endregion

            #region Q2

            //var expensiveInStock = ListGenerator.ProductList?.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);

            //foreach (var product in expensiveInStock)
            //{
            //    Console.WriteLine(product);
            //}
            #endregion

            #region Q3

            // int[] Arr = { 3, 4, 2, 0, 1, 5, 6 };
            //
            // var matched = Arr.Select((val, index) => new { val, index })
            //  .Where(x => x.val == x.index);
            //
            // foreach (var item in matched)
            // {
            //  Console.WriteLine($"{item.val} at index {item.index}");
            // }

            #endregion

            #region Q4

            //var productInfo = ListGenerator.ProductList?.Select(p => new
            //{
            //    p.ProductName,
            //    p.Category,
            //    Price = p.UnitPrice
            //});

            #endregion

            #region Q5

            //var recentOrders = ListGenerator.OrderList.Where(o => o.OrderDate.Year >= 1998);

            //foreach (var order in recentOrders)
            //{
            //    Console.WriteLine(order);
            //}
            #endregion

            #endregion

            #region Ordering Operators

            #region Q1

            //var sortedByName = ListGenerator.ProductList?.OrderBy(p => p.ProductName);

            //foreach (var item in sortedByName)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q2

            //var sortedByStock = ListGenerator.ProductList?.OrderByDescending(p => p.UnitsInStock);

            //foreach (var item in sortedByStock)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q3

            //string[] Arr = { "zero", "one", "two", "three", "four",
            //  "five", "six", "seven", "eight", "nine" };

            //var sortedDigits = Arr.OrderBy(w => w.Length).ThenBy(w => w);

            //foreach (var item in sortedDigits)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q4

            //var sortedByCategoryAndPrice = ListGenerator.ProductList
            // .OrderBy(p => p.Category)
            // .ThenByDescending(p => p.UnitPrice);

            //foreach (var item in sortedByCategoryAndPrice)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q5

            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = Arr.OrderBy(w => w.Length)
            // .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (string sortedWord in sortedWords)
            //{
            //    Console.WriteLine(sortedWord);
            //}

            #endregion

            #region Q6

            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };


            //var digitsWithI = Arr.Where(w => w.Length > 1 && w[1] == 'i')
            // .Reverse();

            //foreach (var se in digitsWithI)
            //{
            //    Console.WriteLine(se);
            //}


            #endregion

            #endregion

        }
    }
}
