using DataBaseFirst.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataBaseFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using MyNorthWindContext dbContext = new MyNorthWindContext();

            #region Running raw SQL queries
            #region Select Statements
            //var result = dbContext.Products.FromSqlRaw("SELECT * FROM Products WHERE ProductID = 1");
            //int productId = 1;
            //var result = dbContext.Products.FromSqlInterpolated($"SELECT * FROM Products WHERE ProductID = {productId}");
            //foreach (var product in result)
            //{
            //    Console.WriteLine(product.ProductName);
            //}
            #endregion


            #region Update Statement
            //var rowsAffected = dbContext.Database.ExecuteSqlRaw("UPDATE Products SET ProductName = 'Tea' WHERE ProductID = 1");
            //int productId = 1;
            //rowsAffected = dbContext.Database.ExecuteSqlInterpolated($"UPDATE Products SET ProductName = 'Tea' WHERE ProductID = {productId}");
            #endregion
            #endregion

        }
    }
}
