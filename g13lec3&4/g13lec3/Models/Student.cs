using System.ComponentModel.DataAnnotations;

namespace g13lec3.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Display(Name = "اسم الطالب")]
        [Required(ErrorMessage = "يجب ادخال اسم الطالب")]
        [MinLength(3, ErrorMessage ="يجب ان يكون اكثر من 3 احرف")]
        public string Name { get; set; } = null!;

        [Range(18,100)]
        public int Age { get; set; }
    }
}
