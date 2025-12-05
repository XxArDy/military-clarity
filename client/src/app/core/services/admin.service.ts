import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface UserDto {
  id: string;
  email: string;
  displayName?: string;
  role: string;
  isVerified: boolean;
  createdAt: string;
}

@Injectable({
  providedIn: 'root',
})
export class AdminService {
  private readonly http = inject(HttpClient);
  readonly apiUrl = environment.apiBaseUrl;

  getAllUsers(): Observable<UserDto[]> {
    return this.http.get<UserDto[]>(`${this.apiUrl}/api/admin/users`, {
      withCredentials: true,
    });
  }

  verifyUser(userId: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/api/admin/users/${userId}/verify`, {}, {
      withCredentials: true,
    });
  }

  blockUser(userId: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/api/admin/users/${userId}/block`, {}, {
      withCredentials: true,
    });
  }

  unblockUser(userId: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/api/admin/users/${userId}/unblock`, {}, {
      withCredentials: true,
    });
  }

  closeCampaign(campaignId: string): Observable<{ winnerParticipantId: string }> {
    return this.http.post<{ winnerParticipantId: string }>(
      `${this.apiUrl}/api/admin/campaigns/${campaignId}/close`,
      {},
      {
        withCredentials: true,
      }
    );
  }
}

