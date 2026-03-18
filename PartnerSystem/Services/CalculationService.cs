using PartnerSystem.Entities;
using PartnerSystem.Services;

namespace PartnerSystem.Services
{
    public static class CalculationService
    {
        public static int CalculateMaterialQuantity(int productTypeId, int materialTypeId,
            int productQuantity, double param1, double param2)
        {
            if (productTypeId <= 0 || materialTypeId <= 0 || productQuantity <= 0 || param1 <= 0 || param2 <= 0)
                return -1;

            var productType = DatabaseHelper.QuerySingle<ProductType>(
                "SELECT Id, TypeName, Coefficient FROM ProductTypes WHERE Id = @p1",
                r => new ProductType { Id = r.GetInt32(0), TypeName = r.GetString(1), Coefficient = r.GetDecimal(2) },
                productTypeId);

            var materialType = DatabaseHelper.QuerySingle<MaterialType>(
                "SELECT Id, TypeName, DefectPercent FROM MaterialTypes WHERE Id = @p1",
                r => new MaterialType { Id = r.GetInt32(0), TypeName = r.GetString(1), DefectPercent = r.GetDecimal(2) },
                materialTypeId);

            if (productType == null || materialType == null)
                return -1;

            double materialPerUnit = param1 * param2 * (double)productType.Coefficient;

            double totalWithoutDefect = materialPerUnit * productQuantity;

            double defectCoefficient = 1 - (double)materialType.DefectPercent / 100;
            if (defectCoefficient <= 0) return -1; 

            double totalWithDefect = totalWithoutDefect / defectCoefficient;

            return (int)Math.Ceiling(totalWithDefect);
        }
    }
}