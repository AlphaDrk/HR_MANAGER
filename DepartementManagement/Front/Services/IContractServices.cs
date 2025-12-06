using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface IContractServices
    {
        Task<List<Contract>> GetContracts();
        Task<Contract> GetContract(int id);
        Task<Contract> CreateContract(Contract c);
        Task<bool> UpdateContract(int id, Contract c);
        Task<bool> DeleteContract(int id);
        Task<bool> SendContractByEmail(int contractId);
    }
}
