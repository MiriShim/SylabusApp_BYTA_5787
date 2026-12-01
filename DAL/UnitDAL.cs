using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class UnitDAL
    {
        public void AddUnit(Unit u)
        {
            using SylabusContext ctx = new();
            ctx.Units.Add(u);
            ctx.SaveChanges();
        }

        public List<Unit> GetAllUnits()
        {
            try
            {
                using SylabusContext ctx = new();

                List<Unit> l = ctx.Units
                    .Include(s => s.Subject)
                   // .Where(u => u.SubjectId == subjecttId)
                    .ToList();

                return l;

            }
            catch (InvalidDataException ie)
            {
                Console.WriteLine($"Error: נתוני לא חוקיים {ie.Message} {ie.Data.Count}::");
                return null;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
                return null;
            }

        }
    }
     
}
