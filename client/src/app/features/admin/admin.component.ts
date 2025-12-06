import { Component, OnInit, OnDestroy, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule, AsyncPipe } from '@angular/common';
import { Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { HttpErrorResponse } from '@angular/common/http';
import { takeUntil, Subject, Observable } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';
import { ConfirmModalComponent } from '../../core/components/confirm-modal/confirm-modal.component';
import { AdminUsersTableComponent } from './components/admin-users-table/admin-users-table.component';
import { AdminCampaignsTableComponent } from './components/admin-campaigns-table/admin-campaigns-table.component';
import { AdminFacadeService } from './services/admin-facade.service';

type ConfirmAction = 'verifyUser' | 'blockUser' | 'unblockUser' | 'closeCampaign';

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
  providers: [AdminFacadeService],
  templateUrl: './admin.component.html',
  styleUrls: ['./admin.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminComponent implements OnInit, OnDestroy {
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);
  private readonly facade = inject(AdminFacadeService);
  private readonly translate = inject(TranslateService);
  private readonly destroy$ = new Subject<void>();

  protected readonly usersPaged$ = this.facade.usersPaged$;
  protected readonly campaignsPaged$ = this.facade.campaignsPaged$;
  protected readonly loading$ = this.facade.loading$;

  protected activeTab: 'users' | 'campaigns' = 'users';
  protected errorMessage = '';
  protected confirmState: {
    open: boolean;
    action: ConfirmAction | null;
    targetId: string | null;
  } = {
    open: false,
    action: null,
    targetId: null,
  };

  ngOnInit(): void {
    if (!this.authService.isAdmin()) {
      this.router.navigate(['/']);
    }
  }

  ngOnDestroy(): void {
    this.facade.destroy();
    this.destroy$.next();
    this.destroy$.complete();
  }

  protected setTab(tab: 'users' | 'campaigns'): void {
    this.activeTab = tab;
  }

  protected onUsersSearch(term: string): void {
    this.facade.setUsersSearch(term);
  }

  protected onCampaignsSearch(term: string): void {
    this.facade.setCampaignsSearch(term);
  }

  protected goToUsersPage(page: number): void {
    this.facade.goToUsersPage(page);
  }

  protected goToCampaignsPage(page: number): void {
    this.facade.goToCampaignsPage(page);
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
        this.executeAction(() => this.facade.verifyUser(targetId), 'admin.errors.verifyUser');
        break;
      case 'blockUser':
        this.executeAction(() => this.facade.blockUser(targetId), 'admin.errors.blockUser');
        break;
      case 'unblockUser':
        this.executeAction(() => this.facade.unblockUser(targetId), 'admin.errors.unblockUser');
        break;
      case 'closeCampaign':
        this.executeAction(() => this.facade.closeCampaign(targetId), 'admin.errors.closeCampaign');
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

  protected clearError(): void {
    this.errorMessage = '';
  }

  private executeAction(action: () => Observable<any>, fallbackKey: string): void {
    this.errorMessage = '';

    action()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.facade.reload();
        },
        error: (error: HttpErrorResponse) => {
          this.handleError(error, fallbackKey);
        },
      });
  }

  private handleError(error: HttpErrorResponse, fallbackKey: string): void {
    this.errorMessage =
      error.error?.error ||
      this.translate.instant(fallbackKey) ||
      this.translate.instant('admin.errors.generic');
  }
}
