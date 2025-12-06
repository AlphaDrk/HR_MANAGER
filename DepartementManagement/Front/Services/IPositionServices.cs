using BlazorApp2.Models;

namespace BlazorApp2.Services
{
    public interface IPositionServices
    {
        Task<List<Position>> GetPositions();
        Task<Position> GetPosition(int id);
        Task<Position> CreatePosition(Position position);
        Task<bool> UpdatePosition(int id, Position position);
        Task<bool> DeletePosition(int id);
    }
}

