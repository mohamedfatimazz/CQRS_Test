using CQRS_Lib.Data;
using CQRS_Lib.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS_Lib.Reos.ReosClass
{
    public class ItemRepos : IItemsRepos
    {
        public ItemRepos(AppDbContext db)
        {
           _db= db;
        }
        private AppDbContext _db;
        public Item GetItemById(int id)
        {
           var item= _db.Items.Where(x=>x.Id==id).FirstOrDefault();
            return item??new();
        }

        public List<Item> GetItems()
        {
            return _db.Items.ToList();
        }
        public int InsertItem(Item item)
        {
            try
            {
                _db.Items.Add(item);
                return _db.SaveChanges();
            }
            catch (Exception)
            {

                return 0;
            }
            
        }
        public int UpdateItem(Item item)
        {
            try
            {
                _db.Attach(item);
                _db.Entry(item).State =EntityState.Modified;
                return 1;
            }
            catch (Exception)
            {

                return 0;
            }

        }
        public int DeleteItem(int id)
        {
            try
            {
                var item = _db.Items.Where(x => x.Id == id).FirstOrDefault();
                if (item != null)
                {
                    _db.Items.Remove(item);
                    return _db.SaveChanges();
                }
                return 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

     

      
    }
}
