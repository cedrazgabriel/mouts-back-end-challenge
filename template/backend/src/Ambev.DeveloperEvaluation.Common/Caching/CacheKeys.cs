namespace Ambev.DeveloperEvaluation.Common.Caching;

public static class CacheKeys
{
    public const string ProductsList = "products:list";
    public const string SalesList = "sales:list";

    public static string ProductById(Guid id) => $"products:{id}";

    public static string SaleById(Guid id) => $"sales:{id}";
}
