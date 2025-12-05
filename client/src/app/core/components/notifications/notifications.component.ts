import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NotificationService, NotificationDto } from '../../services/notification.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notifications.component.html',
  styleUrls: ['./notifications.component.css']
})
export class NotificationsComponent implements OnInit {
  private readonly notificationService = inject(NotificationService);
  private readonly authService = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);

  notifications: NotificationDto[] = [];
  showNotifications = false;
  showToast = false;
  toastNotification: NotificationDto | null = null;

  ngOnInit(): void {
    this.authService.currentUser$.pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(user => {
      if (user) {
        this.loadNotifications();
        this.notificationService.registerUser(user.id).catch(console.error);
      }
    });

    let previousNotifications: NotificationDto[] = [];
    this.notificationService.notifications$.pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(notifications => {
      const newNotifications = notifications.filter(
        n => !previousNotifications.some(pn => pn.id === n.id)
      );
      
      this.notifications = notifications;
      previousNotifications = [...notifications];
      if (newNotifications.length > 0) {
        const latestNotification = newNotifications[0];
        if (!latestNotification.isRead) {
          this.showToastNotification(latestNotification);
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
    this.notificationService.getUnreadNotifications(10).pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      next: (notifications) => {
        this.notifications = notifications;
      },
      error: (error) => {
        console.error('Failed to load notifications:', error);
      }
    });
  }

  toggleNotifications(): void {
    this.showNotifications = !this.showNotifications;
  }

  markAsRead(id: string): void {
    this.notificationService.markAsRead(id).pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      error: (error) => {
        console.error('Failed to mark notification as read:', error);
      }
    });
  }

  markAllShownAsRead(): void {
    const unreadIds = this.notifications
      .filter(n => !n.isRead)
      .map(n => n.id);
    
    if (unreadIds.length === 0) {
      return;
    }

    this.notificationService.markShownAsRead(unreadIds).pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      error: (error) => {
        console.error('Failed to mark notifications as read:', error);
      }
    });
  }

  get unreadCount(): number {
    return this.notifications.filter(n => !n.isRead).length;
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

