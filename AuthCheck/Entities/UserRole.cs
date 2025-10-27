using System.Reflection.Metadata.Ecma335;

namespace AuthCheck.Entities
{
    public class UserRole
    {

        public int RoleId { get; set; }

        public Guid UserId { get; set; }

        public User User { get; set; }
        public Role Role { get; set; }
    }

}
