using LoginNexus.Models;

namespace LoginNexus.Services
{
    public class AuthService
    {
        private readonly List<User> _users = new()
    {
        new User { Email = "professor@nexus.edu", Password = "123", Role = "Professor", Name = "Professor. Daniel" },
        new User { Email = "luiscoelho@nexus.edu", Password = "2410", Role = "Student", Name = "Estudante 01" }
    };

        public User? Authenticate(string email, string password)
        {
            return _users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }
    }
}