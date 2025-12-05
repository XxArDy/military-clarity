import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map, switchMap, startWith, Subject, EMPTY } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from './auth.service';
import { NotificationService } from './notification.service';

export interface RafflePrizeDto {
  id?: string;
  name: string;
  description?: string;
  minimumAmount: number;
  imageUrl?: string;
}

export interface PaginatedResponse<T> {
  items: T[];
  pageNumber: number;
  totalPages: number;
  totalCount: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface CampaignDto {
  id: string;
  title: string;
  description: string;
  targetAmount: number;
  currentAmount: number;
  currency: string;
  status: string;
  coverImageUrl?: string;
  minimumRaffleAmount?: number;
  rafflePrize?: RafflePrizeDto;
  rafflePrizes?: RafflePrizeDto[];
  creatorId?: string;
  startsAt?: string;
  endsAt?: string;
  progressPercentage?: number;
  prizeName?: string;
  prizeDescription?: string;
  donationCount?: number;
  totalWithdrawn?: number;
}

@Injectable({
  providedIn: 'root',
})
export class CampaignService {
  private readonly http = inject(HttpClient);
  private readonly authService = inject(AuthService);
  private readonly notificationService = inject(NotificationService);
  readonly apiUrl = environment.apiBaseUrl;

  getAll(): Observable<CampaignDto[]> {
    return this.http.get<CampaignDto[]>(`${this.apiUrl}/api/campaigns`);
  }

  getAllPaginated(
    page: number = 1,
    pageSize: number = 10
  ): Observable<PaginatedResponse<CampaignDto>> {
    return this.http.get<PaginatedResponse<CampaignDto>>(
      `${this.apiUrl}/api/campaigns?page=${page}&pageSize=${pageSize}`
    );
  }

  getById(id: string): Observable<CampaignDto> {
    return this.http
      .get<CampaignDto>(`${this.apiUrl}/api/campaigns/${id}`)
      .pipe(map((campaign) => this.normalizeImageUrls(campaign)));
  }

  private normalizeImageUrls(campaign: CampaignDto): CampaignDto {
    if (campaign.coverImageUrl && !campaign.coverImageUrl.startsWith('http')) {
      campaign.coverImageUrl = `${this.apiUrl}${campaign.coverImageUrl}`;
    }

    if (campaign.rafflePrizes) {
      campaign.rafflePrizes = campaign.rafflePrizes.map((prize) => ({
        ...prize,
        imageUrl:
          prize.imageUrl && !prize.imageUrl.startsWith('http')
            ? `${this.apiUrl}${prize.imageUrl}`
            : prize.imageUrl,
      }));
    }

    return campaign;
  }

  getMyCampaigns(): Observable<CampaignDto[]> {
    return this.http.get<CampaignDto[]>(`${this.apiUrl}/api/campaigns/my`, {
      withCredentials: true,
    });
  }

  prepareCampaignData(formData: {
    title: string;
    description: string;
    targetAmount: number;
    currency: string;
    coverImageUrl: string;
    endsAt: string;
    cardNumber: string;
    raffles: Array<{
      id?: string;
      prizeName: string;
      description: string;
      minimumAmount: number;
      imageUrl: string;
    }>;
  }): {
    title: string;
    description: string;
    targetAmount: number;
    currency: string;
    coverImageUrl: string | null;
    endsAt: string | null;
    cardNumber: string | null;
    raffles: Array<{
      id?: string;
      prizeName: string;
      description: string | null;
      minimumAmount: number;
    }> | null;
  } {
    const endsAtDate = formData.endsAt ? new Date(formData.endsAt).toISOString() : null;

    const rafflesData = formData.raffles.map((r) => ({
      id: r.id,
      prizeName: r.prizeName,
      description: r.description || null,
      minimumAmount: r.minimumAmount,
      imageUrl: r.imageUrl || null,
    }));

    return {
      title: formData.title,
      description: formData.description,
      targetAmount: formData.targetAmount,
      currency: formData.currency,
      coverImageUrl: formData.coverImageUrl || null,
      endsAt: endsAtDate,
      cardNumber: formData.cardNumber || null,
      raffles: rafflesData.length > 0 ? rafflesData : null,
    };
  }

  createCampaign(data: {
    title: string;
    description: string;
    targetAmount: number;
    currency: string;
    coverImageUrl: string | null;
    endsAt: string | null;
    cardNumber: string | null;
    raffles: Array<{
      id?: string;
      prizeName: string;
      description: string | null;
      minimumAmount: number;
      imageUrl?: string;
    }> | null;
  }): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(`${this.apiUrl}/api/campaigns`, data, {
      withCredentials: true,
    });
  }

  updateCampaign(
    campaignId: string,
    data: {
      title: string;
      description: string;
      targetAmount: number;
      currency: string;
      coverImageUrl: string | null;
      endsAt: string | null;
      cardNumber: string | null;
      raffles: Array<{
        prizeName: string;
        description: string | null;
        minimumAmount: number;
        imageUrl?: string;
      }> | null;
    }
  ): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/api/campaigns/${campaignId}`, data, {
      withCredentials: true,
    });
  }

  uploadImage(file: File): Observable<{ url: string }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ url: string }>(`${this.apiUrl}/api/upload/image`, formData, {
      withCredentials: true,
    });
  }

  closeCampaign(id: string): Observable<{ winnerParticipantId: string }> {
    return this.http.post<{ winnerParticipantId: string }>(
      `${this.apiUrl}/api/campaigns/${id}/close`,
      {},
      {
        withCredentials: true,
      }
    );
  }

  calculateProgressPercentage(currentAmount: number, targetAmount: number): number {
    if (targetAmount === 0) return 0;
    return Math.round((currentAmount / targetAmount) * 100 * 100) / 100;
  }

  getProgressBarWidth(progressPercentage: number): number {
    return Math.min(100, progressPercentage);
  }

  enrichCampaignWithProgress(
    campaign: CampaignDto
  ): CampaignDto & { progressPercentage: number; progressBarWidth: number } {
    const progressPercentage =
      campaign.progressPercentage !== undefined
        ? campaign.progressPercentage
        : this.calculateProgressPercentage(campaign.currentAmount, campaign.targetAmount);

    return {
      ...campaign,
      progressPercentage,
      progressBarWidth: this.getProgressBarWidth(progressPercentage),
    };
  }

  canUserEditCampaign(campaign: CampaignDto): Observable<boolean> {
    if (!this.authService.isAuthenticated()) {
      return new Observable((observer) => {
        observer.next(false);
        observer.complete();
      });
    }

    return this.authService.currentUser$.pipe(
      map((currentUser) => {
        if (!currentUser) return false;

        if (this.authService.isAdmin()) {
          return true;
        }
        return currentUser.id === campaign.creatorId;
      })
    );
  }

  getCampaignReports(campaignId: string): Observable<CampaignReportDto[]> {
    return this.http.get<CampaignReportDto[]>(`${this.apiUrl}/api/campaigns/${campaignId}/reports`).pipe(
      map((reports) =>
        reports.map((report) => ({
          ...report,
          imageUrl: report.imageUrl ? this.normalizeImageUrl(report.imageUrl) : undefined,
        }))
      )
    );
  }

  getCampaignWithUpdates(
    campaignId: string,
    reload$: Subject<void>
  ): Observable<(CampaignDto & { progressPercentage: number; progressBarWidth: number }) | null> {
    this.notificationService.connect().then(() => {
      this.notificationService.joinCampaignGroup(campaignId);
    });

    return reload$.pipe(
      startWith(null),
      switchMap(() => this.getById(campaignId)),
      switchMap((result) => {
        if (!result) return [null];

        return this.notificationService.campaignUpdates$.pipe(
          startWith(null),
          map((update) => {
            if (update && update.campaignId === campaignId) {
              result.currentAmount = update.currentAmount;
              if (update.donationCount !== undefined) {
                result.donationCount = update.donationCount;
              }
              if (update.progressPercentage !== undefined) {
                result.progressPercentage = update.progressPercentage;
              }
              result = { ...result };
            }
            return this.enrichCampaignWithProgress(result);
          })
        );
      })
    );
  }

  normalizeImageUrl(url: string): string {
    if (!url) return url;
    if (url.startsWith('http://') || url.startsWith('https://')) {
      return url;
    }
    const baseUrl = this.apiUrl || '';
    return url.startsWith('/') ? `${baseUrl}${url}` : `${baseUrl}/${url}`;
  }

  withdrawFunds(campaignId: string, amount: number): Observable<{ withdrawalId: string }> {
    return this.http.post<{ withdrawalId: string }>(
      `${this.apiUrl}/api/campaigns/${campaignId}/withdraw`,
      { amount },
      { withCredentials: true }
    );
  }

  addReport(
    campaignId: string,
    data: {
      title: string;
      description: string;
      imageUrl?: string;
      withdrawalId?: string;
    }
  ): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(
      `${this.apiUrl}/api/campaigns/${campaignId}/reports`,
      data,
      { withCredentials: true }
    );
  }
}

export interface CampaignReportDto {
  id: string;
  title: string;
  description: string;
  imageUrl?: string;
  createdAt: string;
  isRequired: boolean;
  withdrawalId?: string;
}
