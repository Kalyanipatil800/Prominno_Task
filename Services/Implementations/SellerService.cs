using ProminnoTask.Api.DTOs;
using ProminnoTask.Api.Helpers;
using ProminnoTask.Api.Models;
using ProminnoTask.Api.Repositories.Interfaces;
using ProminnoTask.Api.Services.Interfaces;
namespace ProminnoTask.Api.Services.Implementations;
public class SellerService(ISellerRepository repo) : ISellerService
{
    public async Task<SellerResponse> CreateAsync(CreateSellerRequest request)
    {
        if (await repo.EmailExistsAsync(request.Email.Trim())) throw new InvalidOperationException("Seller email already exists.");
        if (request.Skills is null || request.Skills.Count == 0) throw new ArgumentException("At least one skill is required.");
        var skills = await repo.GetSkillsAsync(request.Skills);
        if (skills.Count != request.Skills.Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count()) throw new ArgumentException("One or more skills are invalid.");
        var seller = new Seller
        {
            Name = request.Name.Trim(), Email = request.Email.Trim(), MobileNo = request.MobileNo.Trim(), Country = request.Country.Trim(),
            State = request.State.Trim(), PasswordHash = PasswordHelper.Hash(request.Password), Role = "Seller", Skills = skills
        };
        await repo.AddAsync(seller);
        return Map(seller);
    }
    public async Task<PagedResponse<SellerResponse>> GetPagedAsync(int page, int size)
    {
        var (items, total) = await repo.GetPagedAsync(page, size);
        var data = items.Select(Map).ToList();
        return new PagedResponse<SellerResponse>(data, page, size, total, (int)Math.Ceiling(total / (double)size));
    }
    private static SellerResponse Map(Seller x) => new(x.Id, x.Name, x.Email, x.MobileNo, x.Country, x.State, x.Skills.Select(s => s.Name).ToList(), x.Role, x.CreatedAt);
}
