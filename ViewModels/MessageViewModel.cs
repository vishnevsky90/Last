using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AwesomeNetwork.ViewModels
{
    public class MessageViewModel
    {
        [Required(ErrorMessage = "Текст сообщения не может быть пустым")]
        [Display(Name = "Сообщение")]
        [StringLength(1000, ErrorMessage = "Сообщение не должно превышать 1000 символов")]
        public string Text { get; set; }
    }
}