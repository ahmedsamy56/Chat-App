import {
  Component,
  inject,
  OnInit,
  ViewChild,
  ElementRef,
  AfterViewChecked,
  HostListener,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChatUsers } from '../chat-users/chat-users';
import { SignalRService } from '../../services/signalr-service';
import { AuthService } from '../../services/auth-service';
import { MessageService } from '../../services/message-service';
import { BsDropdownModule } from 'ngx-bootstrap/dropdown';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [CommonModule, FormsModule, ChatUsers, BsDropdownModule],
  templateUrl: './chat.html',
  styleUrl: './chat.css',
})
export class Chat implements OnInit, AfterViewChecked {
  public signalRService = inject(SignalRService);
  private authService = inject(AuthService);
  private messageService = inject(MessageService);

  messageContent = '';
  @ViewChild('messagesContainer', { static: false })
  messagesContainer!: ElementRef;
  private shouldScrollToBottom = true;

  // Mobile navigation state
  isMobile = false;
  showUserSelection = false;

  ngOnInit(): void {
    this.checkScreenSize();
    this.signalRService.startConnection();

    this.watchReceiverChanges();

    this.setupMessageListener();
  }

  ngAfterViewChecked(): void {
    if (this.shouldScrollToBottom) {
      setTimeout(() => {
        this.scrollToBottom();
      }, 0);
    }
  }

  private watchReceiverChanges(): void {
    setInterval(() => {
      if (
        this.signalRService.currentReceiverId &&
        this.signalRService.currentReceiverId !== this.lastLoadedReceiverId
      ) {
        this.lastLoadedReceiverId = this.signalRService.currentReceiverId;
        this.loadOldMessages(this.signalRService.currentReceiverId);
        this.signalRService.checkUserStatus(
          this.signalRService.currentReceiverId
        );
      }
    }, 100);
  }

  private lastLoadedReceiverId: string = '';

  private setupMessageListener(): void {
    setInterval(() => {
      if (this.signalRService.messages.length > 0) {
        const element = this.messagesContainer?.nativeElement;
        if (element && this.shouldScrollToBottom) {
          setTimeout(() => {
            this.scrollToBottom();
          }, 100);
        }
      }
    }, 200);
  }

  getUserImage(imgName: string | undefined): string {
    if (imgName == undefined)
      return `${environment.baseUrl}/Users/DefaultProfile.jpeg`;
    return `${environment.baseUrl}/${imgName}`;
  }

  sendMessage() {
    if (this.messageContent.trim()) {
      this.signalRService.sendMessage(this.messageContent);
      this.messageContent = '';
      this.shouldScrollToBottom = true;
    }
  }

  loadOldMessages(receiverId: string) {
    this.messageService.getConversation(receiverId).subscribe({
      next: (response) => {
        if (response.succeeded && response.data) {
          const chatMessages = response.data.map((msg) => ({
            content: msg.content || '',
            receiverId: msg.receiverId || '',
            senderId: msg.senderId || undefined,
            timeSent: new Date(msg.createdDate),
            isRead: msg.isRead,
          }));
          this.signalRService.messages = chatMessages;
          this.shouldScrollToBottom = true;
        }
      },
      error: (error) => {
        console.error('Error loading messages:', error);
      },
    });
  }

  isCurrentUserMessage(senderId: string | undefined): boolean {
    const currentUser = this.authService.getCurrentUser();
    return senderId === currentUser?.id;
  }

  trackByMessageId(index: number, message: any): any {
    return message.id || index;
  }

  private scrollToBottom(): void {
    try {
      if (this.messagesContainer?.nativeElement && this.shouldScrollToBottom) {
        const element = this.messagesContainer.nativeElement;

        const previousBehavior = element.style.scrollBehavior;
        element.style.scrollBehavior = 'auto';
        element.scrollTop = element.scrollHeight;

        element.style.scrollBehavior = previousBehavior;
      }
    } catch (err) {
      console.error('Error scrolling to bottom:', err);
    }
  }

  onScroll(): void {
    if (!this.messagesContainer) return;

    const element = this.messagesContainer.nativeElement;
    const threshold = 80;
    const distanceFromBottom =
      element.scrollHeight - element.scrollTop - element.clientHeight;

    this.shouldScrollToBottom = distanceFromBottom < threshold;
  }

  @HostListener('window:resize', ['$event'])
  onResize(event: any) {
    this.checkScreenSize();
  }

  private checkScreenSize(): void {
    this.isMobile = window.innerWidth <= 768;
    if (this.isMobile && !this.signalRService.currentReceiverId) {
      this.showUserSelection = true;
    } else if (!this.isMobile) {
      this.showUserSelection = false;
    }
  }

  onUserSelected(): void {
    if (this.isMobile) {
      this.showUserSelection = false;
    }
  }

  showUserList(): void {
    this.showUserSelection = true;
  }

  onBackToUsers(): void {
    this.showUserSelection = true;
    this.signalRService.currentReceiverId = '';
    this.signalRService.messages = [];
  }
}
