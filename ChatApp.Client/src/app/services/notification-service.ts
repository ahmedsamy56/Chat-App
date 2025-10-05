import { Injectable } from '@angular/core';
import { ToastrService } from 'ngx-toastr';

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  constructor(private toastr: ToastrService) {}

  // Success messages
  showSuccess(message: string, title: string = 'Success') {
    this.toastr.success(message, title, {
      timeOut: 3000,
      positionClass: 'toast-top-right',
      closeButton: true,
      progressBar: true
    });
  }

  // Error messages
  showError(message: string, title: string = 'Error') {
    this.toastr.error(message, title, {
      timeOut: 5000,
      positionClass: 'toast-top-right',
      closeButton: true,
      progressBar: true
    });
  }

  // Warning messages
  showWarning(message: string, title: string = 'Warning') {
    this.toastr.warning(message, title, {
      timeOut: 4000,
      positionClass: 'toast-top-right',
      closeButton: true,
      progressBar: true
    });
  }

  // Info messages
  showInfo(message: string, title: string = 'Info') {
    this.toastr.info(message, title, {
      timeOut: 4000,
      positionClass: 'toast-top-right',
      closeButton: true,
      progressBar: true
    });
  }

  // Clear all toasts
  clearAll() {
    this.toastr.clear();
  }

  // Show custom toast
  showCustom(message: string, title: string, options?: any) {
    this.toastr.show(message, title, options);
  }
}
