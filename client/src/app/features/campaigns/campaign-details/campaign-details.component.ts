import { Component, OnInit, OnDestroy, inject, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule, CurrencyPipe, AsyncPipe, DatePipe } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Subject, Observable, EMPTY, combineLatest, of } from 'rxjs';
import { takeUntil, switchMap, map, startWith, shareReplay } from 'rxjs/operators';
import { CampaignService } from '../../../core/services/campaign.service';
import { CampaignDto, CampaignReportDto } from '../../../core/models/campaign.models';
import { AuthService } from '../../../core/services/auth.service';
import { DonateModalComponent } from '../donate-modal/donate-modal.component';
import { EditCampaignModalComponent } from '../edit-campaign-modal/edit-campaign-modal.component';
import { CampaignProgressComponent } from '../campaign-progress/campaign-progress.component';
import { CampaignStatusPipe } from '../../../core/pipes/campaign-status.pipe';

@Component({
  selector: 'app-campaign-details',
  standalone: true,
  imports: [
    CommonModule,
    CurrencyPipe,
    TranslateModule,
    AsyncPipe,
    DonateModalComponent,
    EditCampaignModalComponent,
    FormsModule,
    DatePipe,
    CampaignProgressComponent,
    CampaignStatusPipe,
  ],
  templateUrl: './campaign-details.component.html',
  styleUrls: ['./campaign-details.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CampaignDetailsComponent implements OnInit, OnDestroy {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly campaignService = inject(CampaignService);
  private readonly authService = inject(AuthService);
  private readonly translate = inject(TranslateService);
  private readonly destroy$ = new Subject<void>();
  private readonly reload$ = new Subject<void>();

  protected campaign$!: Observable<
    (CampaignDto & { progressPercentage: number; progressBarWidth: number }) | null
  >;
  protected canEdit$!: Observable<boolean>;
  protected loading$!: Observable<boolean>;
  protected showDonateModal = false;
  protected reports$!: Observable<CampaignReportDto[]>;
  protected showWithdrawModal = false;
  protected showAddReportModal = false;
  protected showEditModal = false;
  protected selectedWithdrawalId?: string;
  protected withdrawAmount = 0;
  protected reportTitle = '';
  protected reportDescription = '';
  protected reportImageUrl = '';
  protected reportImageFile?: File;
  protected reportImageUploading = false;

  get isCampaignClosed(): boolean {
    const campaign = this.campaign$ ? (this.campaign$ as any).value : null;
    return false;
  }

  getAvailableAmount(campaign: CampaignDto & { totalWithdrawn?: number }): number {
    const totalWithdrawn = campaign.totalWithdrawn || 0;
    return Math.max(0, campaign.currentAmount - totalWithdrawn);
  }

  protected canDonate$!: Observable<boolean>;
  protected canWithdraw$!: Observable<boolean>;
  protected canAddReport$!: Observable<boolean>;

  ngOnInit(): void {
    const campaignData$ = this.route.paramMap.pipe(
      switchMap((params) => {
        const campaignId = params.get('id');
        if (!campaignId) {
          this.router.navigate(['/']);
          return EMPTY;
        }
        return this.campaignService.getCampaignWithUpdates(campaignId, this.reload$);
      }),
      shareReplay(1),
      takeUntil(this.destroy$)
    );

    this.campaign$ = campaignData$;

    this.canEdit$ = combineLatest([
      campaignData$,
      this.authService.currentUser$.pipe(startWith(null)),
    ]).pipe(
      map(([campaign, user]) => {
        if (!campaign || !user) {
          return false;
        }
        if (this.authService.isAdmin()) {
          return true;
        }
        return user.id === campaign.creatorId;
      }),
      takeUntil(this.destroy$)
    );

    this.canDonate$ = campaignData$.pipe(
      map((campaign) => {
        if (!campaign) return false;
        return campaign.status !== 'Closed' && campaign.status !== '3';
      }),
      takeUntil(this.destroy$)
    );

    this.canWithdraw$ = combineLatest([
      campaignData$,
      this.authService.currentUser$.pipe(startWith(null)),
    ]).pipe(
      map(([campaign, user]) => {
        if (!campaign || !user) return false;
        return user.id === campaign.creatorId;
      }),
      takeUntil(this.destroy$)
    );

    this.canAddReport$ = combineLatest([
      campaignData$,
      this.authService.currentUser$.pipe(startWith(null)),
    ]).pipe(
      map(([campaign, user]) => {
        if (!campaign || !user) return false;
        return this.authService.isAdmin() || user.id === campaign.creatorId;
      }),
      takeUntil(this.destroy$)
    );

    this.loading$ = campaignData$.pipe(
      map(() => false),
      startWith(true),
      takeUntil(this.destroy$)
    );

    this.route.queryParams.pipe(takeUntil(this.destroy$)).subscribe((params) => {
      if (params['action'] === 'add-report') {
        this.showAddReportModal = true;
        this.selectedWithdrawalId = undefined;
      }
    });

    this.reports$ = combineLatest([this.route.paramMap, this.reload$.pipe(startWith(null))]).pipe(
      switchMap(([params]) => {
        const campaignId = params.get('id');
        if (!campaignId) return of([]);
        return this.campaignService.getCampaignReports(campaignId);
      }),
      shareReplay(1),
      takeUntil(this.destroy$)
    );
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  goBack(): void {
    this.router.navigate(['/']);
  }

  editCampaign(): void {
    this.showEditModal = true;
  }

  onCampaignUpdated(): void {
    this.showEditModal = false;
    this.reload$.next();
  }

  closeCampaign(campaignId: string): void {
    if (!confirm(this.translate.instant('campaigns.closeConfirm'))) {
      return;
    }

    this.campaignService
      .closeCampaign(campaignId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.reload$.next();
        },
        error: () => {
          this.reload$.next();
        },
      });
  }

  donate(): void {
    this.showDonateModal = true;
  }

  onDonationSuccess(): void {
    this.reload$.next();
  }

  closeDonateModal(): void {
    this.showDonateModal = false;
  }

  withdrawFunds(campaign: CampaignDto & { totalWithdrawn?: number }, amount: number): void {
    const available = this.getAvailableAmount(campaign);
    if (amount > available) {
      alert(
        this.translate.instant('campaigns.errors.invalidAmount') ||
          'Сума перевищує доступний залишок'
      );
      return;
    }

    this.campaignService
      .withdrawFunds(campaign.id, amount)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          this.selectedWithdrawalId = result.withdrawalId;
          this.showWithdrawModal = false;
          this.showAddReportModal = true;
          this.reload$.next();
        },
        error: (error: HttpErrorResponse) => {
          alert(error.error?.error || 'Помилка виведення коштів');
        },
      });
  }

  onReportImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      this.reportImageFile = input.files[0];
      this.uploadReportImage();
    }
  }

  uploadReportImage(): void {
    if (!this.reportImageFile) return;

    this.reportImageUploading = true;
    this.campaignService
      .uploadImage(this.reportImageFile)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          this.reportImageUrl = result.url;
          this.reportImageUploading = false;
        },
        error: () => {
          this.reportImageUploading = false;
          alert('Помилка завантаження зображення');
        },
      });
  }

  addReport(
    campaignId: string,
    data: { title: string; description: string; imageUrl?: string; withdrawalId?: string }
  ): void {
    this.campaignService
      .addReport(campaignId, data)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.showAddReportModal = false;
          this.selectedWithdrawalId = undefined;
          this.reportTitle = '';
          this.reportDescription = '';
          this.reportImageUrl = '';
          this.reportImageFile = undefined;
          this.reload$.next();
        },
        error: (error: HttpErrorResponse) => {
          alert(error.error?.error || 'Помилка додавання звіту');
        },
      });
  }
}
