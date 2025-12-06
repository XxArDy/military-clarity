import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { NgZone } from '@angular/core';
import { NotificationService } from './notification.service';
import { NotificationDto, CampaignProgressUpdate, WinnerAlert } from '../models/notification.models';
import { environment } from '../../../environments/environment';

describe('NotificationService', () => {
  let service: NotificationService;
  let httpMock: HttpTestingController;
  let ngZone: NgZone;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [NotificationService]
    });

    service = TestBed.inject(NotificationService);
    httpMock = TestBed.inject(HttpTestingController);
    ngZone = TestBed.inject(NgZone);
  });

  afterEach(() => {
    if (httpMock) {
      httpMock.verify();
    }
    TestBed.resetTestingModule();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('getUnreadNotifications', () => {
    it('should fetch unread notifications', () => {
      const mockNotifications: NotificationDto[] = [
        {
          id: 'notif-1',
          title: 'New Donation',
          message: 'You received a donation',
          type: 1,
          isRead: false,
          createdAt: '2024-01-01T00:00:00Z',
          campaignId: 'campaign-1'
        }
      ];

      service.getUnreadNotifications(10).subscribe(notifications => {
        expect(notifications.length).toBe(1);
        expect(notifications[0].id).toBe('notif-1');
        expect(notifications[0].isRead).toBe(false);
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/notifications/unread?count=10`);
      expect(req.request.method).toBe('GET');
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockNotifications);
    });
  });

  describe('markAsRead', () => {
    it('should mark notification as read', () => {
      const notificationId = 'notif-1';

      service.markAsRead(notificationId).subscribe(() => {
        const notifications = service.getNotifications();
        const notification = notifications.find(n => n.id === notificationId);
        if (notification) {
          expect(notification.isRead).toBe(true);
        }
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/notifications/${notificationId}/read`);
      expect(req.request.method).toBe('POST');
      expect(req.request.withCredentials).toBe(true);
      req.flush(null);
    });
  });

  describe('markShownAsRead', () => {
    it('should mark multiple notifications as read', () => {
      const notificationIds = ['notif-1', 'notif-2'];

      service.markShownAsRead(notificationIds).subscribe(() => {
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/notifications/read-shown`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual({ notificationIds });
      expect(req.request.withCredentials).toBe(true);
      req.flush(null);
    });
  });

  describe('getNotifications', () => {
    it('should return current notifications', () => {
      const notifications = service.getNotifications();
      expect(Array.isArray(notifications)).toBe(true);
    });
  });

  describe('observables', () => {
    it('should emit campaign updates', async () => {
      const update: CampaignProgressUpdate = {
        campaignId: 'campaign-1',
        currentAmount: 5000,
        targetAmount: 10000,
        donationCount: 10,
        progressPercentage: 50
      };

      const promise = new Promise<void>((resolve) => {
        service.campaignUpdates$.subscribe(receivedUpdate => {
          expect(receivedUpdate.campaignId).toBe('campaign-1');
          expect(receivedUpdate.progressPercentage).toBe(50);
          resolve();
        });
      });

      (service as any).campaignUpdatesSubject.next(update);
      
      await promise;
    });

    it('should emit winner alerts', async () => {
      const alert: WinnerAlert = {
        campaignId: 'campaign-1',
        prizeName: 'Grand Prize'
      };

      const promise = new Promise<void>((resolve) => {
        service.winnerAlerts$.subscribe(receivedAlert => {
          expect(receivedAlert.campaignId).toBe('campaign-1');
          expect(receivedAlert.prizeName).toBe('Grand Prize');
          resolve();
        });
      });

      (service as any).winnerAlertsSubject.next(alert);
      
      await promise;
    });

    it('should emit notifications', async () => {
      const notification: NotificationDto = {
        id: 'notif-1',
        title: 'Test',
        message: 'Test message',
        type: 1,
        isRead: false,
        createdAt: '2024-01-01T00:00:00Z'
      };

      const promise = new Promise<void>((resolve) => {
        service.notifications$.subscribe(notifications => {
          expect(notifications.length).toBeGreaterThan(0);
          resolve();
        });
      });

      (service as any).notificationsSubject.next([notification]);
      
      await promise;
    });
  });
});

