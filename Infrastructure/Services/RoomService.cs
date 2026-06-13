using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Entity;
using Domain.Enums;

namespace Infrastructure.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoomService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private async Task<RoomDto> MapToDtoAsync(Room room)
        {
            var currentBooking = await _unitOfWork.Rooms
                .GetCurrentBookingByRoomIdAsync(room.Id);

            var invoiceId = currentBooking?.Invoices?.FirstOrDefault()?.Id;

            return new RoomDto
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                Price = room.Price,
                Capacity = room.Capacity,
                Status = room.Status,
                RoomType = room.RoomType,
                RoomImage = room.RoomImage,
                CurrentBookingId = currentBooking?.Id,
                CurrentBookingStatus = currentBooking?.Status,
                LastCustomerName = currentBooking?.Customer?.FullName,
                LastCheckoutDate = currentBooking?.CheckoutDate,
                LastBookingId = currentBooking?.Id,
                LastInvoiceId = invoiceId
            };
        }

        public async Task<List<RoomDto>> GetAllAsync()
        {
            var rooms = await _unitOfWork.Rooms.GetAllAsync();
            var result = new List<RoomDto>();

            foreach (var room in rooms)
            {
                result.Add(await MapToDtoAsync(room));
            }

            return result;
        }

        public async Task<RoomDto?> GetByIdAsync(int id)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(id);
            if (room == null) return null;

            return await MapToDtoAsync(room);
        }

        public async Task AddAsync(RoomDto dto)
        {
            var room = new Room
            {
                RoomNumber = dto.RoomNumber,
                Price = dto.Price,
                Capacity = dto.Capacity,
                Status = RoomStatus.Available,
                RoomType = dto.RoomType,
                RoomImage = dto.RoomImage,
                IsDeleted = false
            };

            await _unitOfWork.Rooms.AddAsync(room);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(RoomDto dto)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(dto.Id);
            if (room == null) return;

            room.RoomNumber = dto.RoomNumber;
            room.Price = dto.Price;
            room.Capacity = dto.Capacity;
            room.Status = dto.Status;
            room.RoomType = dto.RoomType;
            room.RoomImage = dto.RoomImage;

            _unitOfWork.Rooms.Update(room);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<RoomDto>> AdvancedSearchAsync(RoomSearchDto dto)
        {
            var rooms = await _unitOfWork.Rooms.AdvancedSearchAsync(dto);
            var result = new List<RoomDto>();

            foreach (var room in rooms)
            {
                result.Add(await MapToDtoAsync(room));
            }

            return result;
        }

        public async Task SoftDeleteAsync(int id)
        {
            await _unitOfWork.Rooms.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task HardDeleteAsync(int id)
        {
            await _unitOfWork.Rooms.HardDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<RoomDto>> GetDeletedRoomsAsync(RoomSearchDto dto)
        {
            var rooms = await _unitOfWork.Rooms.GetDeletedRoomsAsync(dto);

            return rooms.Select(r => new RoomDto
            {
                Id = r.Id,
                RoomNumber = r.RoomNumber,
                Price = r.Price,
                Capacity = r.Capacity,
                Status = r.Status,
                RoomType = r.RoomType,
                RoomImage = r.RoomImage
            }).ToList();
        }

        public async Task RestoreAsync(int id)
        {
            await _unitOfWork.Rooms.RestoreAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int id, string newStatus)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(id);
            if (room == null) return;

            if (!Enum.TryParse<RoomStatus>(newStatus, true, out var status))
                throw new Exception("Trạng thái phòng không hợp lệ");

            room.Status = status;
            _unitOfWork.Rooms.Update(room);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
