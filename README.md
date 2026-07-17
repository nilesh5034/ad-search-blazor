# User Search Application - Blazor Server

A modern, real-time **User Search Web Application** built with **ASP.NET Core 8** and **Blazor Server**. Search for users instantly without any page reloads!

## ✨ Features

✅ **Real-Time Search** - Results update as you type (no page reload)  
✅ **Search by Multiple Fields** - Username, full name, or email  
✅ **User Details** - View username, email, city, and status  
✅ **Active/Inactive Status** - See which users are active  
✅ **Responsive Design** - Works on desktop and mobile  
✅ **Smooth Animations** - Beautiful fade-in effects  
✅ **No JavaScript Required** - 100% C# and Blazor  

## 🛠️ Technologies Used

- **ASP.NET Core 8**
- **Blazor Server**
- **C#**
- **Bootstrap 5**
- **HTML/CSS**

## 📋 Prerequisites

- **.NET 8 SDK** or later ([Download](https://dotnet.microsoft.com/download))
- **Visual Studio 2022** (optional but recommended)
- **Git**

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/nilesh5034/user-search-blazor.git
cd user-search-blazor
```

### 2. Restore NuGet Packages

```bash
dotnet restore
```

### 3. Run the Application

```bash
dotnet run
```

The application will start on `https://localhost:5001`

### 4. Open in Browser

Navigate to: `https://localhost:5001`

## 📁 Project Structure

```
UserSearchBlazor/
├── Components/
│   ├── Layout/
│   │   └── Layout.razor          # Main layout with navbar
│   ├── Pages/
│   │   ├── Home.razor            # User search page
│   │   └── Error.razor           # Error page
│   ├── App.razor                 # Root component
│   └── Routes.razor              # Route definitions
├── Models/
│   └── User.cs                   # User data model
├── Services/
│   └── UserService.cs            # User search logic
├── wwwroot/
│   └── css/
│       └── app.css               # Custom styles
├── Program.cs                    # Application startup
├── appsettings.json              # Configuration
└── README.md                     # Documentation
```

## 🎯 How It Works

### Real-Time Search
The search happens **instantly** as you type without any page reload:

1. User types in the search box
2. `OnSearchInput` event fires
3. `UserService.SearchUsers()` is called
4. Results update on the page immediately
5. No network delay or page refresh

### Search Fields
You can search by:
- **Username** - e.g., "john_doe"
- **Full Name** - e.g., "John Doe"
- **Email** - e.g., "john@example.com"

## 📊 Sample Users

The application comes with 10 sample users:

| Username | Full Name | City | Status |
|----------|-----------|------|--------|
| john_doe | John Doe | New York | Active |
| sarah_smith | Sarah Smith | Los Angeles | Active |
| mike_johnson | Mike Johnson | Chicago | Active |
| emily_wilson | Emily Wilson | Houston | Inactive |
| alex_brown | Alex Brown | Phoenix | Active |
| jessica_davis | Jessica Davis | Philadelphia | Active |
| david_miller | David Miller | San Antonio | Active |
| lisa_anderson | Lisa Anderson | San Diego | Inactive |
| chris_taylor | Chris Taylor | Dallas | Active |
| amanda_thomas | Amanda Thomas | San Jose | Active |

## 🔧 Key Components

### UserService.cs

```csharp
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
```

### User Model

```csharp
public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public string City { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; }
}
```

## 🎨 Customization

### Add More Users

Edit `Services/UserService.cs` and add to the `_users` list:

```csharp
new User 
{ 
    Id = 11, 
    Username = "new_user", 
    Email = "newuser@example.com",
    FullName = "New User",
    City = "Your City",
    CreatedDate = DateTime.Now,
    IsActive = true
}
```

### Customize Styling

Modify `wwwroot/css/app.css` to change colors, fonts, and animations.

### Change Search Behavior

Edit the `SearchUsers()` method in `UserService.cs` to customize search logic.

## 🚀 Future Enhancements

- [ ] Database integration (SQL Server / PostgreSQL)
- [ ] User details page
- [ ] Advanced filtering (by city, status, date range)
- [ ] Pagination for large result sets
- [ ] Export search results to CSV
- [ ] User profile pictures
- [ ] Favorites/Bookmarks

## 📝 License

This project is open source and available under the MIT License.

## 👨‍💻 Author

**Nilesh** - [GitHub Profile](https://github.com/nilesh5034)

## 🤝 Contributing

Contributions are welcome! Feel free to open an issue or submit a pull request.

## 📞 Support

If you have questions or need help, please open an issue on GitHub.

---

**Happy Coding! 🎉**
