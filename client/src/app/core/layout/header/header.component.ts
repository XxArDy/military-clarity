import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { NgClass, AsyncPipe } from '@angular/common';
import { Router } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Observable } from 'rxjs';
import { map, scan, startWith } from 'rxjs/operators';
import { LanguageService } from '../../services/language.service';
import { NotificationService } from '../../services/notification.service';
import { AuthService } from '../../services/auth.service';
import { LoginModalComponent } from '../../components/login-modal/login-modal.component';
import { CreateCampaignModalComponent } from '../../../features/campaigns/create-campaign-modal/create-campaign-modal.component';
import { NotificationsComponent } from '../../components/notifications/notifications.component';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [
    TranslateModule,
    NgClass,
    AsyncPipe,
    LoginModalComponent,
    CreateCampaignModalComponent,
    NotificationsComponent,
  ],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css'],
})
export class HeaderComponent implements OnInit {
  protected readonly languageService = inject(LanguageService);
  protected readonly authService = inject(AuthService);
  private readonly notificationService = inject(NotificationService);
  private readonly translate = inject(TranslateService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly languages = this.languageService.languages;
  protected readonly currentLang = this.languageService.currentLangSignal;
  protected readonly winnerMessages$: Observable<string[]>;
  protected readonly unreadCount$: Observable<number>;
  protected showLoginModal = false;
  protected showCreateCampaignModal = false;
  protected isMobileMenuOpen = false;

  constructor() {
    this.winnerMessages$ = this.notificationService.winnerAlerts$.pipe(
      map((alert) =>
        this.translate.instant('notifications.winner', {
          prizeName: alert.prizeName,
        })
      ),
      scan(
        (messages: string[], message: string) => [message, ...messages].slice(0, 3),
        [] as string[]
      ),
      startWith([]),
      takeUntilDestroyed(this.destroyRef)
    );

    this.unreadCount$ = this.notificationService.notifications$.pipe(
      map((notifications) => notifications.filter((n) => !n.isRead).length),
      startWith(0),
      takeUntilDestroyed(this.destroyRef)
    );
  }

  ngOnInit(): void {
    this.authService.currentUser$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((user) => {
      if (user) {
        this.notificationService.getUnreadNotifications(10).subscribe();
        this.notificationService.registerUser(user.id).catch(() => {});
      }
    });
  }

  protected setLanguage(lang: string): void {
    this.languageService.switch(lang);
  }

  protected getSwitchPosition(): number {
    const containerWidth = 80;
    const padding = 4;
    const buttonWidth = (containerWidth - padding * 2) / 2;
    const circleWidth = 28;
    const offset = padding + (buttonWidth - circleWidth) / 2;
    return this.currentLang() === 'uk' ? offset : offset + buttonWidth;
  }

  protected navigateToHome(): void {
    this.router.navigate(['/']);
  }

  protected navigateToCampaigns(): void {
    this.router.navigate(['/']);
  }

  protected navigateToMyCampaigns(): void {
    this.router.navigate(['/my-campaigns']);
  }

  protected navigateToAdmin(): void {
    this.router.navigate(['/admin']);
  }

  protected trackByLang = (_: number, lang: string) => lang;
  protected trackByMessage = (_: number, message: string) => message;

  protected onCampaignCreated(): void {
    this.showCreateCampaignModal = false;
    window.location.reload();
  }

  protected logout(): void {
    this.authService
      .logout()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.router.navigate(['/']);
        },
        error: () => {
          this.router.navigate(['/']);
        },
      });
  }

  protected toggleMobileMenu(): void {
    this.isMobileMenuOpen = !this.isMobileMenuOpen;
    if (this.isMobileMenuOpen) {
      document.body.style.overflow = 'hidden';
    } else {
      document.body.style.overflow = '';
    }
  }

  protected closeMobileMenu(): void {
    this.isMobileMenuOpen = false;
    document.body.style.overflow = '';
  }
}
