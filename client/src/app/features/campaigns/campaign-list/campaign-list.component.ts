import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { Router } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TranslateModule } from '@ngx-translate/core';
import { Observable, combineLatest, of, EMPTY } from 'rxjs';
import { map, startWith, switchMap, catchError, shareReplay } from 'rxjs/operators';
import { NotificationService } from '../../../core/services/notification.service';
import { CampaignService } from '../../../core/services/campaign.service';
import { CampaignDto } from '../../../core/models/campaign.models';
import { AuthService } from '../../../core/services/auth.service';
import { CampaignCardComponent, CampaignCard } from '../campaign-card/campaign-card.component';
import { CampaignProgressUpdate } from '../../../core/models/notification.models';

@Component({
  selector: 'app-campaign-list',
  standalone: true,
  imports: [TranslateModule, AsyncPipe, CampaignCardComponent],
  templateUrl: './campaign-list.component.html',
  styleUrls: ['./campaign-list.component.css'],
})
export class CampaignListComponent implements OnInit {
  private readonly notificationService = inject(NotificationService);
  private readonly campaignService = inject(CampaignService);
  protected readonly authService = inject(AuthService);
  protected readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  protected campaigns$!: Observable<CampaignCard[]>;
  protected loading$!: Observable<boolean>;
  protected currentPage = 1;
  protected pageSize = 6;
  protected totalPages = 1;
  protected totalCount = 0;

  ngOnInit(): void {
    this.loadPage(this.currentPage);
  }

  loadPage(page: number): void {
    this.currentPage = page;
    const initialCampaigns$ = this.campaignService.getAllPaginated(page, this.pageSize).pipe(
      map((response) => {
        this.totalPages = response.totalPages;
        this.totalCount = response.totalCount;
        return response.items.map((c: CampaignDto) => this.mapToCampaignCard(c));
      }),
      switchMap((campaigns: CampaignCard[]) => {
        this.notificationService.connect().then(() => {
          campaigns.forEach((campaign: CampaignCard) => {
            this.notificationService.joinCampaignGroup(campaign.id);
          });
        });
        return of(campaigns);
      }),
      catchError(() => of([] as CampaignCard[])),
      shareReplay(1)
    );

    this.campaigns$ = combineLatest([
      initialCampaigns$,
      this.notificationService.campaignUpdates$.pipe(startWith(null as CampaignProgressUpdate | null)),
    ]).pipe(
      map(([campaigns, update]) => {
        if (update) {
          const campaign = campaigns.find((c: CampaignCard) => c.id === update.campaignId);
          if (campaign) {
            campaign.totalRaised = update.currentAmount;
            if (update.donationCount !== undefined) {
              campaign.supporters = update.donationCount;
            }
          }
        }
        return campaigns;
      }),
      takeUntilDestroyed(this.destroyRef)
    );

    this.loading$ = initialCampaigns$.pipe(
      map(() => false),
      startWith(true),
      takeUntilDestroyed(this.destroyRef)
    );
  }

  private mapToCampaignCard(dto: CampaignDto): CampaignCard {
    return {
      id: dto.id,
      title: dto.title,
      description: dto.description,
      totalRaised: dto.currentAmount,
      goal: dto.targetAmount,
      currency: dto.currency,
      supporters: dto.donationCount || 0,
      minRaffleAmount: dto.minimumRaffleAmount,
      badge: dto.rafflePrize?.name || dto.status,
      tag: dto.status,
      status: dto.status,
    };
  }

  protected trackById = (_: number, campaign: CampaignCard) => campaign.id;

  protected viewCampaign(id: string): void {
    this.router.navigate(['/campaigns', id]);
  }

  protected donate(id: string): void {
    this.router.navigate(['/campaigns', id]);
  }

  protected goToPage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.loadPage(page);
    }
  }

  protected previousPage(): void {
    if (this.currentPage > 1) {
      this.goToPage(this.currentPage - 1);
    }
  }

  protected nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.goToPage(this.currentPage + 1);
    }
  }
}
