# ChatApp Angular Client

This is the Angular frontend application for the ChatApp project, built with Angular 20 and Bootstrap 5.

## Features

- 🔐 **Authentication System**
  - User login with JWT tokens
  - Token refresh functionality
  - Protected routes with guards
  - Automatic token injection in HTTP requests

- 🎨 **Modern UI with Bootstrap**
  - Responsive design
  - Clean and professional interface
  - Form validation
  - Loading states and error handling

- 📱 **User Management**
  - User registration
  - User profile display
  - Role-based access control

## Prerequisites

- Node.js (v18 or higher)
- npm or yarn
- Angular CLI (v20 or higher)

## Installation

1. **Install dependencies:**
   ```bash
   npm install
   ```

2. **Install Angular CLI globally (if not already installed):**
   ```bash
   npm install -g @angular/cli
   ```

## Configuration

### API Configuration

Update the API URL in `src/app/services/auth.service.ts`:

```typescript
private readonly API_URL = 'https://localhost:7001/api'; // Update with your API port
```

Make sure this matches your .NET API server port.

## Development

### Start Development Server

```bash
ng serve
```

The application will be available at `http://localhost:4200`

### Build for Production

```bash
ng build
```

### Run Tests

```bash
ng test
```

## Project Structure

```
src/
├── app/
│   ├── components/
│   │   ├── login/
│   │   │   └── login.component.ts
│   │   ├── register/
│   │   │   └── register.component.ts
│   │   └── dashboard/
│   │       └── dashboard.component.ts
│   ├── services/
│   │   └── auth.service.ts
│   ├── guards/
│   │   └── auth.guard.ts
│   ├── interceptors/
│   │   └── auth.interceptor.ts
│   ├── models/
│   │   └── auth.models.ts
│   ├── app.routes.ts
│   ├── app.config.ts
│   └── app.ts
├── styles.css
└── main.ts
```

## API Endpoints

The application consumes the following API endpoints:

- `POST /api/auth/login` - User login
- `POST /api/auth/refresh-token` - Refresh JWT token
- `POST /api/appuser` - User registration

## Authentication Flow

1. **Login**: User enters credentials → JWT tokens are stored → Redirected to dashboard
2. **Token Refresh**: Automatic token refresh when access token expires
3. **Route Protection**: Guards prevent access to protected routes without authentication
4. **Logout**: Clears stored tokens and redirects to login

## Features in Detail

### Login Component
- Email and password validation
- Loading states
- Error handling
- Responsive Bootstrap form

### Register Component
- Complete user registration form
- Password confirmation
- Form validation
- File upload support (profile image)

### Dashboard Component
- User profile display
- Token information
- Navigation menu
- Logout functionality

### Authentication Service
- JWT token management
- Automatic token injection
- User state management
- Token validation

## Styling

The application uses Bootstrap 5 for styling:
- Responsive grid system
- Pre-built components (cards, forms, buttons)
- Utility classes
- Custom CSS for specific styling needs

## Security Features

- JWT token-based authentication
- Automatic token refresh
- Route guards for protected pages
- HTTP interceptor for automatic token injection
- Token expiration handling

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## Troubleshooting

### Common Issues

1. **CORS Errors**: Ensure your API server allows requests from `http://localhost:4200`
2. **API Connection**: Verify the API URL in the auth service matches your server
3. **Token Issues**: Check browser console for JWT token errors

### Development Tips

- Use browser developer tools to inspect network requests
- Check the console for any error messages
- Verify that the API server is running before testing the frontend

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## License

This project is licensed under the MIT License.
