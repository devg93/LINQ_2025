using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UserAggregateExample
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string City { get; set; }
        public decimal Salary { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsActive { get; set; }

        public override string ToString() => $"{FirstName} {LastName} ({Age} წლის)";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // User-ების ლისტის შექმნა
            var users = new List<User>
            {
                new User { Id = 1, FirstName = "გიორგი", LastName = "ყურაშვილი", Age = 25, City = "თბილისი", Salary = 1500m, RegistrationDate = new DateTime(2020, 1, 15), IsActive = true },
                new User { Id = 2, FirstName = "ანა", LastName = "გოგაძე", Age = 30, City = "ბათუმი", Salary = 2000m, RegistrationDate = new DateTime(2019, 5, 20), IsActive = true },
                new User { Id = 3, FirstName = "დავით", LastName = "იმნაძე", Age = 22, City = "თბილისი", Salary = 1200m, RegistrationDate = new DateTime(2021, 3, 10), IsActive = false },
                new User { Id = 4, FirstName = "მარიამ", LastName = "ჯანაშია", Age = 28, City = "ქუთაისი", Salary = 1800m, RegistrationDate = new DateTime(2018, 8, 5), IsActive = true },
                new User { Id = 5, FirstName = "ნიკა", LastName = "ხუციშვილი", Age = 35, City = "თბილისი", Salary = 2500m, RegistrationDate = new DateTime(2017, 12, 1), IsActive = true }
            };

            Console.WriteLine("ყველა მომხმარებელი:");
            users.ForEach(u => Console.WriteLine($"- {u}"));
            Console.WriteLine();

            // 1. საშუალო ასაკის გამოთვლა
            double averageAge = users.Aggregate(
                0.0,
                (acc, user) => acc + user.Age,
                acc => acc / users.Count
            );
            Console.WriteLine($"1. საშუალო ასაკი: {averageAge:F1} წელი");

            // 2. მთლიანი ხელფასის ფონდი
            decimal totalSalary = users.Aggregate(0m, (acc, user) => acc + user.Salary);
            Console.WriteLine($"2. მთლიანი ხელფასის ფონდი: {totalSalary}₾");

            // 3. ყველაზე მაღალი ხელფასის მქონე მომხმარებელი
            User highestPaidUser = users.Aggregate((max, user) => 
                user.Salary > max.Salary ? user : max
            );
            Console.WriteLine($"3. ყველაზე მაღალი ხელფასი: {highestPaidUser} - {highestPaidUser.Salary}₾");

            // 4. აქტიური მომხმარებლების სია
            string activeUsers = users.Aggregate(
                new StringBuilder("აქტიური მომხმარებლები: "),
                (sb, user) => user.IsActive ? sb.Append($"{user.FirstName}, ") : sb,
                sb => sb.ToString().TrimEnd(',', ' ')
            );
            Console.WriteLine($"4. {activeUsers}");

            // 5. მომხმარებლების დაჯგუფება ქალაქების მიხედვით
            var usersByCity = users.Aggregate(
                new Dictionary<string, List<User>>(),
                (dict, user) =>
                {
                    if (!dict.ContainsKey(user.City))
                        dict[user.City] = new List<User>();
                    dict[user.City].Add(user);
                    return dict;
                }
            );
            Console.WriteLine("5. მომხმარებლები ქალაქების მიხედვით:");
            foreach (var cityGroup in usersByCity)
            {
                Console.WriteLine($"   {cityGroup.Key}: {cityGroup.Value.Count} მომხმარებელი");
            }

            // 6. ყველაზე დიდი ხნის რეგისტრირებული მომხმარებელი
            User longestRegisteredUser = users.Aggregate((oldest, user) => 
                user.RegistrationDate < oldest.RegistrationDate ? user : oldest
            );
            Console.WriteLine($"6. ყველაზე დიდი ხნის რეგისტრირებული: {longestRegisteredUser} - {longestRegisteredUser.RegistrationDate:yyyy-MM-dd}");

            // 7. მომხმარებლების სტატისტიკა
            var userStats = users.Aggregate(
                new { TotalCount = 0, ActiveCount = 0, TotalAge = 0, TotalSalary = 0m },
                (stats, user) => new
                {
                    TotalCount = stats.TotalCount + 1,
                    ActiveCount = stats.ActiveCount + (user.IsActive ? 1 : 0),
                    TotalAge = stats.TotalAge + user.Age,
                    TotalSalary = stats.TotalSalary + user.Salary
                }
            );
            Console.WriteLine("7. სტატისტიკა:");
            Console.WriteLine($"   ჯამური რაოდენობა: {userStats.TotalCount}");
            Console.WriteLine($"   აქტიური მომხმარებლები: {userStats.ActiveCount}");
            Console.WriteLine($"   საშუალო ასაკი: {(double)userStats.TotalAge / userStats.TotalCount:F1}");
            Console.WriteLine($"   საშუალო ხელფასი: {userStats.TotalSalary / userStats.TotalCount:F2}₾");

            // 8. მომხმარებლების სახელების სია
            string userNames = users.Aggregate(
                new StringBuilder(),
                (sb, user) => sb.Append($"{user.FirstName} {user.LastName}, "),
                sb => sb.Length > 0 ? sb.ToString(0, sb.Length - 2) : ""
            );
            Console.WriteLine($"8. ყველა მომხმარებელი: {userNames}");

            // 9. ასაკობრივი ჯგუფების სტატისტიკა
            var ageGroups = users.Aggregate(
                new Dictionary<string, int>
                {
                    ["18-25"] = 0,
                    ["26-35"] = 0,
                    ["36+"] = 0
                },
                (dict, user) =>
                {
                    if (user.Age <= 25) dict["18-25"]++;
                    else if (user.Age <= 35) dict["26-35"]++;
                    else dict["36+"]++;
                    return dict;
                }
            );
            Console.WriteLine("9. ასაკობრივი ჯგუფები:");
            foreach (var group in ageGroups)
            {
                Console.WriteLine($"   {group.Key}: {group.Value} მომხმარებელი");
            }
        }
    }
}