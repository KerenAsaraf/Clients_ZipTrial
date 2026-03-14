using System.ComponentModel.DataAnnotations;

namespace Clients.Model
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [MinLength(2, ErrorMessage = "First name must be at least 2 characters long")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "First name must contain only English letters")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [MinLength(2, ErrorMessage = "Last name must be at least 2 characters long")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Last name must contain only English letters")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Birth year is required")]
        [Range(1000, 9999, ErrorMessage = "Birth Year must be a 4-digit number")]
        [ValidBirthYear]
        public int BirthYear { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        public int Age => DateTime.Now.Year - BirthYear;

        public City? City { get; set; } = new City();
        public Client() { }


        public Client(int id, string firstName, string lastName, int birthYear, string email)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            BirthYear = birthYear;
            Email = email;
        }

        public Client(int id, string firstName, string lastName, int birthYear,string email, City city)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            BirthYear = birthYear;
            Email = email;
            City = city;
        }
    }
}
