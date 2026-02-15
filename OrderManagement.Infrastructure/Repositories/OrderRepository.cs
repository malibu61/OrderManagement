using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders.ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _context.Orders.FindAsync(id);
        }

        public async Task<Order> AddAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order?> UpdateAsync(Guid id, Order order)
        {
            var existing = await _context.Orders.FindAsync(id);
            if (existing is null)
                return null;

            existing.CustomerName = order.CustomerName;
            existing.Phone = order.Phone;
            existing.Quantity = order.Quantity;
            existing.Address = order.Address;
            existing.PaymentMethod = order.PaymentMethod;
            existing.PaymentPrice = order.PaymentPrice;
            existing.Description = order.Description;
            existing.ImageUrl = order.ImageUrl;
            existing.Checked = order.Checked;
            existing.Approved = order.Approved;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order is null)
                return false;

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
