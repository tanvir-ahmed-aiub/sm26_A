namespace APIwithMapping.Models
{
    public class DepartmentStudentModel: DepartmentModel
    {
        public List<StudentModel> Students { get; set; }
    }
}
