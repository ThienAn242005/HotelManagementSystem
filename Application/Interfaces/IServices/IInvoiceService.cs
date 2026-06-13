using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IServices
{
    public interface IInvoiceService
    {
        Task<List<InvoiceDto>> GetAllAsync();
        Task<InvoiceDto?> GetByIdAsync(int id);
        Task AddAsync(InvoiceDto dto);
        Task Update(InvoiceDto dto);
        Task MarkAsPaidAsync(int invoiceId);
        Task<int> CreateInvoiceFromBookingAsync(int bookingId);
        Task<List<InvoiceDto>> AdvancedSearchAsync(InvoiceSearchDto dto);
        Task SoftDeleteAsync(int id);
        Task HardDeleteAsync(int id);
        Task AddBookingServiceToInvoiceAsync(BookingServiceDto dto);
        Task<List<InvoiceDto>> GetInvoicesByBookingIdAsync(int bookingId);


    }
}
