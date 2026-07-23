using OnlineStore.Application.Interfaces;
using OnlineStore.Domain.Entities;

namespace OnlineStore.Application.Services;

public class SaleService(IProductRepository productRepository) : ISaleService
{
    public async Task<(bool Success, string Message)> ProcessSaleAsync(Guid productId, int quantity)
    {
        var product = await productRepository.GetByIdAsync(productId);
        if (product == null) 
            return (false, "Product not found.");

        if (product.StockQuantity < quantity) 
            return (false, "Insufficient inventory.");

        // Deduct inventory
        product.StockQuantity -= quantity;
        await productRepository.UpdateAsync(product);

        // Here you can persist the Sale record as needed
        return (true, "Sale completed successfully.");
    }
}