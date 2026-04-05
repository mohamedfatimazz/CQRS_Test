using Azure.Core;
using CQRS_Lib.Data.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_Lib.CQRS.Quaries
{
    public record GatAllItemsQuery:IRequest<List<Item>>;
  
}
