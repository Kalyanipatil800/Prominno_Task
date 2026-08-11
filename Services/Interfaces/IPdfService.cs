using ProminnoTask.Api.Models;
namespace ProminnoTask.Api.Services.Interfaces;
public interface IPdfService { byte[] GenerateProductPdf(Product product); }
