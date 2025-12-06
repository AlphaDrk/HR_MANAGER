using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface IAnalyticsServices
    {
        Task<Analytics> GetDashboard();
    }
}

