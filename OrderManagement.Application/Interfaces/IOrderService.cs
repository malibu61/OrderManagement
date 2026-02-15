using OrderManagement.Application.DTOs.OrdersDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.Application.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderResponseDto>> GetAllAsync();
        Task<OrderResponseDto?> GetByIdAsync(Guid id);
        Task<OrderResponseDto> CreateAsync(CreateOrderDto dt);
        Task<OrderResponseDto?> UpdateAsync(Guid id, UpdateOrderDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
