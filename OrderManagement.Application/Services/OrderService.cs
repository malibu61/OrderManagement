using OrderManagement.Application.DTOs.OrdersDto;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<List<OrderResponseDto>> GetAllAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            return orders.Select(MapToResponseDto).ToList();
        }

        public async Task<OrderResponseDto?> GetByIdAsync(Guid id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            return order is null ? null : MapToResponseDto(order);
        }

        public async Task<OrderResponseDto> CreateAsync(CreateOrderDto dt)
        {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerName = dt.CustomerName,
                Phone = dt.Phone,
                Quantity = dt.Quantity,
                Address = dt.Address,
                PaymentMethod = dt.PaymentMethod,
                PaymentPrice = dt.PaymentPrice,
                Description = dt.Description,
                ImageUrl = dt.ImageUrl,
                Checked = dt.Checked,
                Approved = dt.Approved,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _orderRepository.AddAsync(order);
            return MapToResponseDto(created);
        }

        public async Task<OrderResponseDto?> UpdateAsync(Guid id, UpdateOrderDto dto)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order is null)
                return null;

            order.CustomerName = dto.CustomerName;
            order.Phone = dto.Phone;
            order.Quantity = dto.Quantity;
            order.Address = dto.Address;
            order.PaymentMethod = dto.PaymentMethod;
            order.PaymentPrice = dto.PaymentPrice;
            order.Description = dto.Description;
            order.ImageUrl = dto.ImageUrl;
            order.Checked = dto.Checked;
            order.Approved = dto.Approved;

            var updated = await _orderRepository.UpdateAsync(id, order);
            return updated is null ? null : MapToResponseDto(updated);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _orderRepository.DeleteAsync(id);
        }

        private static OrderResponseDto MapToResponseDto(Order order)
        {
            return new OrderResponseDto
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                Phone = order.Phone,
                Quantity = order.Quantity,
                Address = order.Address,
                PaymentMethod = order.PaymentMethod,
                PaymentPrice = order.PaymentPrice,
                Description = order.Description,
                ImageUrl = order.ImageUrl,
                Checked = order.Checked,
                Approved = order.Approved,
                CreatedAt = order.CreatedAt
            };
        }
    }
}
