using SeedingDataProj.Model;

namespace SeedingDataProj.Data;

public static class ProductDataStore
{
    public static List<Product> ProductList = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop", Price= 300000  },
        new Product { Id = 2, Name = "Smartphone", Price= 100000  },
        new Product { Id = 3, Name = "Tablet", Price= 50000  },
    };

}