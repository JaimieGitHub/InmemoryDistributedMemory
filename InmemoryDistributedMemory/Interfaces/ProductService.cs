using InmemoryDistributedMemory.Entities;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;


namespace InmemoryDistributedMemory.Interfaces
{
    public class ProductService : IProductService
    {
        private readonly IMemoryCache _memoryCache;
        //private readonly IProductService _productService;

        public ProductService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
            //_productService = productService;
        }

        public async Task<List<Product>> GetProductAsync()
        {
            return await _memoryCache.GetOrCreateAsync("product", async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                entry.SlidingExpiration = TimeSpan.FromMinutes(2);
                await Task.Delay(1000); // simulate DB call
                return new List<Product>
                {
                     new Product(1,"Laptop"),
                     new Product(2,"Mobile"),
                     new Product(3,"Keyboard")
                };
            });

        }
    }

    public class EmployeeService : IEmpService
    {
        private readonly IDistributedCache _distributedCache;
        //private readonly IProductService _productService;

        public EmployeeService(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }

        public async Task<List<Employee>> GetEmpAsync()
        {
            var cachedData = await _distributedCache.GetStringAsync("employee");
            if (cachedData != null)
            {
                return JsonSerializer.Deserialize<List<Employee>>(cachedData);
            }
            else
            {
                await Task.Delay(1000); // simulate DB call
                var employees = new List<Employee>
                {
                    new Employee(1,"John"),
                    new Employee(2,"Jane"),
                    new Employee(3,"Doe")
                };
                var serializedData = JsonSerializer.Serialize(employees);
                await _distributedCache.SetStringAsync("employee", serializedData, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                    SlidingExpiration = TimeSpan.FromMinutes(2)
                });
                return employees;
            }
        }
    }
}
