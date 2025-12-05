import { Component, inject, EventEmitter, Output, Input, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Subject, takeUntil } from 'rxjs';
import { CampaignService, CampaignDto } from '../../../core/services/campaign.service';
import { AuthService } from '../../../core/services/auth.service';
import { environment } from '../../../../environments/environment';

interface RafflePrizeForm {
  id?: string;
  prizeName: string;
  description: string;
  minimumAmount: number;
  imageUrl: string;
  imageFile: File | null;
}

@Component({
  selector: 'app-edit-campaign-modal',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './edit-campaign-modal.component.html',
  styleUrls: ['./edit-campaign-modal.component.css'],
})
export class EditCampaignModalComponent implements OnInit, OnDestroy {
  private readonly campaignService = inject(CampaignService);
  private readonly authService = inject(AuthService);
  private readonly translate = inject(TranslateService);
  private readonly destroy$ = new Subject<void>();

  @Input() campaign!: CampaignDto;
  @Output() closeEvent = new EventEmitter<void>();
  @Output() updated = new EventEmitter<void>();

  title = '';
  description = '';
  targetAmount = 0;
  currency = 'UAH';
  coverImageUrl = '';
  coverImageFile: File | null = null;
  endsAt = '';
  cardNumber = '';
  raffles: RafflePrizeForm[] = [];
  loading = false;
  uploadingImage = false;
  error = '';

  ngOnInit(): void {
    if (this.campaign) {
      this.title = this.campaign.title;
      this.description = this.campaign.description;
      this.targetAmount = this.campaign.targetAmount;
      this.currency = this.campaign.currency;
      this.coverImageUrl = this.campaign.coverImageUrl || '';
      this.endsAt = this.campaign.endsAt
        ? new Date(this.campaign.endsAt).toISOString().split('T')[0]
        : '';
      this.cardNumber = '';
      if (this.campaign.rafflePrizes && this.campaign.rafflePrizes.length > 0) {
        this.raffles = this.campaign.rafflePrizes.map((prize) => ({
          id: prize.id,
          prizeName: prize.name,
          description: prize.description || '',
          minimumAmount: prize.minimumAmount,
          imageUrl: prize.imageUrl || '',
          imageFile: null,
        }));
      }
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  close(): void {
    this.closeEvent.emit();
  }

  onCoverImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      this.coverImageFile = input.files[0];
      this.uploadCoverImage();
    }
  }

  uploadCoverImage(): void {
    if (!this.coverImageFile) return;

    this.uploadingImage = true;
    this.campaignService
      .uploadImage(this.coverImageFile)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          this.coverImageUrl = result.url.startsWith('http')
            ? result.url
            : `${environment.apiBaseUrl}${result.url}`;
          this.uploadingImage = false;
        },
        error: (err: any) => {
          const errorMsg =
            err.error?.error ||
            err.message ||
            this.translate.instant('campaigns.create.uploadError');
          this.error = errorMsg;
          this.coverImageFile = null;
          this.uploadingImage = false;
        },
      });
  }

  addRaffle(): void {
    this.raffles.push({
      prizeName: '',
      description: '',
      minimumAmount: 0,
      imageUrl: '',
      imageFile: null,
    });
  }

  removeRaffle(index: number): void {
    this.raffles.splice(index, 1);
  }

  onRaffleImageSelected(event: Event, index: number): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      this.raffles[index].imageFile = input.files[0];
      this.uploadRaffleImage(index);
    }
  }

  uploadRaffleImage(index: number): void {
    const raffle = this.raffles[index];
    if (!raffle.imageFile) return;

    this.campaignService
      .uploadImage(raffle.imageFile)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          raffle.imageUrl = result.url.startsWith('http')
            ? result.url
            : `${environment.apiBaseUrl}${result.url}`;
          raffle.imageFile = null;
        },
        error: (err: any) => {
          console.error('Failed to upload raffle image:', err);
          raffle.imageFile = null;
        },
      });
  }

  onSubmit(): void {
    this.loading = true;
    this.error = '';

    if (!this.authService.isAuthenticated()) {
      this.error = this.translate.instant('auth.loginError');
      this.loading = false;
      return;
    }

    const campaignData = this.campaignService.prepareCampaignData({
      title: this.title,
      description: this.description,
      targetAmount: this.targetAmount,
      currency: this.currency,
      coverImageUrl: this.coverImageUrl,
      endsAt: this.endsAt,
      cardNumber: this.cardNumber,
      raffles: this.raffles.map((r) => ({
        id: r.id,
        prizeName: r.prizeName,
        description: r.description,
        minimumAmount: r.minimumAmount,
        imageUrl: r.imageUrl,
      })),
    });

    this.campaignService
      .updateCampaign(this.campaign.id, campaignData)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.updated.emit();
          this.close();
        },
        error: (err: any) => {
          const errorMsg =
            err.error?.error || err.message || this.translate.instant('campaigns.editModal.error');
          this.error = errorMsg;
          this.loading = false;
        },
      });
  }
}
