import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule, AsyncPipe } from '@angular/common';
import { Router } from '@angular/router';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Subject, Observable, of } from 'rxjs';
import { map, startWith, switchMap, takeUntil, shareReplay } from 'rxjs/operators';
import { CampaignService } from '../../../core/services/campaign.service';
import { CampaignDto } from '../../../core/models/campaign.models';
import { AuthService } from '../../../core/services/auth.service';
import { CreateCampaignModalComponent } from '../create-campaign-modal/create-campaign-modal.component';
import { CampaignProgressComponent } from '../campaign-progress/campaign-progress.component';
import { CampaignStatusPipe } from '../../../core/pipes/campaign-status.pipe';

@Component({
  selector: 'app-my-campaigns',
  standalone: true,
  imports: [
    CommonModule,
    TranslateModule,
    CreateCampaignModalComponent,
    AsyncPipe,
    CampaignProgressComponent,
    CampaignStatusPipe,
  ],
  templateUrl: './my-campaigns.component.html',
  styleUrls: ['./my-campaigns.component.css'],
})
export class MyCampaignsComponent implements OnInit, OnDestroy {
  private readonly router = inject(Router);
  private readonly campaignService = inject(CampaignService);
  protected readonly authService = inject(AuthService);
  private readonly translate = inject(TranslateService);
  private readonly destroy$ = new Subject<void>();
  private readonly reload$ = new Subject<void>();

  protected campaigns$!: Observable<CampaignDto[]>;
  protected loading$!: Observable<boolean>;
  showCreateModal = false;

  ngOnInit(): void {
    if (!this.authService.isAuthenticated()) {
      this.router.navigate(['/']);
      return;
    }

    this.campaigns$ = this.reload$.pipe(
      startWith(null),
      switchMap(() => this.campaignService.getMyCampaigns()),
      map((campaigns) => campaigns || []),
      shareReplay(1),
      takeUntil(this.destroy$)
    );

    this.loading$ = this.campaigns$.pipe(
      map(() => false),
      startWith(true),
      takeUntil(this.destroy$)
    );
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  protected trackById = (_: number, campaign: CampaignDto) => campaign.id;

  createCampaign(): void {
    this.showCreateModal = true;
  }

  onCampaignCreated(): void {
    this.showCreateModal = false;
    this.reload$.next();
  }

  viewCampaign(id: string): void {
    this.router.navigate(['/campaigns', id]);
  }

  closeCampaign(id: string): void {
    const message = this.translate.instant('campaigns.myCampaigns.closeConfirm');
    if (!confirm(message)) {
      return;
    }

    this.campaignService
      .closeCampaign(id)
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

  addReport(campaignId: string): void {
    this.router.navigate(['/campaigns', campaignId], {
      queryParams: { action: 'add-report' },
    });
  }
}
