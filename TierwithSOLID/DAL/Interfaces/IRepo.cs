using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Interfaces
{
    public interface IRepo<CLASS,ID>
    {
        List<CLASS> Get();
        CLASS Get(ID id);
        bool Create(CLASS obj);
        bool Update(CLASS obj);
        bool Delete(ID id);
        
    }
}
