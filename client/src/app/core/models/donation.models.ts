export interface CreateDonationRequest {
  campaignId: string;
  amount: number;
  currency: string;
  isAnonymous: boolean;
  payerEmail?: string;
  payerName?: string;
}

export interface LiqPayForm {
  data: string;
  signature: string;
  checkoutUrl: string;
}

