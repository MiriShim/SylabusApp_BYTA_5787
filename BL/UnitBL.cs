using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BL
{
    public  class UnitBL
    {
        public List<Unit> GetUnits()
        {
            return new UnitDAL().GetAllUnits();    

        }
    }
}
