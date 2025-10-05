import { Injectable, signal, inject } from '@angular/core';
import { AuthService } from './auth-service';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { User } from '../models/User';
import { ChatMessage } from '../models/ChatMessage';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class SignalRService {
  private authService = inject(AuthService);
  private hubConnection!: signalR.HubConnection;
  private hubUrl = `${environment.hubUrl}/chat`;

  public currentReceiverId: string = '';
  public receiverDetails?: User;
  public messages: ChatMessage[] = [];
  public currentOpenedChat = signal<User | null>(null);
  public searchTerm: string = '';
  public isReceiverOnline = signal<boolean>(false);
  
  public messageSentSubject = new Subject<string>();

  public unreadDeltaSubject = new Subject<{ userId: string; delta: number }>();
  public unreadResetSubject = new Subject<string>();

  startConnection() {
    const token = this.authService.getAccessToken();
    // console.log("Sending token:", token);

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${this.hubUrl}`, {
        accessTokenFactory: () => token ?? ''
      })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Error)
      .build();

    this.hubConnection.start()
      .then(() => console.log('Connection started'))
      .catch(err => console.log('Error while starting connection: ' + err));

    this.hubConnection.on('UserStatusUpdate', (userId: string, isOnline: boolean) => {
      if (userId === this.currentReceiverId) {
        this.isReceiverOnline.set(isOnline);
      }
    });

    this.hubConnection.on('ReceiveMessageList', (msgs: any[]) => {
      this.messages = (msgs || []).map(m => ({
        content: m.content ?? m.Content ?? '',
        receiverId: m.receiverId ?? m.ReceiverId ?? '',
        senderId: m.senderId ?? m.SenderId ?? undefined,
        timeSent: m.timeSent ? new Date(m.timeSent) : (m.CreatedAt ? new Date(m.CreatedAt) : undefined),
        isRead: m.isRead ?? m.IsRead
      }));
    });

    this.hubConnection.on('ReceiveMessage', (message: any) => {
      const mapped: ChatMessage = {
        content: message.content ?? message.Content ?? '',
        receiverId: message.receiverId ?? message.ReceiverId ?? '',
        senderId: message.senderId ?? message.SenderId ?? undefined,
        timeSent: message.timeSent ? new Date(message.timeSent) : (message.CreatedAt ? new Date(message.CreatedAt) : undefined),
        isRead: message.isRead ?? message.IsRead
      };

      if (!this.currentReceiverId) return;
      const isForCurrentChat =
        mapped.senderId === this.currentReceiverId ||
        mapped.receiverId === this.currentReceiverId;
      if (isForCurrentChat) {
        this.messages.push(mapped);
      } 
    });

    this.hubConnection.on('ReceiveUserDetails', (user: User) => {
      this.receiverDetails = user;
      console.log('User details:', user);
    });


    this.hubConnection.on('ConversationRead', (byUserId: string) => {
      if (this.currentReceiverId === byUserId) {
        const currentUserId = this.authService.getCurrentUser()?.id;
        this.messages = this.messages.map(m => ({
          ...m,
          isRead: m.senderId === currentUserId ? true : m.isRead
        }));
      }
    });

    // Server-driven unread updates
    this.hubConnection.on('UnreadDelta', (userId: string, delta: number) => {
      this.unreadDeltaSubject.next({ userId, delta });
    });

    this.hubConnection.on('UnreadReset', (userId: string) => {
      this.unreadResetSubject.next(userId);
    });
  }

  getReceiverDetails(receiverId: string) {
    this.hubConnection?.invoke('GetUserDetails', receiverId)
      .catch(err => console.error('Error getting receiver details', err));
  }

  checkUserStatus(userId: string) {
    this.hubConnection?.invoke('CheckUserStatus', userId)
      .catch(err => console.error('Error checking user status', err));
  }

  getMessages(receiverId: string) {
    this.hubConnection?.invoke('LoadMessages', receiverId)
      .catch(err => console.error('Error loading messages', err));
  }

  markConversationRead(otherUserId: string) {
    this.hubConnection?.invoke('MarkConversationRead', otherUserId)
      .catch(err => console.error('Error marking conversation as read', err));
  }

  sendMessage(content: string) {
    if (!this.currentReceiverId || !content.trim()) return;

    const message: ChatMessage = {
      content,
      receiverId: this.currentReceiverId,
      senderId: this.authService.getCurrentUser()?.id,
      timeSent: new Date()
    };

    this.hubConnection.invoke('SendMessage', message);
    
    // Emit event to notify that a message was sent to this receiver
    this.messageSentSubject.next(this.currentReceiverId);
  }

  stopConnection() {
    if (this.hubConnection?.state === signalR.HubConnectionState.Connected) {
      this.hubConnection.stop().catch(err => console.error('Error stopping connection:', err));
    }
  }
}