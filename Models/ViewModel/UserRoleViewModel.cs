namespace DACS.Models.ViewModel
{
    public class UserRoleViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string CurrentRole { get; set; }
        public List<string> AllRoles { get; set; } = new List<string>();
    }
}
