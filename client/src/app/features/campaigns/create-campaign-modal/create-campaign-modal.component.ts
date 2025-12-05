import { Component, inject, EventEmitter, Output, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Subject, takeUntil } from 'rxjs';
import { CampaignService } from '../../../core/services/campaign.service';
import { AuthService } from '../../../core/services/auth.service';

interface RafflePrizeForm {
  prizeName: string;
  description: string;
  minimumAmount: number;
  imageUrl: string;
  imageFile: File | null;
}

@Component({
  selector: 'app-create-campaign-modal',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './create-campaign-modal.component.html',
  styleUrls: ['./create-campaign-modal.component.css'],
})
export class CreateCampaignModalComponent implements OnDestroy {
  private readonly campaignService = inject(CampaignService);
  private readonly authService = inject(AuthService);
  private readonly translate = inject(TranslateService);
  private readonly destroy$ = new Subject<void>();

  @Output() closeEvent = new EventEmitter<void>();
  @Output() created = new EventEmitter<void>();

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

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  close(): void {
    this.closeEvent.emit();
    this.reset();
  }

  reset(): void {
    this.title = '';
    this.description = '';
    this.targetAmount = 0;
    this.currency = 'UAH';
    this.coverImageUrl = '';
    this.coverImageFile = null;
    this.endsAt = '';
    this.cardNumber = '';
    this.raffles = [];
    this.error = '';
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

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.coverImageFile = input.files[0];
      this.uploadImage();
    }
  }

  onRaffleImageSelected(event: Event, index: number): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      this.raffles[index].imageFile = input.files[0];
      this.uploadRaffleImage(index);
    }
  }

  private uploadRaffleImage(index: number): void {
    const raffle = this.raffles[index];
    if (!raffle.imageFile) return;

    this.uploadingImage = true;
    this.error = '';

    this.campaignService
      .uploadImage(raffle.imageFile)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          raffle.imageUrl = result.url.startsWith('http')
            ? result.url
            : `${this.campaignService.apiUrl}${result.url}`;
          this.uploadingImage = false;
        },
        error: (err: any) => {
          const errorMsg =
            err.error?.error ||
            err.message ||
            this.translate.instant('campaigns.create.uploadError');
          this.error = errorMsg;
          raffle.imageFile = null;
          this.uploadingImage = false;
        },
      });
  }

  private uploadImage(): void {
    if (!this.coverImageFile) return;

    this.uploadingImage = true;
    this.error = '';

    this.campaignService
      .uploadImage(this.coverImageFile)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (result) => {
          this.coverImageUrl = result.url.startsWith('http')
            ? result.url
            : `${this.campaignService.apiUrl}${result.url}`;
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
      raffles: this.raffles,
    });

    this.campaignService
      .createCampaign(campaignData)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.created.emit();
          this.close();
        },
        error: (err: any) => {
          const errorMsg =
            err.error?.error || err.message || this.translate.instant('campaigns.create.error');
          this.error = errorMsg;
          this.loading = false;
        },
      });
  }
}
