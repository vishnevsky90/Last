using System.Collections.Generic;
using AwesomeNetwork.Models.Users;

namespace AwesomeNetwork.ViewModels.Account
{
    public class SearchViewModel
    {
        public List<UserWithFriendExt> UserList { get; set; }
        public string SearchQuery { get; set; }

        public SearchViewModel()
        {
            UserList = new List<UserWithFriendExt>();
        }
    }
}