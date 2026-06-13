using Domain.Entity;

namespace Application.Interfaces.IRepositories
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<List<Payment>> GetByInvoiceIdAsync(int invoiceId);
        Task<Payment?> GetByTransactionByIdAsync(string transactionId);
    }
}