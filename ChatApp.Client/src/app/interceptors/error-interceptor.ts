import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth-service';
import { Router } from '@angular/router';
import { NotificationService } from '../services/notification-service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const notificationService = inject(NotificationService);
  const authService = inject(AuthService);
  const router = inject(Router);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let errorMessage = 'An unexpected error occurred';
      let errorTitle = 'Error';

      if (error.error instanceof ErrorEvent) {
        errorMessage = error.error.message;
        errorTitle = 'Client Error';
      } 
      else {
        if (error.status === 0) {
          errorTitle = 'Connection Error';
          errorMessage = 'Unable to connect to the server. Please check your internet or try again later.';
        } 
        else {
          // Normal server-side errors
          switch (error.status) {
            case 400:
              errorTitle = 'Bad Request';
              errorMessage = error.error?.message || 'Invalid request data';
              break;
            case 401:
              errorTitle = 'Unauthorized';
              errorMessage = error.error?.message || 'Authentication required';
              authService.logout();
              router.navigate(['/login']);
              break;
            case 403:
              errorTitle = 'Forbidden';
              errorMessage = error.error?.message || 'Access denied';
              break;
            case 404:
              errorTitle = 'Not Found';
              errorMessage = error.error?.message || 'Resource not found';
              break;
            case 409:
              errorTitle = 'Conflict';
              errorMessage = error.error?.message || 'Resource conflict';
              break;
            case 422:
              errorTitle = 'Validation Error';
              errorMessage = error.error?.message || 'Validation failed';
              break;
            case 500:
              errorTitle = 'Server Error';
              errorMessage = error.error?.message || 'Internal server error';
              break;
            case 502:
              errorTitle = 'Bad Gateway';
              errorMessage = 'Server is temporarily unavailable';
              break;
            case 503:
              errorTitle = 'Service Unavailable';
              errorMessage = 'Service is temporarily unavailable';
              break;
            case 504:
              errorTitle = 'Gateway Timeout';
              errorMessage = 'Request timeout';
              break;
            default:
              errorTitle = 'Error';
              errorMessage = error.error?.message || `HTTP ${error.status}: ${error.statusText}`;
          }
        }
      }

      notificationService.showError(errorMessage, errorTitle);


      console.error('HTTP Error:', {
        status: error.status,
        message: errorMessage,
        url: req.url,
        method: req.method,
        error: error.error
      });

      return throwError(() => error);
    })
  );
};
