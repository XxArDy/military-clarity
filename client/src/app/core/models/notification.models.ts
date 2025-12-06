export type CampaignProgressUpdate = {
  campaignId: string;
  currentAmount: number;
  targetAmount: number;
  donationCount?: number;
  progressPercentage?: number;
};

export type WinnerAlert = {
  campaignId: string;
  prizeName: string;
};

export type NotificationDto = {
  id: string;
  title: string;
  message: string;
  type: number;
  isRead: boolean;
  createdAt: string;
  campaignId?: string;
};

