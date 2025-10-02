using Microsoft.Identity.Client;
using CAFEAPP.Models;
using System.Data.Common;
using System.Data;
using System;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data.SqlTypes;

namespace CAFEAPP.DBContext
{
    public class ProductsDB
    {
        private readonly SqlConnection connection;
        public ProductsDB(IConfiguration config) 
        {
            connection = new SqlConnection(config.GetConnectionString("ACO"));
        }

        public void uploadProduct(Products product)
        {
            var sqlStr = "[dbo].[UploadProduct]";
            var param = new DynamicParameters();
            param.Add("@productId", product.productId, DbType.Int32, ParameterDirection.Input);
            param.Add("@productName", product.productName, DbType.String, ParameterDirection.Input);
            param.Add("@productType", product.productType, DbType.String, ParameterDirection.Input);
            param.Add("@productUnit", product.productUnit, DbType.String, ParameterDirection.Input);
            param.Add("@productStocks", product.productStocks, DbType.Int32, ParameterDirection.Input);
            param.Add("@productPrice", product.productPrice, DbType.Decimal, ParameterDirection.Input);
            connection.Execute(sqlStr, param, commandType: CommandType.StoredProcedure);
        }
        public void updateProduct(Products product)
        {
            var sqlStr = "[dbo].[UpdateProduct]";
            var param = new DynamicParameters();
            param.Add("@productId", product.productId, DbType.Int32, ParameterDirection.Input);
            param.Add("@productName", product.productName, DbType.String, ParameterDirection.Input);
            param.Add("@productType", product.productType, DbType.String, ParameterDirection.Input);
            param.Add("@productUnit", product.productUnit, DbType.String, ParameterDirection.Input);
            param.Add("@productStocks", product.productStocks, DbType.Int32, ParameterDirection.Input);
            param.Add("@productPrice", product.productPrice, DbType.Decimal, ParameterDirection.Input);
            connection.Execute(sqlStr, param, commandType: CommandType.StoredProcedure);
        }
        public void DeleteProduct(int productId)
        {
            var sqlStr = "[dbo].[DeleteProduct]";
            var param = new { productId = productId };
            connection.Execute(sqlStr, param, commandType: CommandType.StoredProcedure);
        }
        public IEnumerable<Products> productList()
        {
            var sqlString = "[dbo].[DisplayProducts]";
            return connection.Query<Products>(sqlString);
        }
        public IEnumerable<Products> findProductById(int productId)
        {
            var sqlString = "[dbo].[FindProductById]";
            var param = new { productId = productId };
            return connection.Query<Products>(sqlString, param);
        }
    }
}
