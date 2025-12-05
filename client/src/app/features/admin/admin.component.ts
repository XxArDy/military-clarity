import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule, AsyncPipe } from '@angular/common';
import { Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Subject, Observable, BehaviorSubject, combineLatest } from 'rxjs';
import { map, startWith, switchMap, takeUntil } from 'rxjs/operators';
import { AdminService, UserDto } from '../../core/services/admin.service';
import { AuthService } from '../../core/services/auth.service';
import { CampaignService, CampaignDto } from '../../core/services/campaign.service';
import { ConfirmModalComponent } from '../../core/components/confirm-modal/confirm-modal.component';
import { AdminUsersTableComponent } from './components/admin-users-table/admin-users-table.component';
import { AdminCampaignsTableComponent } from './components/admin-campaigns-table/admin-campaigns-table.component';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [
    CommonModule,
    TranslateModule,
    AsyncPipe,
    ConfirmModalComponent,
    AdminUsersTableComponent,
    AdminCampaignsTableComponent,
  ],
  templateUrl: './admin.component.html',
  styleUrls: ['./admin.component.css'],
})
export class AdminComponent implements OnInit, OnDestroy {
  private static readonly PAGE_SIZE = 10;
  private readonly router: Router = inject(Router);
  private readonly adminService: AdminService = inject(AdminService);
  private readonly authService: AuthService = inject(AuthService);
  private readonly campaignService: CampaignService = inject(CampaignService);
  private readonly translate: TranslateService = inject(TranslateService);
  private readonly destroy$ = new Subject<void>();
  private readonly reload$ = new Subject<void>();
  private readonly usersSearch$ = new BehaviorSubject<string>('');
  private readonly campaignsSearch$ = new BehaviorSubject<string>('');
  private readonly usersPage$ = new BehaviorSubject<number>(1);
  private readonly campaignsPage$ = new BehaviorSubject<number>(1);

  protected usersPaged$!: Observable<PagedResult<UserDto>>;
  protected campaignsPaged$!: Observable<PagedResult<CampaignDto>>;
  protected loading$!: Observable<boolean>;
  protected activeTab: 'users' | 'campaigns' = 'users';
  protected errorMessage = '';
  protected confirmState: { open: boolean; action: ConfirmAction | null; targetId: string | null } = {
    open: false,
    action: null,
    targetId: null,
  };

  ngOnInit(): void {
    if (!this.authService.isAdmin()) {
      this.router.navigate(['/']);
      return;
    }

    const usersSource$ = this.reload$.pipe(
      startWith(null),
      switchMap(() => this.adminService.getAllUsers()),
      map((users) => users || []),
      takeUntil(this.destroy$)
    );

    const campaignsSource$ = this.reload$.pipe(
      startWith(null),
      switchMap(() => this.campaignService.getAllPaginated(1, 1000)),
      map((response) => {
        if (!response || !response.items) return [];
        return Array.isArray(response.items) ? response.items : [];
      }),
      takeUntil(this.destroy$)
    );

    this.usersPaged$ = combineLatest([usersSource$, this.usersSearch$, this.usersPage$]).pipe(
      map(([users, search, page]) => {
        if (!Array.isArray(users)) {
          return {
            items: [],
            page: 1,
            totalPages: 1,
            totalCount: 0,
          };
        }

        const term = search.toLowerCase().trim();
        const filtered = term
          ? users.filter(
              (u) =>
                u.email?.toLowerCase().includes(term) ||
                (u.displayName || '').toLowerCase().includes(term) ||
                (u.role || '').toLowerCase().includes(term)
            )
          : users;

        const totalCount = filtered.length;
        const totalPages = Math.max(1, Math.ceil(totalCount / AdminComponent.PAGE_SIZE));
        const safePage = Math.min(Math.max(page, 1), totalPages);
        const startIndex = (safePage - 1) * AdminComponent.PAGE_SIZE;

        return {
          items: Array.isArray(filtered) ? filtered.slice(startIndex, startIndex + AdminComponent.PAGE_SIZE) : [],
          page: safePage,
          totalPages,
          totalCount,
        };
      })
    );

    this.campaignsPaged$ = combineLatest([campaignsSource$, this.campaignsSearch$, this.campaignsPage$]).pipe(
      map(([campaigns, search, page]) => {
        if (!Array.isArray(campaigns)) {
          return {
            items: [],
            page: 1,
            totalPages: 1,
            totalCount: 0,
          };
        }

        const term = search.toLowerCase().trim();
        const filtered = term
          ? campaigns.filter(
              (c) =>
                c.title?.toLowerCase().includes(term) ||
                (c.status || '').toLowerCase().includes(term) ||
                (c.description || '').toLowerCase().includes(term)
            )
          : campaigns;

        const totalCount = filtered.length;
        const totalPages = Math.max(1, Math.ceil(totalCount / AdminComponent.PAGE_SIZE));
        const safePage = Math.min(Math.max(page, 1), totalPages);
        const startIndex = (safePage - 1) * AdminComponent.PAGE_SIZE;

        return {
          items: Array.isArray(filtered) ? filtered.slice(startIndex, startIndex + AdminComponent.PAGE_SIZE) : [],
          page: safePage,
          totalPages,
          totalCount,
        };
      })
    );

    this.loading$ = this.usersPaged$.pipe(
      map(() => false),
      startWith(true),
      takeUntil(this.destroy$)
    );
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  protected setTab(tab: 'users' | 'campaigns'): void {
    this.activeTab = tab;
  }

  protected onUsersSearch(term: string): void {
    this.usersSearch$.next(term);
    this.usersPage$.next(1);
  }

  protected onCampaignsSearch(term: string): void {
    this.campaignsSearch$.next(term);
    this.campaignsPage$.next(1);
  }

  protected goToUsersPage(page: number): void {
    this.usersPage$.next(page);
  }

  protected goToCampaignsPage(page: number): void {
    this.campaignsPage$.next(page);
  }

  protected openConfirm(action: ConfirmAction, targetId: string): void {
    this.confirmState = { open: true, action, targetId };
  }

  protected closeConfirm(): void {
    this.confirmState = { open: false, action: null, targetId: null };
  }

  protected confirmAction(): void {
    if (!this.confirmState.action || !this.confirmState.targetId) return;

    const { action, targetId } = this.confirmState;
    this.closeConfirm();

    switch (action) {
      case 'verifyUser':
        this.verifyUser(targetId);
        break;
      case 'blockUser':
        this.blockUser(targetId);
        break;
      case 'unblockUser':
        this.unblockUser(targetId);
        break;
      case 'closeCampaign':
        this.closeCampaign(targetId);
        break;
    }
  }

  protected getConfirmTitleKey(): string {
    if (!this.confirmState.action) return '';
    return `admin.confirm.${this.confirmState.action}.title`;
  }

  protected getConfirmMessageKey(): string {
    if (!this.confirmState.action) return '';
    return `admin.confirm.${this.confirmState.action}.message`;
  }

  protected verifyUser(userId: string): void {
    this.errorMessage = '';

    this.adminService
      .verifyUser(userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.reload$.next();
        },
        error: (error: HttpErrorResponse) => {
          this.handleError(error, 'admin.errors.verifyUser');
        },
      });
  }

  protected blockUser(userId: string): void {
    this.errorMessage = '';

    this.adminService
      .blockUser(userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.reload$.next();
        },
        error: (error: HttpErrorResponse) => {
          this.handleError(error, 'admin.errors.blockUser');
        },
      });
  }

  protected unblockUser(userId: string): void {
    this.errorMessage = '';

    this.adminService
      .unblockUser(userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.reload$.next();
        },
        error: (error: HttpErrorResponse) => {
          this.handleError(error, 'admin.errors.unblockUser');
        },
      });
  }

  protected closeCampaign(campaignId: string): void {
    this.errorMessage = '';

    this.adminService
      .closeCampaign(campaignId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.reload$.next();
        },
        error: (error: HttpErrorResponse) => {
          this.handleError(error, 'admin.errors.closeCampaign');
        },
      });
  }

  protected clearError(): void {
    this.errorMessage = '';
  }

  protected trackByUserId = (_: number, user: UserDto) => user.id;
  protected trackByCampaignId = (_: number, campaign: CampaignDto) => campaign.id;

  private handleError(error: HttpErrorResponse, fallbackKey: string): void {
    this.errorMessage =
      error.error?.error ||
      this.translate.instant(fallbackKey) ||
      this.translate.instant('admin.errors.generic');
  }
}

type ConfirmAction = 'verifyUser' | 'blockUser' | 'unblockUser' | 'closeCampaign';

interface PagedResult<T> {
  items: T[];
  page: number;
  totalPages: number;
  totalCount: number;
}
