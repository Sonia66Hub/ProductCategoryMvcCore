namespace ProductCategoryMvcCore.ViewModels
{
    public class UserRolesViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; } // Often, email is used as username
        public string Email { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }
}
