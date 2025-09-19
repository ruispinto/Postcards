using Postcards.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Postcards.DataAccess.Repository.IRepository
{
    public interface ICardIdentRepository : IRepository<CardIdent>
    {
        void Update(CardIdent obj);
    }
}
