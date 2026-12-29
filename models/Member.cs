using System.ComponentModel.DataAnnotations;

namespace Constantinescu_Daniela_Lab2.models
{
    public class Member
    {
        public int ID { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Adress { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }

        [Display(Name = "Full Name")]
        public string? FullName => FirstName + " " + LastName;

        public ICollection<Borrowing>? Borrowings { get; set; }
    }
}