using CQRS_Lib.CQRS.Quaries;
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
    public class GetItemsListHandeler : IRequestHandler<GatAllItemsQuery, List<Item>>
    {
        public GetItemsListHandeler(AppDbContext db)
        {
            _db = db;
        }
        private AppDbContext _db;
        public async Task<List<Item>> Handle(GatAllItemsQuery request, CancellationToken cancellationToken)
        {
           return await Task.FromResult(_db.Items.ToList());
        }
    }
}
