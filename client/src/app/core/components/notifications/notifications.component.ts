import { Component, DestroyRef, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NotificationService } from '../../services/notification.service';
import { AuthService } from '../../services/auth.service';
import { NotificationDto } from '../../models/notification.models';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notifications.component.html',
  styleUrls: ['./notifications.component.css'],
})
export class NotificationsComponent implements OnInit {
  private readonly notificationService = inject(NotificationService);
  private readonly authService = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly cdr = inject(ChangeDetectorRef);

  notifications: NotificationDto[] = [];
  showNotifications = false;
  showToast = false;
  toastNotification: NotificationDto | null = null;
  private previousNotificationIds = new Set<string>();

  ngOnInit(): void {
    this.authService.currentUser$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((user) => {
      if (user) {
        this.loadNotifications();
        this.notificationService.registerUser(user.id).catch(() => {});
      }
    });

    this.notificationService.notifications$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((notifications) => {
        const newNotifications = notifications.filter(
          (n) => !this.previousNotificationIds.has(n.id)
        );

        this.previousNotificationIds = new Set(notifications.map((n) => n.id));

        this.notifications = notifications;
        
        if (newNotifications.length > 0) {
          const latestNotification = newNotifications[0];
          if (!latestNotification.isRead) {
            this.showToastNotification(latestNotification);
            this.cdr.detectChanges();
          }
        }
      });
  }

  private showToastNotification(notification: NotificationDto): void {
    this.toastNotification = notification;
    this.showToast = true;
    setTimeout(() => {
      this.showToast = false;
      setTimeout(() => {
        this.toastNotification = null;
      }, 300);
    }, 5000);
  }

  closeToast(): void {
    this.showToast = false;
    setTimeout(() => {
      this.toastNotification = null;
    }, 300);
  }

  private loadNotifications(): void {
    this.notificationService
      .getUnreadNotifications(10)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (notifications) => {
          this.notifications = notifications;
          if (this.previousNotificationIds.size === 0) {
            this.previousNotificationIds = new Set(notifications.map((n) => n.id));
          }
          this.cdr.detectChanges();
        },
      });
  }

  toggleNotifications(): void {
    this.showNotifications = !this.showNotifications;
  }

  markAsRead(id: string): void {
    this.notificationService.markAsRead(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe();
  }

  markAllShownAsRead(): void {
    const unreadIds = this.notifications.filter((n) => !n.isRead).map((n) => n.id);

    if (unreadIds.length === 0) {
      return;
    }

    this.notificationService
      .markShownAsRead(unreadIds)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe();
  }

  get unreadCount(): number {
    return this.notifications.filter((n) => !n.isRead).length;
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    const now = new Date();
    const diff = now.getTime() - date.getTime();
    const minutes = Math.floor(diff / 60000);
    const hours = Math.floor(diff / 3600000);
    const days = Math.floor(diff / 86400000);

    if (minutes < 1) return 'щойно';
    if (minutes < 60) return `${minutes} хв тому`;
    if (hours < 24) return `${hours} год тому`;
    if (days < 7) return `${days} дн тому`;
    return date.toLocaleDateString('uk-UA');
  }
}
