using LVS.Data;
using LVS.Models;
using Microsoft.EntityFrameworkCore;


namespace LVS.Services
{
    public class WarehouseAuditLog
    {
        private readonly WarehouseDbContext _context;

        public WarehouseAuditLog(WarehouseDbContext context)
        {
            _context = context;
        }


        public async Task<List<StockMovement>> GetAllAsync()
        {
            return await _context.StockMovements
                .Include(sm => sm.Article)
                .Include(sm => sm.StorageLocation)
                .ToListAsync();
        }


    }
}
