namespace MosaicSystem.Auth
{
    public enum UserRole
    {
        Admin,
        Analit
    }

    public class UserSession
    {
        public string Login { get; }
        public UserRole Role { get; }

        private UserSession(string login, UserRole role)
        {
            Login = login;
            Role = role;
        }

        public static UserSession? Authenticate(string login, string password)
        {
            // Простая демонстрационная авторизация
            if (login == "admin" && password == "123")
            {
                return new UserSession("admin", UserRole.Admin);
            }

            if (login == "analit" && password == "123")
            {
                return new UserSession("analit", UserRole.Analit);
            }

            return null;
        }

        public bool IsAdmin => Role == UserRole.Admin;
    }
}


