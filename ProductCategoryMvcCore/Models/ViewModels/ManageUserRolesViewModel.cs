namespace ProductCategoryMvcCore.ViewModels
{
    public class ManageUserRolesViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; } // Display name for the user
        public string UserEmail { get; set; } // The user's email, for display

        // This list will contain all possible roles, with a flag indicating if the user has it
        public List<RoleSelection> Roles { get; set; } = new List<RoleSelection>();
    }
}
