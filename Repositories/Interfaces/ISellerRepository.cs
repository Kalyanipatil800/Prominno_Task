using ProminnoTask.Api.Models;
namespace ProminnoTask.Api.Repositories.Interfaces;
public interface ISellerRepository
{
    Task<bool> EmailExistsAsync(string email);
    Task<List<Skill>> GetSkillsAsync(IEnumerable<string> names);
    Task<Seller> AddAsync(Seller seller);
    Task<(List<Seller> Items, int Total)> GetPagedAsync(int page, int size);
}
