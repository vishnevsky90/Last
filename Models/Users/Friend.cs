using System.ComponentModel.DataAnnotations.Schema;

namespace AwesomeNetwork.Models.Users
{
    public class Friend
    {
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public string UserId { get; set; }
        public virtual User User { get; set; }

        [ForeignKey(nameof(CurrentFriend))]
        public string CurrentFriendId { get; set; }
        public virtual User CurrentFriend { get; set; }
    }
}