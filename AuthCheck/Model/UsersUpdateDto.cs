namespace AuthCheck.Model
{
    public class UsersUpdateDto
    {

    }


    public class UserUpdateEmailDto
    {
        public Guid UserId { get; set; }
        public string NewEmail { get; set; }
    }

    public class UserUpdateUsernameDto
    {
        public Guid UserId { get; set; }
        public string NewUsername { get; set; }
    }

    public class UserChangePasswordDto
    {
        public Guid UserId { get; set; }
        public string OldPassword { get; set; } 
        public string NewPassword { get; set; }
    }

}
