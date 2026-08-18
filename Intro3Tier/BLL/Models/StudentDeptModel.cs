using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Models
{
    public class StudentDeptModel : StudentModel
    {
        public string DeptName { get; set; }
    }
}
