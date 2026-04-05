using CQRS_Lib.CQRS.Commands;
using CQRS_Lib.Data;
using CQRS_Lib.Data.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_Lib.CQRS.Handelers
{
    public class InsertItemHandler : IRequestHandler<InsertItemCommand, Item>
    {
        public InsertItemHandler(AppDbContext db)
        {
            _db = db;
        }
        private AppDbContext _db;
        public async Task<Item> Handle(InsertItemCommand request, CancellationToken cancellationToken)
        {
            _db.Items.AddAsync(request.item);
            _db.SaveChanges();
            return await Task.FromResult(request.item);
        }
    }
}
