namespace KT_44_Nullable
{
    public class UserFormatter
    {
        public static string GetGreeting(User user)
        {
            string name = user.DisplayName ?? "Пользователь";
            string email = user.Email?.ToUpper() ?? "не указана";
            string firstRole = user.Roles?[0] ?? "без роли";

            return $"Привет, {name}! Почта: {email}, роль: {firstRole}";
        }
    }
}