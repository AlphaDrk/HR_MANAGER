using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface IDepartementServices
    {
        Task<List<Departement>> GetDepartements();

        Task<Departement> GetDepartement(int id);

        Task<Departement> CreateDepartement(Departement departement);

        Task<bool> UpdateDepartement(int id, Departement departement);

        Task<bool> DeleteDepartement(int id);

    }
}
