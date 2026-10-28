using ConsoleApp66;
using System.Collections;
using System.Linq;
using static ConsoleApp66.Source;
namespace ConsoleApp66
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
        public override string ToString() => $"ProductID={ProductID}, ProductName={ProductName}, Category={Category}, UnitPrice={UnitPrice:C2}, UnitsInStock={UnitsInStock}";
    }


    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
        public override string ToString() => $"{OrderID}: {OrderDate:d} for {Total:C2}";
    }

    public class Customer
    {
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public Order[] Orders { get; set; }
        public override string ToString() => $"{CustomerID} {Address}\n{City}, {Region} {PostalCode} {Country}\n{Phone}";
    }
    public class Student
    {
        public string Name { get; set; }
        public int Grade { get; set; }
        public string Major { get; set; }
    }
}
    internal class Program
    {
        static void Main(string[] args)
        {

        #region q1
        var productcatoagy = from s in ProductList
                             where s.Category == "Seafood"
                             select new { s.ProductName, s.UnitPrice };

        foreach (var item in productcatoagy)
        {
            Console.WriteLine(item);
        }
        #endregion
        #region q2
        var onlyname = from pr in ProductList
                       select pr.ProductName;
        foreach (var item in onlyname)
        {
            Console.WriteLine(item);
        }
        #endregion
        #region q3
        var ascend = from asi in ProductList
                     orderby asi.UnitPrice ascending
                     select new { asi.ProductName, asi.UnitPrice };
        foreach (var item in ascend)
        {
            Console.WriteLine(item);
        }

        #endregion
        #region q4
        var unpriceRange = from pro in ProductList
                           where pro.UnitPrice >= 10.0000M && pro.UnitPrice <= 30.0000M
                           select pro;
        foreach (var item in unpriceRange)
        {
            Console.WriteLine(item);
        }
        #endregion
        #region q5
        var unpricestockkr = from proo in ProductList
                             where proo.UnitsInStock > 0 && proo.Category.Contains("Condiments")
                             select proo;
        foreach (var item in unpricestockkr)
        {
            Console.WriteLine(item);
        }
        #endregion
        #region q6
        var newanymous = new { Name = ProductList[0].ProductName, PRICE = ProductList[0].UnitPrice, stockStatus = ProductList[0].UnitsInStock > 0 ? "avilable" : "out of stock" };
        Console.WriteLine(newanymous);

        #endregion
        #region q7
        var sortName = ProductList.Select((produ, i) => $"{i + 1}. {produ.ProductName}");
        foreach (var item in sortName)
        {
            Console.WriteLine(item);
        }
        #endregion
        #region q8
        var sortCatorageandun = from ca in ProductList
                                orderby ca.Category, ca.UnitsInStock descending
                                select ca;
        foreach (var item in sortCatorageandun)
        {
            Console.WriteLine(item);
        }
        #endregion
        #region q9
        var newproduct = from so in ProductList
                         where so.Category.Contains("Beverages")
                         orderby so.UnitPrice descending
                         select new { so.ProductName, so.UnitsInStock };
        foreach (var item in newproduct)
        {
            Console.WriteLine(item);
        }
        #endregion
        #region q10
        var cairysentax = from Qi in CustomerList
                          from o in Qi.Orders
                          where o.OrderDate.Year >= 1997
                          select new
                          { Qi.CustomerID, o.OrderDate };
        foreach (var item in cairysentax)
        {
            Console.WriteLine(item);

        }
        #endregion
        #region q11
        var locationIDpro = ProductList.Select((Num, i) => $"{i + 1}_{Num.ProductName}");
        foreach (var item in locationIDpro)
        {
            Console.WriteLine(item);
        }
        #endregion
        #region q12
        string[] arr = { "appLE", "AbAcUs", "bRaNch", "BlUeBeRry", "CiOvEr", "cHeRry" };
        var sortarr = arr.OrderBy(x => x.Length).ThenBy(o => o, StringComparer.OrdinalIgnoreCase);
        foreach (var item in sortarr)
        {
            Console.WriteLine(item);
        }
        #endregion
        #region q13
        var sortreplace = arr.Where(W => W.Length > 0 && char.ToLower(W[1])=='i').Reverse();
        foreach (var item in sortreplace)
        {
            Console.WriteLine(item);
        }

        #endregion





    }
}


