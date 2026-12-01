
using DAL;
using Entities;
using System.Collections;

namespace BL
{
    public class SubjectBL
    {
        public SubjectBL()
        {
        }

        public  List<Subject>  GetSubjects()
        {
            //קריאה לפונקציה ב- DAL
            return new  SubjectsDAL().GetAll();
        }
    }
}