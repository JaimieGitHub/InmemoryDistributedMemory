using InmemoryDistributedMemory.Entities;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace InmemoryDistributedMemory.Interfaces
{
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
