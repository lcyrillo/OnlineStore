namespace OnlineStore.Application.Interfaces;

public interface ISaleService
{
    Task<(bool Success, string Message)> ProcessSaleAsync(Guid productId, int quantity);
}