using Application.DTOs;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IServices
{
    public interface IPaymentService
    {
        Task<List<PaymentDto>> GetAllAsync();
        Task AddAsync(PaymentDto dto);
        Task<string> CreateVnPayPaymentUrl(int invoiceId, string ipAddress);

        Task<bool> ProcessVnPayReturn(Dictionary<string, string> vnpayData);

        Task<List<PaymentDto>> GetPaymentsByInvoiceIdAsync(int invoiceId);
    }
}
