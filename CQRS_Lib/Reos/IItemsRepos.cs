using CQRS_Lib.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_Lib.Reos
{
    public interface IItemsRepos
    {
        public List<Item> GetItems();
         public Item GetItemById(int id);
         public int InsertItem(Item item);
         public int UpdateItem(Item item);
         public int DeleteItem(int id);
    }
}
