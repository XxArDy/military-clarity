import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { CampaignDto } from '../../../../core/services/campaign.service';
import { PaginationComponent } from '../../../../core/components/pagination/pagination.component';
import { CampaignStatusPipe } from '../../../../core/pipes/campaign-status.pipe';

export interface PagedResult<T> {
  items: T[];
  page: number;
  totalPages: number;
  totalCount: number;
}

@Component({
  selector: 'app-admin-campaigns-table',
  standalone: true,
  imports: [CommonModule, TranslateModule, PaginationComponent, CampaignStatusPipe],
  templateUrl: './admin-campaigns-table.component.html',
  styleUrls: ['./admin-campaigns-table.component.css'],
})
export class AdminCampaignsTableComponent {
  @Input() campaignsPage!: PagedResult<CampaignDto>;
  @Input() loading = false;
  @Output() closeCampaign = new EventEmitter<string>();
  @Output() pageChange = new EventEmitter<number>();

  onCloseCampaign(campaignId: string): void {
    this.closeCampaign.emit(campaignId);
  }

  onPageChange(page: number): void {
    this.pageChange.emit(page);
  }

  trackByCampaignId = (_: number, campaign: CampaignDto) => campaign.id;
}

