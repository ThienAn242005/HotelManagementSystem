using Application.Interfaces.IRepositories;

public interface IUnitOfWork : IDisposable
{
    IRoomRepository Rooms { get; }
    IStaffRepository Staffs { get; }
    ICustomerRepository Customers { get; }
    IInvoiceRepository Invoices { get; }
    IBookingRepository Bookings { get; }
    IUserRepository Users { get; }
    IBookingServiceRepository BookingsServices { get; }
    IPaymentRepository Payments { get; }
    IServiceRepository Services { get; }
    IPasswordResetTokenRepository PasswordResetTokens { get; }

    Task<int> SaveChangesAsync();
}