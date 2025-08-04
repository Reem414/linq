using System.Diagnostics;

namespace linq
{
    internal class Prouduct
    {
        static void Main(string[] args)
        {
            
            var products = ProductDataGenerator.GetProducts();
            ProductDataGenerator.Printproduct(products);
            var where = products.Where(pro => pro.Price == 30).First();
            ProductDataGenerator.Printproduct(new List<Product> { where });
            var dis= products .DistinctBy(p => p.Price);
            IEnumerable<int> ints = new[] { 2, 2, 4, 6, 3, 6, 5 };
           // int result = ints.Min();
           int result = ints.Count();
          //  double  result = ints.Average();
            Console.WriteLine(result);

            var where =

            //last
            //firstOrdefoult
            //union



        }
    }
}
