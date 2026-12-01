using System;
using System.Collections.Generic;

namespace KT_44_Nullable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            User fullUser = new User(
                "1",
                "Аня",
                "anya@mail.ru",
                new List<string> { "Admin", "User" }
            );

            User nullUser = new User(
                "2",
                null,
                null,
                null
            );

            Console.WriteLine(UserFormatter.GetGreeting(fullUser));
            Console.WriteLine(UserFormatter.GetGreeting(nullUser));

            nullUser = nullUser with { DisplayName = nullUser.DisplayName ?? "Гость" };
            Console.WriteLine($"После ??=: {nullUser.DisplayName}");

            // демонстрация предупреждения CS8602:
            // int len = nullUser.Email.Length;
        }
    }
}