using System;
using System.ComponentModel.DataAnnotations;

namespace AwesomeNetwork.ViewModels.Account
{
    public class UserEditViewModel
    {
        [Required]
        public string UserId { get; set; }

        [Required(ErrorMessage = "Имя обязательно для заполнения")]
        [Display(Name = "Имя")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна для заполнения")]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; }

        [Display(Name = "Отчество")]
        public string MiddleName { get; set; }

        [Required(ErrorMessage = "Дата рождения обязательна для заполнения")]
        [DataType(DataType.Date)]
        [Display(Name = "Дата рождения")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Email обязателен для заполнения")]
        [EmailAddress(ErrorMessage = "Введите корректный email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        public string UserName => Email;

        [Display(Name = "Ссылка на фото")]
        public string Image { get; set; }

        [Display(Name = "Статус")]
        [StringLength(100, ErrorMessage = "Статус не должен превышать 100 символов")]
        public string Status { get; set; }

        [Display(Name = "О себе")]
        [StringLength(500, ErrorMessage = "Информация о себе не должна превышать 500 символов")]
        public string About { get; set; }
    }
}