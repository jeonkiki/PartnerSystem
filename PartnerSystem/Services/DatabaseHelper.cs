#nullable disable
using Microsoft.Data.Sqlite;
using PartnerSystem.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PartnerSystem.Services
{
    public static class DatabaseHelper
    {
        public static readonly string ConnectionString =
            $"Data Source={Path.Combine(AppContext.BaseDirectory, @"..\..\..\partner.db")}";

        #region Helpers

        public static void ExecuteNonQuery(string sql, params object[] parameters)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            using (var cmd = new SqliteCommand(sql, conn))
            {
                for (int i = 0; i < parameters.Length; i++)
                    cmd.Parameters.AddWithValue($"@p{i + 1}", parameters[i]);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static T QuerySingle<T>(string sql, Func<SqliteDataReader, T> mapper, params object[] parameters)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            using (var cmd = new SqliteCommand(sql, conn))
            {
                for (int i = 0; i < parameters.Length; i++)
                    cmd.Parameters.AddWithValue($"@p{i + 1}", parameters[i]);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return mapper(reader);
                    return default;
                }
            }
        }

        public static List<T> QueryList<T>(string sql, Func<SqliteDataReader, T> mapper, params object[] parameters)
        {
            var list = new List<T>();
            using (var conn = new SqliteConnection(ConnectionString))
            using (var cmd = new SqliteCommand(sql, conn))
            {
                for (int i = 0; i < parameters.Length; i++)
                    cmd.Parameters.AddWithValue($"@p{i + 1}", parameters[i]);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(mapper(reader));
                }
            }
            return list;
        }

        #endregion

        #region Partners

        public static List<Partner> GetAllPartners()
        {
            var partners = QueryList(
                "SELECT Id, PartnerType, Name, Director, Email, Phone, Address, Inn, Rating FROM Partners ORDER BY Name",
                r => new Partner
                {
                    Id = r.GetInt32(0),
                    PartnerType = r.GetString(1),
                    Name = r.GetString(2),
                    Director = r.GetString(3),
                    Email = r.GetString(4),
                    Phone = r.GetString(5),
                    Address = r.GetString(6),
                    Inn = r.GetString(7),
                    Rating = r.GetInt32(8)
                });

            foreach (var partner in partners)
            {
                partner.TotalSalesVolume = GetPartnerTotalVolume(partner.Id);
            }
            return partners;
        }

        public static decimal GetPartnerTotalVolume(int partnerId)
        {
            using (var conn = new SqliteConnection(ConnectionString))
            using (var cmd = new SqliteCommand(
                "SELECT COALESCE(SUM(pp.Quantity * p.MinPrice), 0) FROM PartnerProducts pp " +
                "JOIN Products p ON pp.ProductId = p.Id WHERE pp.PartnerId = @p1", conn))
            {
                cmd.Parameters.AddWithValue("@p1", partnerId);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
            }
        }

        public static Partner GetPartnerById(int id)
        {
            var partner = QuerySingle(
                "SELECT Id, PartnerType, Name, Director, Email, Phone, Address, Inn, Rating FROM Partners WHERE Id = @p1",
                r => new Partner
                {
                    Id = r.GetInt32(0),
                    PartnerType = r.GetString(1),
                    Name = r.GetString(2),
                    Director = r.GetString(3),
                    Email = r.GetString(4),
                    Phone = r.GetString(5),
                    Address = r.GetString(6),
                    Inn = r.GetString(7),
                    Rating = r.GetInt32(8)
                }, id);

            if (partner != null)
                partner.TotalSalesVolume = GetPartnerTotalVolume(id);

            return partner;
        }

        public static void AddPartner(Partner partner)
        {
            ExecuteNonQuery(
                "INSERT INTO Partners (PartnerType, Name, Director, Email, Phone, Address, Inn, Rating) " +
                "VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8)",
                partner.PartnerType, partner.Name, partner.Director, partner.Email,
                partner.Phone, partner.Address, partner.Inn, partner.Rating);
        }

        public static void UpdatePartner(Partner partner)
        {
            ExecuteNonQuery(
                "UPDATE Partners SET PartnerType = @p1, Name = @p2, Director = @p3, Email = @p4, " +
                "Phone = @p5, Address = @p6, Inn = @p7, Rating = @p8 WHERE Id = @p9",
                partner.PartnerType, partner.Name, partner.Director, partner.Email,
                partner.Phone, partner.Address, partner.Inn, partner.Rating, partner.Id);
        }

        public static void DeletePartner(int id)
        {
            ExecuteNonQuery("DELETE FROM Partners WHERE Id = @p1", id);
        }

        public static List<string> GetPartnerTypes()
        {
            return QueryList(
                "SELECT DISTINCT PartnerType FROM Partners ORDER BY PartnerType",
                r => r.GetString(0));
        }

        #endregion

        #region Products

        public static List<Product> GetAllProducts()
        {
            return QueryList(
                "SELECT Id, ProductType, Name, Article, MinPrice FROM Products ORDER BY Name",
                r => new Product
                {
                    Id = r.GetInt32(0),
                    ProductType = r.GetString(1),
                    Name = r.GetString(2),
                    Article = r.GetString(3),
                    MinPrice = r.GetDecimal(4)
                });
        }

        public static Product GetProductByName(string name)
        {
            return QuerySingle(
                "SELECT Id, ProductType, Name, Article, MinPrice FROM Products WHERE Name = @p1",
                r => new Product
                {
                    Id = r.GetInt32(0),
                    ProductType = r.GetString(1),
                    Name = r.GetString(2),
                    Article = r.GetString(3),
                    MinPrice = r.GetDecimal(4)
                }, name);
        }

        #endregion

        #region ProductTypes & MaterialTypes

        public static ProductType GetProductTypeByName(string name)
        {
            return QuerySingle(
                "SELECT Id, TypeName, Coefficient FROM ProductTypes WHERE TypeName = @p1",
                r => new ProductType
                {
                    Id = r.GetInt32(0),
                    TypeName = r.GetString(1),
                    Coefficient = r.GetDecimal(2)
                }, name);
        }

        public static MaterialType GetMaterialTypeByName(string name)
        {
            return QuerySingle(
                "SELECT Id, TypeName, DefectPercent FROM MaterialTypes WHERE TypeName = @p1",
                r => new MaterialType
                {
                    Id = r.GetInt32(0),
                    TypeName = r.GetString(1),
                    DefectPercent = r.GetDecimal(2)
                }, name);
        }

        #endregion

        #region PartnerProducts (Sales)

        public static List<PartnerProduct> GetSalesHistoryByPartner(int partnerId)
        {
            return QueryList(
                @"SELECT pp.Id, pp.PartnerId, p.Name, pp.ProductId, pr.Name, pp.Quantity, pp.SaleDate 
          FROM PartnerProducts pp 
          JOIN Partners p ON pp.PartnerId = p.Id 
          JOIN Products pr ON pp.ProductId = pr.Id 
          WHERE pp.PartnerId = @p1 ORDER BY pp.SaleDate DESC",
                r => new PartnerProduct
                {
                    Id = r.GetInt32(0),
                    PartnerId = r.GetInt32(1),
                    PartnerName = r.GetString(2),
                    ProductId = r.GetInt32(3),
                    ProductName = r.GetString(4),
                    Quantity = r.GetInt32(5),
                    SaleDate = DateTime.Parse(r.GetString(6))
                }, partnerId);
        }

        public static void AddSale(PartnerProduct sale)
        {
            ExecuteNonQuery(
                "INSERT INTO PartnerProducts (PartnerId, ProductId, Quantity, SaleDate) VALUES (@p1, @p2, @p3, @p4)",
                sale.PartnerId, sale.ProductId, sale.Quantity, sale.SaleDate.ToString("yyyy-MM-dd"));
        }

        public static void DeleteSale(int saleId)
        {
            ExecuteNonQuery("DELETE FROM PartnerProducts WHERE Id = @p1", saleId);
        }

        public static PartnerProduct GetSaleById(int saleId)
        {
            return QuerySingle(
                @"SELECT pp.Id, pp.PartnerId, p.Name, pp.ProductId, pr.Name, pp.Quantity, pp.SaleDate 
          FROM PartnerProducts pp 
          JOIN Partners p ON pp.PartnerId = p.Id 
          JOIN Products pr ON pp.ProductId = pr.Id 
          WHERE pp.Id = @p1",
                r => new PartnerProduct
                {
                    Id = r.GetInt32(0),
                    PartnerId = r.GetInt32(1),
                    PartnerName = r.GetString(2),
                    ProductId = r.GetInt32(3),
                    ProductName = r.GetString(4),
                    Quantity = r.GetInt32(5),
                    SaleDate = DateTime.Parse(r.GetString(6))
                }, saleId);
        }

        #endregion

    }
}