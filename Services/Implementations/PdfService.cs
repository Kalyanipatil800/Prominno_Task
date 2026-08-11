using ProminnoTask.Api.Models;
using ProminnoTask.Api.Services.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
namespace ProminnoTask.Api.Services.Implementations;
public class PdfService : IPdfService
{
    public byte[] GenerateProductPdf(Product product)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Header().Text("Product Details").FontSize(22).Bold();
                page.Content().Column(col =>
                {
                    col.Spacing(10);
                    col.Item().Text($"Product Name: {product.ProductName}").FontSize(16).Bold();
                    col.Item().Text($"Description: {product.ProductDescription}");
                    col.Item().Text("Brands").FontSize(15).Bold();
                    foreach (var b in product.Brands)
                    {
                        col.Item().Border(1).Padding(8).Column(x =>
                        {
                            x.Item().Text($"Brand: {b.BrandName}").Bold();
                            x.Item().Text($"Detail: {b.Detail}");
                            x.Item().Text($"Price: {b.Price:0.00}");
                            if (!string.IsNullOrWhiteSpace(b.Image))
                            {
                                x.Item().Text($"Image: {b.Image}");
                            }
                        });
                    }
                    col.Item().AlignRight().Text($"Total Price: {product.Brands.Sum(x => x.Price):0.00}").FontSize(16).Bold();
                });
                page.Footer().AlignCenter().Text("Prominno Technical Assessment");
            });
        }).GeneratePdf();
    }
}
