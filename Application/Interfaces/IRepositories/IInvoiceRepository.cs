using Application.DTOs;
using Domain.Entity;

namespace Application.Interfaces.IRepositories
{
    public interface IInvoiceRepository : IGenericRepository<Invoice>
    {
        Task<List<Invoice>> AdvancedSearchAsync(InvoiceSearchDto dto);
        Task<Invoice?> GetByBookingIdAsync(int bookingId);
        Task<List<Invoice>> GetInvoicesByBookingIdAsync(int bookingId);
        Task<decimal> GetTotalSpentByCustomerIdAsync(int customerId);
    }
}