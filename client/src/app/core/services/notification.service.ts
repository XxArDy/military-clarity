import { Injectable, NgZone, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { Subject, BehaviorSubject, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';

export type CampaignProgressUpdate = {
  campaignId: string;
  currentAmount: number;
  targetAmount: number;
  donationCount?: number;
  progressPercentage?: number;
};

export type WinnerAlert = {
  campaignId: string;
  prizeName: string;
};

export type NotificationDto = {
  id: string;
  title: string;
  message: string;
  type: number;
  isRead: boolean;
  createdAt: string;
  campaignId?: string;
};

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiBaseUrl;
  private connection?: HubConnection;
  private connectionPromise?: Promise<void>;

  private readonly campaignUpdatesSubject = new Subject<CampaignProgressUpdate>();
  private readonly winnerAlertsSubject = new Subject<WinnerAlert>();
  private readonly notificationsSubject = new BehaviorSubject<NotificationDto[]>([]);

  readonly campaignUpdates$ = this.campaignUpdatesSubject.asObservable();
  readonly winnerAlerts$ = this.winnerAlertsSubject.asObservable();
  readonly notifications$ = this.notificationsSubject.asObservable();

  constructor(private readonly zone: NgZone) {}

  connect(): Promise<void> {
    if (this.connectionPromise) {
      return this.connectionPromise;
    }

    this.connection = new HubConnectionBuilder()
      .withUrl(environment.notificationHubUrl)
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Information)
      .build();

    this.connection.on('campaignProgressUpdated', (payload: CampaignProgressUpdate) => {
      this.zone.run(() => this.campaignUpdatesSubject.next(payload));
    });

    this.connection.on('raffleWinnerAnnounced', (payload: WinnerAlert) => {
      this.zone.run(() => this.winnerAlertsSubject.next(payload));
    });

    this.connection.on('newNotification', (payload: NotificationDto) => {
      this.zone.run(() => {
        const current = this.notificationsSubject.value;
        this.notificationsSubject.next([payload, ...current]);
      });
    });

    this.connectionPromise = this.connection
      .start()
      .catch((error) => {
        console.error('SignalR connection failed', error);
        this.connectionPromise = undefined;
        throw error;
      });

    return this.connectionPromise;
  }

  async joinCampaignGroup(campaignId: string): Promise<void> {
    await this.connect();
    await this.connection?.invoke('JoinCampaignGroup', campaignId);
  }

  async registerUser(userId: string): Promise<void> {
    await this.connect();
    await this.connection?.invoke('RegisterUser', userId);
  }

  getUnreadNotifications(count: number = 10): Observable<NotificationDto[]> {
    return this.http.get<NotificationDto[]>(`${this.apiUrl}/api/notifications/unread?count=${count}`, {
      withCredentials: true,
    }).pipe(
      tap((notifications) => {
        this.notificationsSubject.next(notifications);
      })
    );
  }

  markAsRead(id: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/api/notifications/${id}/read`, {}, {
      withCredentials: true,
    }).pipe(
      tap(() => {
        const current = this.notificationsSubject.value;
        const updated = current.map(n => n.id === id ? { ...n, isRead: true } : n);
        this.notificationsSubject.next(updated);
      })
    );
  }

  markShownAsRead(ids: string[]): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/api/notifications/read-shown`, { notificationIds: ids }, {
      withCredentials: true,
    }).pipe(
      tap(() => {
        const current = this.notificationsSubject.value;
        const updated = current.map(n => ids.includes(n.id) ? { ...n, isRead: true } : n);
        this.notificationsSubject.next(updated);
      })
    );
  }

  getNotifications(): NotificationDto[] {
    return this.notificationsSubject.value;
  }
}

