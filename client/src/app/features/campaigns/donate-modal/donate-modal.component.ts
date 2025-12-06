import {
  Component,
  EventEmitter,
  Input,
  OnDestroy,
  OnInit,
  Output,
  inject,
  ChangeDetectorRef,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Subject, takeUntil } from 'rxjs';
import { DonationService } from '../../../core/services/donation.service';
import { AuthService } from '../../../core/services/auth.service';
import { CampaignDto } from '../../../core/models/campaign.models';
import { CreateDonationRequest, LiqPayForm } from '../../../core/models/donation.models';

@Component({
  selector: 'app-donate-modal',
  standalone: true,
  imports: [CommonModule, FormsModule, TranslateModule],
  templateUrl: './donate-modal.component.html',
  styleUrls: ['./donate-modal.component.css'],
})
export class DonateModalComponent implements OnInit, OnDestroy {
  private readonly donationService = inject(DonationService);
  private readonly authService = inject(AuthService);
  private readonly translate = inject(TranslateService);
  private readonly cdr = inject(ChangeDetectorRef);
  private readonly destroy$ = new Subject<void>();

  @Input() campaign!: CampaignDto;
  @Output() closeEvent = new EventEmitter<void>();
  @Output() donationSuccess = new EventEmitter<void>();

  amount: number = 0;
  isAnonymous: boolean = false;
  payerEmail: string = '';
  payerName: string = '';
  loading = false;
  error = '';

  predefinedAmounts = [100, 500, 1000, 5000];

  ngOnInit(): void {
    if (this.isAuthenticated) {
      const user = this.authService.getCurrentUserValue();
      this.payerEmail = user?.email || '';
      this.payerName = user?.displayName || '';
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  close(): void {
    this.closeEvent.emit();
    this.resetForm();
  }

  get isCampaignClosed(): boolean {
    return this.campaign.status === 'Closed' || this.campaign.status === '3';
  }

  private resetForm(): void {
    this.amount = 0;
    this.isAnonymous = false;
    this.payerEmail = '';
    this.payerName = '';
    this.error = '';
    this.loading = false;
  }

  selectAmount(amount: number): void {
    this.amount = amount;
    this.cdr.detectChanges();
  }

  onSubmit(): void {
    if (this.isCampaignClosed) {
      this.error = this.translate.instant('campaigns.errors.campaignClosed') || 'Цей збір закритий';
      return;
    }

    if (!this.validateForm()) {
      return;
    }

    this.loading = true;
    this.error = '';

    const currentUser = this.authService.getCurrentUserValue();
    const request: CreateDonationRequest = {
      campaignId: this.campaign.id,
      amount: this.amount,
      currency: this.campaign.currency,
      isAnonymous: this.isAnonymous,
      payerEmail: this.payerEmail || currentUser?.email || undefined,
      payerName: this.payerName || currentUser?.displayName || undefined,
    };

    this.donationService
      .createPayment(request)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (form) => {
          this.openLiqPayCheckout(form);
        },
        error: (err) => {
          this.loading = false;
          this.error = err.error?.error || this.translate.instant('donations.create.error');
        },
      });
  }

  private validateForm(): boolean {
    if (!this.amount || this.amount <= 0) {
      this.error = this.translate.instant('donations.amount.required');
      return false;
    }

    if (!this.isAnonymous && !this.payerEmail && !this.authService.isAuthenticated()) {
      this.error = this.translate.instant('donations.email.required');
      return false;
    }

    if (this.payerEmail && !this.isValidEmail(this.payerEmail)) {
      this.error = this.translate.instant('donations.email.invalid');
      return false;
    }

    return true;
  }

  private isValidEmail(email: string): boolean {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
  }

  private openLiqPayCheckout(form: LiqPayForm): void {
    const formElement = document.createElement('form');
    formElement.method = 'POST';
    formElement.action = form.checkoutUrl;
    formElement.target = '_blank';

    const dataInput = document.createElement('input');
    dataInput.type = 'hidden';
    dataInput.name = 'data';
    dataInput.value = form.data;
    formElement.appendChild(dataInput);

    const signatureInput = document.createElement('input');
    signatureInput.type = 'hidden';
    signatureInput.name = 'signature';
    signatureInput.value = form.signature;
    formElement.appendChild(signatureInput);

    document.body.appendChild(formElement);
    formElement.submit();
    document.body.removeChild(formElement);

    this.loading = false;
    setTimeout(() => {
      this.close();
    }, 500);
  }

  get isAuthenticated(): boolean {
    return this.authService.isAuthenticated();
  }

  get currentUserEmail(): string | undefined {
    return this.authService.getCurrentUserValue()?.email;
  }

  get currentUserName(): string | undefined {
    return this.authService.getCurrentUserValue()?.displayName;
  }

  get campaignProgress(): number {
    if (!this.campaign) return 0;
    return Math.min(
      100,
      Math.round((this.campaign.currentAmount / this.campaign.targetAmount) * 100)
    );
  }
}
