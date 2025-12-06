import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { CampaignProgressComponent } from '../campaign-progress/campaign-progress.component';
import { CampaignStatusPipe } from '../../../core/pipes/campaign-status.pipe';

export interface CampaignCard {
  id: string;
  title: string;
  description: string;
  totalRaised: number;
  goal: number;
  currency: string;
  supporters: number;
  minRaffleAmount?: number;
  badge?: string;
  tag?: string;
  status?: string | number;
}

@Component({
  selector: 'app-campaign-card',
  standalone: true,
  imports: [CommonModule, TranslateModule, CampaignProgressComponent, CampaignStatusPipe],
  templateUrl: './campaign-card.component.html',
  styleUrls: ['./campaign-card.component.css']
})
export class CampaignCardComponent {
  @Input() campaign!: CampaignCard;
  @Output() viewCampaign = new EventEmitter<string>();
  @Output() donate = new EventEmitter<string>();


  onViewCampaign(): void {
    this.viewCampaign.emit(this.campaign.id);
  }

  onDonate(): void {
    this.donate.emit(this.campaign.id);
  }

  getCampaignForProgress(): any {
    return {
      ...this.campaign,
      currentAmount: this.campaign.totalRaised,
      targetAmount: this.campaign.goal,
      currency: this.campaign.currency,
      progressPercentage: this.calculateProgressPercentage()
    };
  }

  private calculateProgressPercentage(): number {
    if (this.campaign.goal === 0) return 0;
    const percentage = (this.campaign.totalRaised / this.campaign.goal) * 100;
    return Math.min(100, Math.max(0, percentage));
  }

  getCampaignStatus(): string | number {
    return this.campaign.status ?? this.campaign.tag ?? 'Active';
  }
}

