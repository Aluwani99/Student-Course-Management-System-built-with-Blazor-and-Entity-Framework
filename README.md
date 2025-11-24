# Create README.md file
echo "# Student Course Management System

A modern, full-stack web application built with **Blazor Server** and **Entity Framework Core** for managing students, courses, and enrollments with real-time grade calculations.

![Blazor](https://img.shields.io/badge/Blazor-5C2D91?style=for-the-badge&logo=blazor&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-563D7C?style=for-the-badge&logo=bootstrap&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-07405E?style=for-the-badge&logo=sqlite&logoColor=white)

## 🚀 Features

### 📋 Student Management
- **Add New Students** - Simple form with validation
- **View All Students** - Beautiful card-based layout with avatar initials
- **Delete Students** - Safe deletion with confirmation dialogs
- **Student Analytics** - Course enrollment counts and status badges

### 📚 Course Management  
- **Course Overview** - Modern card layout displaying all courses
- **Enrollment Tracking** - See which students are enrolled in each course
- **Grade Management** - Track student grades per course

### 📊 Smart Analytics
- **Average Grade Calculation** - Automatic GPA calculation per course
- **Performance Metrics** - Visual progress bars showing course performance
- **Grade Distribution** - Color-coded grade badges for quick assessment

### 🎨 Modern UI/UX
- **Responsive Design** - Works perfectly on desktop, tablet, and mobile
- **Bootstrap 5** - Professional, modern styling
- **Bootstrap Icons** - Consistent, beautiful iconography
- **Real-time Updates** - Blazor Server provides instant UI updates
- **Loading States** - Professional loading indicators

## 🛠️ Technology Stack

| Layer | Technology |
|-------|------------|
| **Frontend** | Blazor Server, Razor Components |
| **Styling** | Bootstrap 5, Bootstrap Icons |
| **Backend** | ASP.NET Core 8.0 |
| **ORM** | Entity Framework Core 8.0 |
| **Database** | SQLite (Development) |
| **Architecture** | Repository Pattern, Service Layer |

## 📦 Project Structure

\`\`\`
StudentCoursesApp/
├── Data/
│   ├── Models/          # Entity classes
│   │   ├── Student.cs
│   │   ├── Course.cs
│   │   └── Enrollment.cs
│   └── ApplicationDbContext.cs
├── Pages/               # Blazor components
│   ├── Shared/
│   │   ├── MainLayout.razor
│   │   └── NavMenu.razor
│   ├── Students.razor
│   ├── Courses.razor
│   └── Index.razor
├── Services/            # Business logic
│   └── StudentService.cs
├── Program.cs           # Startup configuration
└── appsettings.json     # Configuration
\`\`\`

## 🏃‍♂️ Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022, VS Code, or any code editor

### Installation & Running

1. **Clone the repository**
   \`\`\`bash
   git clone https://github.com/Aluwani99/Student-Course-Management-System-built-with-Blazor-and-Entity-Framework.git
   cd Student-Course-Management-System-built-with-Blazor-and-Entity-Framework
   \`\`\`

2. **Restore dependencies**
   \`\`\`bash
   dotnet restore
   \`\`\`

3. **Run the application**
   \`\`\`bash
   dotnet run
   \`\`\`

4. **Open in browser**
   Navigate to \`https://localhost:7032\`

### First Time Setup
The application automatically:
- Creates the SQLite database
- Seeds sample data (Students, Courses, Enrollments)
- Sets up all required tables and relationships

## 📋 Assessment Requirements Met

| Requirement | Status | Features |
|-------------|--------|----------|
| **Project Setup & Data Modeling** | ✅ Complete | EF Core, 3 entities, proper relationships |
| **Student CRUD Operations** | ✅ Complete | Add, view, delete students with modern UI |
| **Display Courses with Students** | ✅ Complete | Course cards with enrolled students and grades |
| **Business Logic (Grade Calculation)** | ✅ Complete | GPA calculation, performance metrics |

## 🗂️ Database Schema

\`\`\`mermaid
erDiagram
    STUDENT {
        int Id PK
        string Name
    }
    
    COURSE {
        int Id PK  
        string Title
    }
    
    ENROLLMENT {
        int Id PK
        int StudentId FK
        int CourseId FK
        string Grade
    }
    
    STUDENT ||--o{ ENROLLMENT : has
    COURSE ||--o{ ENROLLMENT : has
\`\`\`

## 🎯 Key Features Demonstrated

### Entity Framework Core
- Code-first database design
- Automatic migrations
- Seeding with sample data
- LINQ queries with Include() for eager loading

### Blazor Server
- Real-time component rendering
- Event handling for user interactions
- JavaScript interop for confirm dialogs
- Component-based architecture

### Modern Web Development
- Responsive Bootstrap design
- Asynchronous programming
- Dependency injection
- Clean separation of concerns

## 👨‍💻 Development

### Adding New Features
1. Add new properties to entity models
2. Update DbContext if needed
3. Create new service methods
4. Build Blazor components
5. Update navigation

### Database Updates
\`\`\`bash
# The app uses EF Core with automatic migrations
# Database is created automatically on first run
\`\`\`

## 📸 Screenshots

*(Add screenshots of your application here)*

- **Home Page**: Clean dashboard with navigation
- **Students Page**: Modern table with action buttons  
- **Courses Page**: Card-based layout with grade analytics

## 🤝 Contributing

1. Fork the project
2. Create your feature branch (\`git checkout -b feature/AmazingFeature\`)
3. Commit your changes (\`git commit -m 'Add some AmazingFeature'\`)
4. Push to the branch (\`git push origin feature/AmazingFeature\`)
5. Open a Pull Request

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

## 👤 Author

**Aluwani99**
- GitHub: [@Aluwani99](https://github.com/Aluwani99)

## 🙏 Acknowledgments

- Blazor Team at Microsoft
- Bootstrap Team
- Entity Framework Core Team
- .NET Community

---

⭐ **Star this repo if you found it helpful!**" > README.md