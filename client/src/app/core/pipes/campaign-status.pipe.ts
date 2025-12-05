import { Pipe, PipeTransform, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

@Pipe({
  name: 'campaignStatus',
  standalone: true,
})
export class CampaignStatusPipe implements PipeTransform {
  private readonly translate = inject(TranslateService);

  transform(status: string | number): string {
    const statusStr = typeof status === 'number' ? this.getStatusString(status) : status;
    const key = `campaigns.status.${statusStr.toLowerCase()}`;
    const translated = this.translate.instant(key);
    
    // Якщо переклад не знайдено, повертаємо оригінальний статус
    return translated !== key ? translated : statusStr;
  }

  private getStatusString(status: number): string {
    const statusMap: Record<number, string> = {
      0: 'Draft',
      1: 'Active',
      2: 'Completed',
      3: 'Closed',
      4: 'Cancelled',
    };
    return statusMap[status] || 'Unknown';
  }
}

