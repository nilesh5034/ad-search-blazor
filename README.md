# Ad Search - ASP.NET Core MVC with AJAX

A modern **Ad Search** web application built with **ASP.NET Core 8 MVC** and **jQuery AJAX**. Search for ads instantly without page reloads!

## ✨ Features

✅ **Real-Time AJAX Search** - Results appear instantly when you click search  
✅ **Search Ads** - Find advertisements by title, description, or category  
✅ **Seller Profiles** - View seller information and their posted ads in a modal  
✅ **No Page Reloads** - Smooth, modern user experience  
✅ **jQuery Integration** - Easy-to-understand JavaScript code  
✅ **Loading Spinners** - Shows progress while searching  
✅ **Responsive Design** - Works on desktop and mobile  
✅ **Bootstrap UI** - Professional and modern interface  

## 🛠️ Technologies Used

- **ASP.NET Core 8 MVC**
- **C#**
- **jQuery 3.6**
- **Bootstrap 5**
- **Razor Views**
- **AJAX (Async JavaScript & XML)**
- **HTML/CSS**

## 📋 Prerequisites

- **.NET 8 SDK** or later ([Download](https://dotnet.microsoft.com/download))
- **Visual Studio 2022** (optional but recommended)
- **Git**

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/nilesh5034/ad-search-blazor.git
cd ad-search-blazor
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
AdSearchUserMVC/
├── Controllers/
│   └── HomeController.cs          # All routes & AJAX endpoints
├── Models/
│   ├── Ad.cs                      # Ad model
│   └── User.cs                    # User model
├── Services/
│   ├── AdService.cs               # Ad business logic
│   └── UserService.cs             # User business logic
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml           # Main ad search page
│   │   └── Error.cshtml           # Error page
│   └── Shared/
│       └── _Layout.cshtml         # Master layout
├── wwwroot/
│   ├── css/
│   │   └── site.css               # Custom styles
│   └── js/
│       └── search.js              # jQuery AJAX search logic
├── Program.cs                     # Application startup
├── appsettings.json               # Configuration
└── README.md                      # Documentation
```

## 🔍 AJAX API Endpoints

### Search Ads (AJAX)
```
GET /Home/SearchAdsAjax?searchTerm=laptop
```
**Response:**
```json
{
  "success": true,
  "count": 1,
  "searchTerm": "laptop",
  "data": [
    {
      "id": 3,
      "title": "Laptop Computer",
      "description": "Dell XPS 13, Intel i7, 16GB RAM",
      "price": 800,
      "category": "Electronics",
      "userId": 3,
      "createdDate": "2024-01-15T00:00:00"
    }
  ]
}
```

### Get Seller Details (AJAX)
```
GET /Home/GetUserDetailsAjax?id=3
```
**Response:**
```json
{
  "success": true,
  "data": {
    "user": {
      "id": 3,
      "username": "mike_johnson",
      "fullName": "Mike Johnson",
      "email": "mike@example.com",
      "city": "Chicago",
      "createdDate": "2024-01-01T00:00:00",
      "isActive": true
    },
    "ads": [
      {
        "id": 3,
        "title": "Laptop Computer",
        "description": "Dell XPS 13, Intel i7, 16GB RAM",
        "price": 800,
        "category": "Electronics",
        "createdDate": "2024-01-15T00:00:00"
      }
    ]
  }
}
```

## 🎨 Pages & Features

### Home Page (`/`)
- Search box for ads
- Real-time AJAX search
- Instant results without page reload
- Click "View Seller" to see seller profile in modal

### Search Results
Ads are displayed in cards with:
- **Title** - The name of the item
- **Description** - Details about the item
- **Category** - Type of item (Electronics, Sports, etc.)
- **Price** - Item price in USD
- **Posted Date** - When the ad was posted
- **View Seller Button** - Click to see seller details

### Seller Details Modal
- Opens when you click "View Seller"
- Shows complete seller information:
  - Full name and username
  - Email address
  - City
  - Member since date
  - Active/Inactive status
- Displays all ads posted by the seller
- No page reload needed

## 📊 Sample Ads

| Title | Description | Price | Category | Seller |
|-------|-------------|-------|----------|--------|
| Used Bicycle | Mountain bike in excellent condition | $300 | Sports | john_doe |
| Vintage Guitar | Beautiful acoustic guitar with great sound | $450 | Music | sarah_smith |
| Laptop Computer | Dell XPS 13, Intel i7, 16GB RAM | $800 | Electronics | mike_johnson |
| Leather Sofa | 3-seater brown leather sofa | $600 | Furniture | emily_wilson |
| iPhone 13 | iPhone 13 Pro Max, 256GB, Space Gray | $900 | Electronics | alex_brown |
| Running Shoes | Nike Air Max running shoes, size 10 | $120 | Sports | jessica_davis |

## 🎯 How to Use

1. **Open the application** at `https://localhost:5001`
2. **Type a search term** in the search box (e.g., "laptop", "bike", "electronics")
3. **Click "Search" button** or press Enter
4. **Results appear instantly** without page reload
5. **Click "View Seller"** to see seller details and all their ads in a modal
6. **Close the modal** and search for more ads

## 🔧 Customization

### Add More Ads
Edit `Services/AdService.cs` and add to the `_ads` list:

```csharp
new Ad 
{ 
    Id = 7, 
    Title = "Your Item", 
    Description = "Item description",
    Price = 150,
    Category = "Your Category",
    UserId = 1,
    CreatedDate = DateTime.Now
}
```

### Add More Sellers
Edit `Services/UserService.cs` and add to the `_users` list.

### Change Styling
Modify `wwwroot/css/site.css` for custom appearance.

### Change AJAX Behavior
Modify `wwwroot/js/search.js` to customize search logic.

## 🚀 Future Enhancements

- [ ] Database integration (SQL Server / PostgreSQL)
- [ ] User authentication & registration
- [ ] Post new ads feature
- [ ] Image uploads for ads
- [ ] Advanced filtering options (price range, category filters)
- [ ] Pagination for large result sets
- [ ] Favorites/Watchlist
- [ ] Messaging system between buyers and sellers
- [ ] Ad ratings and reviews
- [ ] Search history

## 📝 License

This project is open source and available under the MIT License.

## 👨‍💻 Author

**Nilesh** - [GitHub Profile](https://github.com/nilesh5034)

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📞 Support

If you have questions or need help, please open an issue.

---

**Happy Coding! 🎉**
