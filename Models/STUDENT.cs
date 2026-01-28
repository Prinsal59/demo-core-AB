using System.ComponentModel.DataAnnotations;

namespace demo_core_AB.Models
{
    public class STUDENT
    {
        [Key]
        public int STUDENT_ID { get; set; }

        [Required(ErrorMessage = "name required")]
        public string STUDENT_NAME { get; set; }

        [Required]
        public string STUDENT_BRANCH { get; set; }
    }
}
