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
    public class CardPuzzleRepository : Repository<CardPuzzle>, ICardPuzzleRepository
    {
        private ApplicationDbContext _db;

        public CardPuzzleRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(CardPuzzle obj)
        {
            var objFromDb = _db.CardPuzzles.FirstOrDefault(u => u.PuzzleId == obj.PuzzleId);
            if (objFromDb != null)
            {
                objFromDb.PuzzleCardId = obj.PuzzleCardId;
                objFromDb.PuzzleNumber = obj.PuzzleNumber;
                objFromDb.ShwFrtImg = obj.ShwFrtImg;
                objFromDb.ShwBckImg = obj.ShwBckImg;
                objFromDb.NameOrig = obj.NameOrig;
                objFromDb.NamePt = obj.NamePt;
                objFromDb.NameEn = obj.NameEn;
                if (obj.FrontImg != null)
                {
                    objFromDb.FrontImg = obj.FrontImg;
                }
                if (obj.BackImg != null)
                {
                    objFromDb.BackImg = obj.BackImg;
                }
                objFromDb.PuzzleDesc = obj.PuzzleDesc;
            }
        }
    }
}
