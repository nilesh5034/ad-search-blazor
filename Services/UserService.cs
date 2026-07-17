using UserSearchBlazor.Models;

namespace UserSearchBlazor.Services
{
    public class UserService
    {
        private readonly List<User> _users = new()
        {
            new User 
            { 
                Id = 1, 
                Username = "john_doe", 
                Email = "john@example.com",
                FullName = "John Doe",
                City = "New York",
                CreatedDate = DateTime.Now.AddDays(-30),
                IsActive = true
            },
            new User 
            { 
                Id = 2, 
                Username = "sarah_smith", 
                Email = "sarah@example.com",
                FullName = "Sarah Smith",
                City = "Los Angeles",
                CreatedDate = DateTime.Now.AddDays(-45),
                IsActive = true
            },
            new User 
            { 
                Id = 3, 
                Username = "mike_johnson", 
                Email = "mike@example.com",
                FullName = "Mike Johnson",
                City = "Chicago",
                CreatedDate = DateTime.Now.AddDays(-20),
                IsActive = true
            },
            new User 
            { 
                Id = 4, 
                Username = "emily_wilson", 
                Email = "emily@example.com",
                FullName = "Emily Wilson",
                City = "Houston",
                CreatedDate = DateTime.Now.AddDays(-15),
                IsActive = false
            },
            new User 
            { 
                Id = 5, 
                Username = "alex_brown", 
                Email = "alex@example.com",
                FullName = "Alex Brown",
                City = "Phoenix",
                CreatedDate = DateTime.Now.AddDays(-60),
                IsActive = true
            },
            new User 
            { 
                Id = 6, 
                Username = "jessica_davis", 
                Email = "jessica@example.com",
                FullName = "Jessica Davis",
                City = "Philadelphia",
                CreatedDate = DateTime.Now.AddDays(-25),
                IsActive = true
            },
            new User 
            { 
                Id = 7, 
                Username = "david_miller", 
                Email = "david@example.com",
                FullName = "David Miller",
                City = "San Antonio",
                CreatedDate = DateTime.Now.AddDays(-10),
                IsActive = true
            },
            new User 
            { 
                Id = 8, 
                Username = "lisa_anderson", 
                Email = "lisa@example.com",
                FullName = "Lisa Anderson",
                City = "San Diego",
                CreatedDate = DateTime.Now.AddDays(-50),
                IsActive = false
            },
            new User 
            { 
                Id = 9, 
                Username = "chris_taylor", 
                Email = "chris@example.com",
                FullName = "Chris Taylor",
                City = "Dallas",
                CreatedDate = DateTime.Now.AddDays(-35),
                IsActive = true
            },
            new User 
            { 
                Id = 10, 
                Username = "amanda_thomas", 
                Email = "amanda@example.com",
                FullName = "Amanda Thomas",
                City = "San Jose",
                CreatedDate = DateTime.Now.AddDays(-5),
                IsActive = true
            }
        };

        public IEnumerable<User> GetAllUsers()
        {
            return _users.OrderByDescending(u => u.CreatedDate);
        }

        public IEnumerable<User> SearchUsers(string? searchTerm = null)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<User>();

            searchTerm = searchTerm.ToLowerInvariant();
            return _users
                .Where(u => u.Username.ToLower().Contains(searchTerm) 
                         || u.FullName.ToLower().Contains(searchTerm)
                         || u.Email.ToLower().Contains(searchTerm))
                .OrderByDescending(u => u.CreatedDate)
                .ToList();
        }

        public User? GetUserByUsername(string username)
        {
            return _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public User? GetUserById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }
    }
}
