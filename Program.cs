
//1)
//using System;
//using System.Data.SqlClient;

//class Program
//{
//    static void ShowStatistics()
//    {
//        string cs = "YOUR_CONNECTION_STRING";

//        using (var conn = new SqlConnection(cs))
//        {
//            conn.Open();
//            int firmsCount = (int)new SqlCommand("SELECT COUNT(*) FROM Firms", conn).ExecuteScalar();
//            int salesCount = (int)new SqlCommand("SELECT COUNT(*) FROM Sales", conn).ExecuteScalar();
//            Console.WriteLine($"Firms: {firmsCount}");
//            Console.WriteLine($"Sales: {salesCount}");
//            var salesCmd = new SqlCommand(@"
//                SELECT 
//                    MIN(SaleDate),
//                    MAX(SaleDate),
//                    MIN(TotalAmount),
//                    MAX(TotalAmount),
//                    AVG(TotalAmount)
//                FROM Sales", conn);

//            using (var r = salesCmd.ExecuteReader())
//            {
//                if (r.Read())
//                {
//                    Console.WriteLine("\nSales stats:");
//                    Console.WriteLine($"First sale: {r[0]}");
//                    Console.WriteLine($"Last sale: {r[1]}");
//                    Console.WriteLine($"Min чек: {r[2]}");
//                    Console.WriteLine($"Max чек: {r[3]}");
//                    Console.WriteLine($"Avg чек: {r[4]}");
//                }
//            }
//            int maxItems = (int)new SqlCommand(@"
//                SELECT MAX(ItemCount) FROM Sales", conn).ExecuteScalar();

//            Console.WriteLine($"Max items in sale: {maxItems}");
//            var firmCmd = new SqlCommand(@"
//                SELECT MIN(EmployeeCount), MAX(EmployeeCount)
//                FROM Firms", conn);
//            using (var r = firmCmd.ExecuteReader())
//            {
//                if (r.Read())
//                {
//                    Console.WriteLine("\nFirms stats:");
//                    Console.WriteLine($"Min employees: {r[0]}");
//                    Console.WriteLine($"Max employees: {r[1]}");
//                }
//            }
//        }
//    }
//    static void Main()
//    {
//        ShowStatistics();
//    }
//}


//2)

//using System;
//using System.Data.SqlClient;
//using Dapper;
//class Program
//{
//    static void ShowStatistics()
//    {
//        string cs = "YOUR_CONNECTION_STRING";

//        using (var conn = new SqlConnection(cs))
//        {
//            conn.Open();
//            int firmsCount = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Firms");
//            int salesCount = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Sales");

//            Console.WriteLine($"Firms: {firmsCount}");
//            Console.WriteLine($"Sales: {salesCount}");
//            var salesStats = conn.QueryFirst(@"
//                SELECT 
//                    MIN(SaleDate) AS FirstSale,
//                    MAX(SaleDate) AS LastSale,
//                    MIN(TotalAmount) AS MinCheck,
//                    MAX(TotalAmount) AS MaxCheck,
//                    AVG(TotalAmount) AS AvgCheck
//                FROM Sales");

//            Console.WriteLine("\nSales stats:");
//            Console.WriteLine($"First: {salesStats.FirstSale}");
//            Console.WriteLine($"Last: {salesStats.LastSale}");
//            Console.WriteLine($"Min: {salesStats.MinCheck}");
//            Console.WriteLine($"Max: {salesStats.MaxCheck}");
//            Console.WriteLine($"Avg: {salesStats.AvgCheck}");

//            int maxItems = conn.ExecuteScalar<int>("SELECT MAX(ItemCount) FROM Sales");
//            Console.WriteLine($"Max items: {maxItems}");
//            var firmStats = conn.QueryFirst(@"
//                SELECT 
//                    MIN(EmployeeCount) AS MinEmp,
//                    MAX(EmployeeCount) AS MaxEmp
//                FROM Firms");

//            Console.WriteLine("\nFirms stats:");
//            Console.WriteLine($"Min employees: {firmStats.MinEmp}");
//            Console.WriteLine($"Max employees: {firmStats.MaxEmp}");
//        }
//    }
//    static void Main()
//    {
//        ShowStatistics();
//    }
//}


//3)

using System;
using System.Linq;

class Program
{
    static void ShowStatistics()
    {
        using (var db = new AppDbContext())
        {
            Console.WriteLine($"Firms: {db.Firms.Count()}");
            Console.WriteLine($"Sales: {db.Sales.Count()}");
            Console.WriteLine("\nSales stats:");
            Console.WriteLine($"First: {db.Sales.Min(x => x.SaleDate)}");
            Console.WriteLine($"Last: {db.Sales.Max(x => x.SaleDate)}");
            Console.WriteLine($"Min: {db.Sales.Min(x => x.TotalAmount)}");
            Console.WriteLine($"Max: {db.Sales.Max(x => x.TotalAmount)}");
            Console.WriteLine($"Avg: {db.Sales.Average(x => x.TotalAmount)}");
            Console.WriteLine($"Max items: {db.Sales.Max(x => x.ItemCount)}");
            Console.WriteLine("\nFirms stats:");
            Console.WriteLine($"Min employees: {db.Firms.Min(x => x.EmployeeCount)}");
            Console.WriteLine($"Max employees: {db.Firms.Max(x => x.EmployeeCount)}");
        }
    }
    static void Main()
    {
        ShowStatistics();
    }
}