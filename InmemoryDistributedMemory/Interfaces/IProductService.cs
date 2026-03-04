using InmemoryDistributedMemory.Entities;

namespace InmemoryDistributedMemory.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetProductAsync();
    }

    public interface IEmpService
    {
        Task<List<Employee>> GetEmpAsync();
    }
}
