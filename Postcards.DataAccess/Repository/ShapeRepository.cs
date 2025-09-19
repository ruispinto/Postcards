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
    public class ShapeRepository : Repository<Shape>, IShapeRepository
    {
        private ApplicationDbContext _db;

        public ShapeRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Shape obj)
        {
            _db.Shapes.Update(obj);
        }
    }
}
