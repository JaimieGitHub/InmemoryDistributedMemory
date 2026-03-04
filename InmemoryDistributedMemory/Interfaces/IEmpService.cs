using InmemoryDistributedMemory.Entities;

namespace InmemoryDistributedMemory.Interfaces
{
    public interface IEmpService
    {
        Task<List<Employee>> GetEmpAsync();
    }
}
