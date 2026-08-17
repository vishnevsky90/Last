using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AwesomeNetwork.Models.Users;

namespace AwesomeNetwork.Models
{
    public class GenerateUsers
    {
        private static readonly Random random = new Random();

        private static readonly string[] FirstNames = new string[]
        {
            "Александр", "Сергей", "Дмитрий", "Андрей", "Алексей",
            "Максим", "Иван", "Евгений", "Владимир", "Михаил",
            "Николай", "Павел", "Артём", "Роман", "Олег",
            "Екатерина", "Ольга", "Мария", "Анна", "Елена",
            "Наталья", "Ирина", "Светлана", "Татьяна", "Юлия"
        };

        private static readonly string[] LastNames = new string[]
        {
            "Иванов", "Петров", "Сидоров", "Кузнецов", "Смирнов",
            "Попов", "Васильев", "Соколов", "Михайлов", "Новиков",
            "Фёдоров", "Морозов", "Волков", "Алексеев", "Лебедев",
            "Семёнов", "Егоров", "Павлов", "Козлов", "Степанов",
            "Николаев", "Орлов", "Андреев", "Макаров", "Никитин"
        };

        private static readonly string[] MiddleNames = new string[]
        {
            "Александрович", "Сергеевич", "Дмитриевич", "Андреевич", "Алексеевич",
            "Максимович", "Иванович", "Евгеньевич", "Владимирович", "Михайлович",
            "Николаевич", "Павлович", "Артёмович", "Романович", "Олегович"
        };

        private static readonly string[] Statuses = new string[]
        {
            "Всё будет хорошо!", "Живу и радуюсь!", "Мечтаю о лете",
            "Работаю над собой", "Счастье есть!", "Лучшее ещё впереди",
            "Будь собой!", "Улыбайся!", "Добро пожаловать в мою жизнь"
        };

        private static readonly string[] Abouts = new string[]
        {
            "Люблю путешествовать и познавать новое",
            "Программист, музыкант, просто хороший человек",
            "Живу в Москве, работаю в IT",
            "Люблю кофе, книги и тишину",
            "Оптимист по жизни",
            "В поисках приключений",
            "Люблю свою работу и свою жизнь"
        };

        public List<User> Populate(int count)
        {
            var users = new List<User>();

            for (int i = 0; i < count; i++)
            {
                var firstName = FirstNames[random.Next(FirstNames.Length)];
                var lastName = LastNames[random.Next(LastNames.Length)];
                var middleName = MiddleNames[random.Next(MiddleNames.Length)];
                var status = Statuses[random.Next(Statuses.Length)];
                var about = Abouts[random.Next(Abouts.Length)];

                var birthDate = GetRandomBirthDate();

                var user = new User
                {
                    FirstName = firstName,
                    LastName = lastName,
                    MiddleName = middleName,
                    BirthDate = birthDate,
                    Email = $"test{random.Next(1000, 9999)}@test.com",
                    UserName = $"user{random.Next(1000, 9999)}",
                    AvatarUrl = "https://thispersondoesnotexist.com",
                    Status = status,
                    About = about
                };

                users.Add(user);
            }

            return users;
        }

        private DateTime GetRandomBirthDate()
        {
            var start = new DateTime(1950, 1, 1);
            var end = new DateTime(2008, 12, 31);
            var range = (end - start).Days;

            return start.AddDays(random.Next(range));
        }
    }
}