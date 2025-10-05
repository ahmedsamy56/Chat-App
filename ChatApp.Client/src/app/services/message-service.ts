import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse } from '../models/ApiResponse';
import { Message } from '../models/Message';
import { SendMessageRequest } from '../models/SendMessageRequest';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class MessageService {
  private apiUrl = `${environment.apiUrl}/Messages`;

  constructor(private http: HttpClient) {}

  getConversation(otherUserId: string): Observable<ApiResponse<Message[]>> {
    let params = new HttpParams().set('otherUserId', otherUserId);
    return this.http.get<ApiResponse<Message[]>>(`${this.apiUrl}/conversation`, { params });
  }

  // sendMessage(payload: SendMessageRequest): Observable<ApiResponse<Message>> {
  //   return this.http.post<ApiResponse<Message>>(`${this.apiUrl}/send`, payload);
  // }
}



