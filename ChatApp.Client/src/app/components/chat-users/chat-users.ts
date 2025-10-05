import { Component, inject, OnInit, OnDestroy, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { SignalRService } from '../../services/signalr-service';
import { AuthService } from '../../services/auth-service';
import { AccountService } from '../../services/account-service';
import { UserInfo } from '../../models/UserInfo';
import { Subscription } from 'rxjs';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-chat-users',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chat-users.html',
  styleUrl: './chat-users.css',
})
export class ChatUsers implements OnInit, OnDestroy {
  private signalRService = inject(SignalRService);
  private authService = inject(AuthService);
  private accountService = inject(AccountService);
  private router = inject(Router);

  @Output() userSelected = new EventEmitter<void>();

  userName = this.authService.getCurrentUser()?.fullName || 'Unknown';
  searchTerm = '';
  allUsers: UserInfo[] = [];
  filtered: UserInfo[] = [];
  searchResults: UserInfo[] = [];
  currentTab: 'chats' | 'discover' = 'chats';
  private messageSentSubscription?: Subscription;
  private unreadDeltaSubscription?: Subscription;
  private unreadResetSubscription?: Subscription;

  ngOnInit(): void {
    this.signalRService.startConnection();
    this.loadUsers();
    
    this.messageSentSubscription = this.signalRService.messageSentSubject.subscribe(receiverId => {
      this.moveUserToTop(receiverId);
    });

    // Live unread increments/decrements
    this.unreadDeltaSubscription = this.signalRService.unreadDeltaSubject.subscribe(({ userId, delta }) => {
      const user = this.allUsers.find(u => u.id === userId);
      if (!user) return;
      const next = (user.unreadMessagesCount || 0) + delta;
      user.unreadMessagesCount = Math.max(0, next);
      if (delta > 0) {
        this.moveUserToTop(userId);
      }
    });

    this.unreadResetSubscription = this.signalRService.unreadResetSubject.subscribe((userId) => {
      const user = this.allUsers.find(u => u.id === userId);
      if (!user) return;
      user.unreadMessagesCount = 0;
    });
  }

  ngOnDestroy(): void {
    this.messageSentSubscription?.unsubscribe();
    this.unreadDeltaSubscription?.unsubscribe();
    this.unreadResetSubscription?.unsubscribe();
  }

  loadUsers(): void {
    this.accountService.getChatUsers().subscribe({
      next: (response) => {
        if (response.succeeded && response.data) {
          this.allUsers = response.data;
          this.filtered = this.allUsers;
        }
      },
      error: (error) => {
        console.error('Error loading users:', error);
      }
    });
  }

  onSearchChange(): void {
    const term = this.searchTerm.trim();
    if (this.currentTab === 'chats') {
      if (!term) {
        this.filtered = this.allUsers;
      } else {
        const lower = term.toLowerCase();
        this.filtered = this.allUsers.filter(u =>
          (u.fullName?.toLowerCase().includes(lower)) ||
          (u.email?.toLowerCase().includes(lower)) ||
          (u.phoneNumber?.toLowerCase?.().includes(lower))
        );
      }
      this.searchResults = [];
      return;
    } else {
      if (!term) {
        this.searchResults = [];
        return;
      }
      this.accountService.searchNewUsers(term).subscribe({
        next: (response) => {
          if (response.succeeded && response.data) {
            this.searchResults = response.data;
          }
        },
        error: (error) => console.error('Error searching users:', error)
      });
    }
  }



  private moveUserToTop(receiverId: string): void {
    const userIndex = this.allUsers.findIndex(user => user.id === receiverId);
    if (userIndex === -1) return;
    const user = this.allUsers.splice(userIndex, 1)[0];
    
    this.allUsers.unshift(user);
    
    if (this.currentTab === 'chats' && !this.searchTerm.trim()) {
      this.filtered = [...this.allUsers];
    } else if (this.currentTab === 'chats' && this.searchTerm.trim()) {
      this.onSearchChange();
    }
  }


  getUserImage(imgName: string | undefined): string {
    if (imgName == undefined) return `${environment.baseUrl}/Users/DefaultProfile.jpeg`;
    return `${environment.baseUrl}${imgName}`;
  }

  selectUser(user: UserInfo) {
    this.signalRService.currentReceiverId = user.id;
    this.signalRService.currentOpenedChat.set({
      id: user.id,
      profileImage: user.profileImage,
      fullName: user.fullName,
      isOnline: false,
      userName: user.email,
      connectionid: '',
      lastMessage: '',
      unreadMessagesCount: 0,
      email: user.email
    });
    this.signalRService.getReceiverDetails(user.id);
    this.signalRService.checkUserStatus(user.id);
    this.signalRService.getMessages(user.id);
  
    this.userSelected.emit();
  }

  switchTab(tab: 'chats' | 'discover') {
    if (this.currentTab === tab) return;
    this.currentTab = tab;
    this.searchTerm = '';
    this.searchResults = [];
    this.filtered = this.allUsers;
  }

  logout() {
    this.signalRService.stopConnection();
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  openProfile() {
    this.router.navigate(['/profile']);
  }
}