namespace FreshMart
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = CreateSampleProducts();
            List<Sale> sales = CreateSampleSales();
            List<SaleDetail> saleDetails = CreateSampleSaleDetails();

            Console.WriteLine("=== Products Low in Stock ===");
            var lowStockProducts = products.Where(p => p.isLowStock).ToList();
            foreach (var product in lowStockProducts)
            {
                Console.WriteLine($"Product: {product.Name}, Stock: {product.QuantityinStock}");
            }

            Console.WriteLine("\n=== Top 5 Selling Products This Month ===");
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var topProducts = saleDetails
                .Join(sales, sd => sd.OrderId, s => s.SaleId, (sd, s) => new { sd, s })
                .Where(x => x.s.Date.Month == currentMonth && x.s.Date.Year == currentYear)
                .Join(products, x => x.sd.ProductId, p => p.ProductId, (x, p) => new { x.sd, p })
                .GroupBy(x => new { x.p.ProductId, x.p.Name })
                .Select(g => new
                {
                    ProductName = g.Key.Name,
                    TotalQuantitySold = g.Sum(x => x.sd.QuantitySold)
                })
                .OrderByDescending(x => x.TotalQuantitySold)
                .Take(5)
                .ToList();

            foreach (var item in topProducts)
            {
                Console.WriteLine($"Product: {item.ProductName}, Quantity Sold: {item.TotalQuantitySold}");
            }

            Console.WriteLine("\n=== Total Revenue Per Day ===");
            var revenuePerDay = sales
                .Join(saleDetails, s => s.SaleId, sd => sd.OrderId, (s, sd) => new { s, sd })
                .Join(products, x => x.sd.ProductId, p => p.ProductId, (x, p) => new { x.s, x.sd, p })
                .GroupBy(x => x.s.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalRevenue = g.Sum(x => x.sd.QuantitySold * x.p.UnityPrice * (1 + Sale.Vat))
                })
                .OrderBy(x => x.Date)
                .ToList();

            foreach (var day in revenuePerDay)
            {
                Console.WriteLine($"Date: {day.Date}, Revenue: {day.TotalRevenue:C}");
            }
        }

        static List<Product> CreateSampleProducts()
        {
            return new List<Product>
            {
                new Product(1, "Apple", 5, 8, false),
                new Product(2, "Banana", 3, 15, false),
                new Product(3, "Orange", 4, 5, false),
                new Product(4, "Milk", 10, 20, false),
                new Product(5, "Bread", 7, 3, false),
                new Product(6, "Eggs", 12, 25, false)
            };
        }

        static List<Sale> CreateSampleSales()
        {
            return new List<Sale>();
        }

        static List<SaleDetail> CreateSampleSaleDetails()
        {
            return new List<SaleDetail>();
        }
    }
}