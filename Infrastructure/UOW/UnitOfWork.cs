using Application.Interfaces.IRepositories;
using Infrastructure.Data;


namespace Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;


        private IRoomRepository _rooms;
        private IStaffRepository _staffs;
        private ICustomerRepository _customers;
        private IInvoiceRepository _invoices;
        private IBookingRepository _bookings;
        private IUserRepository _users;
        private IBookingServiceRepository _bookingsServices;
        private IPaymentRepository _payments;
        private IServiceRepository _services;
        private IPasswordResetTokenRepository _passwordResetTokens;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IRoomRepository Rooms => _rooms ??= new RoomRepository(_context);
        public IStaffRepository Staffs => _staffs ??= new StaffRepository(_context);
        public ICustomerRepository Customers => _customers ??= new CustomerRepository(_context);
        public IInvoiceRepository Invoices => _invoices ??= new InvoiceRepository(_context);
        public IBookingRepository Bookings => _bookings ??= new BookingRepository(_context);
        public IUserRepository Users => _users ??= new UserRepository(_context);
        public IBookingServiceRepository BookingsServices => _bookingsServices ??= new BookingServiceRepository(_context);
        public IPaymentRepository Payments => _payments ??= new PaymentRepository(_context);
        public IServiceRepository Services => _services ??= new ServiceRepository(_context);
        public IPasswordResetTokenRepository PasswordResetTokens => _passwordResetTokens ??= new PasswordResetTokenRepository(_context);
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}