using Postcards.DataAccess.Data;
using Postcards.DataAccess.Repository.IRepository;
using Postcards.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Postcards.DataAccess.Repository
{
    public class UserCollectionRepository : Repository<UserCollection>, IUserCollectionRepository
    {
        private ApplicationDbContext _db;

        public UserCollectionRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(UserCollection obj)
        {
            var objFromDb = _db.UserCollections.FirstOrDefault(u => u.ColId == obj.ColId);
            if (objFromDb != null)
            {
                objFromDb.UserCollectorId = obj.UserCollectorId;
                objFromDb.UserCardId = obj.UserCardId;
                objFromDb.UserChoosing = obj.UserChoosing;
                objFromDb.QtyOwned = obj.QtyOwned;
                objFromDb.TransactDate = obj.TransactDate;
                objFromDb.TransactType = obj.TransactType;
                objFromDb.TransactValue = obj.TransactValue;
                objFromDb.TransactPlace = obj.TransactPlace;
                objFromDb.UserCountryId = obj.UserCountryId;
                objFromDb.Description = obj.Description;
            }
        }
    }
}
