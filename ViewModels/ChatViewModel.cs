using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AwesomeNetwork.Models.Users;

namespace AwesomeNetwork.ViewModels
{
    public class ChatViewModel
    {
        public User You { get; set; }

        public User ToWhom { get; set; }

        public List<Message> History { get; set; }

        public MessageViewModel NewMessage { get; set; }

        public ChatViewModel()
        {
            NewMessage = new MessageViewModel();
            History = new List<Message>();
        }
    }
}