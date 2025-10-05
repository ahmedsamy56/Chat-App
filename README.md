# 💬 ChatApp - Real-Time Chat Application

A modern, full-stack real-time chat application built with **Angular 20** and **.NET 9**. Features include user authentication, real-time messaging, friend management, and mobile-responsive design.

## 🚀 Features

### Core Functionality
- **User Authentication** - Secure login/register with JWT tokens and Refresh token
- **Real-Time Messaging** - Instant message delivery using SignalR
- **Friend System** - Add and manage friends
- **Online Status** - See who's online in real-time
- **Message History** - Persistent chat conversations
- **Profile Management** - Update profile and profile pictures
- **Mobile Responsive** - Optimized for both desktop and mobile devices

### Technical Features
- **Error Handling** - Comprehensive error interceptor with toast notifications
- **Auto-Reconnection** - Automatic SignalR reconnection on network issues
- **Token Refresh** - Automatic JWT token refresh
- **File Upload** - Profile image upload functionality
- **Search Users** - Find and add new friends
- **Unread Messages** - Track unread message counts

## 🏗️ Architecture

### Server-Side (.NET 9)
- **Clean Architecture** - Domain, Application, Infrastructure, and API layers
- **CQRS Pattern** - Command Query Responsibility Segregation
- **MediatR** - Mediator pattern for handling commands and queries
- **Entity Framework Core** - SQL Server database with migrations
- **SignalR** - Real-time communication hub
- **JWT Authentication** - Secure token-based authentication
- **AutoMapper** - Object-to-object mapping

### Client-Side (Angular 20)
- **Standalone Components** - Modern Angular architecture
- **SignalR Client** - Real-time communication
- **RxJS** - Reactive programming with observables
- **Bootstrap 5** - Responsive UI framework
- **Toastr** - User-friendly notifications

## 🛠️ Technology Stack

### Backend
- **.NET 9** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API
- **Entity Framework Core 9** - ORM
- **SQL Server** - Database
- **SignalR** - Real-time communication
- **JWT Bearer** - Authentication
- **AutoMapper** - Object mapping
- **MediatR** - CQRS implementation
- **FluentValidation** - Input validation

### Frontend
- **Angular 20** - Latest Angular framework
- **TypeScript** - Type-safe JavaScript
- **Bootstrap 5** - CSS framework
- **FontAwesome** - Icons
- **ngx-toastr** - Notifications
- **ngx-bootstrap** - Bootstrap components
- **SignalR Client** - Real-time communication

## 📁 Project Structure

```
ChatApp.Server/
├── ChatApp.Api/                 # Web API layer
│   ├── Controllers/            # API controllers
│   ├── Hubs/                   # SignalR hubs
│   ├── Middleware/             # Custom middleware
│   └── wwwroot/                # Static files
├── ChatApp.Application/        # Application layer
│   ├── Features/               # CQRS features
│   ├── Behaviors/              # Validation Behavior
│   └── Mappings/               # AutoMapper profiles
├── ChatApp.Domain/             # Domain layer
│   ├── Entities/               # Domain entities
│   ├── Interfaces/             # Repository and services interfaces
│   └── Helpers/                # Domain helpers
└── ChatApp.Infrastructure/     # Infrastructure layer
    ├── Data/                   # DbContext
    ├── Repositories/           # Repository implementations
    └── Services/               # services implementations

ChatApp.Client/
├── src/
│   ├── app/
│   │   ├── components/         # Angular components
│   │   ├── services/           # Angular services
│   │   ├── models/             # TypeScript models
│   │   ├── guards/             # Route guards
│   │   └── interceptors/       # HTTP interceptors
│   └── environments/           # Environment configurations
```


## 🔧 Configuration

### Backend Configuration
Update `ChatApp.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "AppDbContextConnection": "Your SQL Server connection string"
  },
  "JwtSettings": {
    "SecretKey": "Your secret key (32+ characters)",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 15
  }
}
```

### Frontend Configuration
Update `ChatApp.Client/src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7000/api',
  hubUrl: 'https://localhost:7000/hubs'
};
```

## 📱 Usage

### 1. Registration & Login
- Navigate to the login page
- Click "Register" to create a new account
- Use your credentials to log in

### 2. Adding Friends
- Go to the "Discover" tab in the sidebar
- Search for users by name or email
- Click on a user to start chatting

### 3. Real-Time Chatting
- Select a friend from your chat list
- Type messages in real-time
- See online/offline status
- View message history

### 4. Profile Management
- Click "Profile" in the sidebar
- Update your information
- Upload a profile picture

## 🔒 Security Features

- **JWT Authentication** - Secure token-based authentication
- **Password Hashing** - Passwords are securely hashed using ASP.NET Identity
- **CORS Configuration** - Proper cross-origin resource sharing setup
- **Input Validation** - Server-side validation for all inputs
- **Error Handling** - Comprehensive error handling without exposing sensitive information


## 📦 API Endpoints

### Authentication
- `POST /api/Auth/login` - User login
- `POST /api/Auth/refresh-token` - Refresh JWT token


### App Users
* `POST /api/AppUser/register` — Register a new user
* `GET /api/AppUser/chat-users` — Get all users available for chat
* `GET /api/AppUser/search` — Search existing users by name or email
* `GET /api/AppUser/search-new` — Search for users who are not yet in chat
* `PUT /api/AppUser/profile` — Update user profile information
* `PUT /api/AppUser/profile-image` — Update user profile image
* `PUT /api/AppUser/change-password` — Change user password

---

### Messages
- `GET /api/Messages/conversation/{receiverId}` - Get conversation history
- `POST /api/Messages/send` - Send a message

### SignalR Hub
- `/hubs/chat` - Real-time chat hub


## 🔮 Future Enhancements

- [ ] Group chat functionality
- [ ] File sharing in messages
- [ ] Message reactions and emojis
- [ ] Voice and video calling
- [ ] Message encryption
- [ ] Push notifications
- [ ] Dark mode theme
- [ ] Message search functionality

---
