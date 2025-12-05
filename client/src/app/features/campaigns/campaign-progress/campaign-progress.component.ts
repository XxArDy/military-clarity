import { Component, Input } from '@angular/core';
import { CommonModule, CurrencyPipe, DecimalPipe } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { CampaignService } from '../../../core/services/campaign.service';
import { CampaignDto } from '../../../core/services/campaign.service';

@Component({
  selector: 'app-campaign-progress',
  standalone: true,
  imports: [CommonModule, CurrencyPipe, DecimalPipe, TranslateModule],
  templateUrl: './campaign-progress.component.html',
  styleUrls: ['./campaign-progress.component.css'],
})
export class CampaignProgressComponent {
  @Input() campaign!: CampaignDto & { progressPercentage?: number; progressBarWidth?: number; totalRaised?: number; goal?: number };
  @Input() compact = false;

  constructor(private readonly campaignService: CampaignService) {}

  getCurrentAmount(): number {
    if (this.campaign.currentAmount !== undefined) {
      return this.campaign.currentAmount;
    }
    return (this.campaign as any).totalRaised ?? 0;
  }

  getTargetAmount(): number {
    if (this.campaign.targetAmount !== undefined) {
      return this.campaign.targetAmount;
    }
    return (this.campaign as any).goal ?? 0;
  }

  getProgressPercentage(): number {
    if ('totalRaised' in this.campaign && 'goal' in this.campaign) {
      const card = this.campaign as any;
      if (card.goal === 0) return 0;
      const percentage = (card.totalRaised / card.goal) * 100;
      return Math.min(100, Math.max(0, percentage));
    }
    if (this.campaign.progressPercentage !== undefined) {
      return this.campaign.progressPercentage;
    }
    if (this.campaign.currentAmount !== undefined && this.campaign.targetAmount !== undefined) {
      return this.campaignService.calculateProgressPercentage(
        this.campaign.currentAmount,
        this.campaign.targetAmount
      );
    }
    
    return 0;
  }

  getProgressBarWidth(
    campaign: CampaignDto & { progressPercentage?: number; progressBarWidth?: number; totalRaised?: number; goal?: number }
  ): number {
    if (campaign.progressBarWidth !== undefined) {
      return campaign.progressBarWidth;
    }
    
    const percentage = this.getProgressPercentage();
    return this.campaignService.getProgressBarWidth(percentage);
  }
}

