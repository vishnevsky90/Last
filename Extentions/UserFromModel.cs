using AwesomeNetwork.Models.Users;
using AwesomeNetwork.ViewModels.Account;

namespace AwesomeNetwork.Extensions
{
    public static class UserFromModel
    {
        public static User Convert(this User user, UserEditViewModel usereditvm)
        {
            user.AvatarUrl = usereditvm.Image;
            user.LastName = usereditvm.LastName;
            user.MiddleName = usereditvm.MiddleName;
            user.FirstName = usereditvm.FirstName;
            user.Email = usereditvm.Email;
            user.BirthDate = usereditvm.BirthDate;
            user.UserName = usereditvm.UserName; // Email
            user.Status = usereditvm.Status;
            user.About = usereditvm.About;
            user.NormalizedEmail = usereditvm.Email.ToUpper();
            user.NormalizedUserName = usereditvm.Email.ToUpper();

            return user;
        }
    }
}