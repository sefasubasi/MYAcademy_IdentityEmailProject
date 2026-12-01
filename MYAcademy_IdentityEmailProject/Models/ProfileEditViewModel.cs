namespace MYAcademy_IdentityEmailProject.Models
{
    public class ProfileEditViewModel
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Description { get; set; }

        public IFormFile? ProfileImage { get; set; }
    }
}