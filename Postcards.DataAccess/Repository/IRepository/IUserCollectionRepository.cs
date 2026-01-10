using Postcards.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postcards.DataAccess.Repository.IRepository
{
    public interface IUserCollectionRepository : IRepository<UserCollection>
    {
        void Update(UserCollection obj);
    }
}
