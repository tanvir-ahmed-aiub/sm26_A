using System.ComponentModel.DataAnnotations;

namespace FormSubmission.Validations
{
    public class ValidateDob : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            //unboxing
            if (value == null) {
                var dob = (DateTime) value;
                if ((DateTime.Now.Year - dob.Year) >= 18) { 
                    return true;
                }
            } 
            return false;
            
        }
    }
}
