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
    public class CardIdentRepository : Repository<CardIdent>, ICardIdentRepository
    {
        private ApplicationDbContext _db;

        public CardIdentRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(CardIdent obj)
        {
            _db.CardIdents.Update(obj);
        }
    }
}
