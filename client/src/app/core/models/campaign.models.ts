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

export interface CampaignReportDto {
  id: string;
  title: string;
  description: string;
  imageUrl?: string;
  createdAt: string;
  isRequired: boolean;
  withdrawalId?: string;
}

export interface RafflePrizeForm {
  id?: string;
  prizeName: string;
  description: string;
  minimumAmount: number;
  imageUrl: string;
  imageFile: File | null;
}

export interface RafflePrizeFormData {
  id?: string;
  prizeName: string;
  description: string;
  minimumAmount: number;
  imageUrl: string;
}

export interface RafflePrizeRequest {
  id?: string;
  prizeName: string;
  prizeDescription: string | null;
  minimumAmount: number;
  imageUrl?: string;
}

export interface CreateCampaignFormData {
  title: string;
  description: string;
  targetAmount: number;
  currency: string;
  coverImageUrl: string;
  endsAt: string;
  cardNumber: string;
  raffles: RafflePrizeFormData[];
}

export interface CreateCampaignRequest {
  title: string;
  description: string;
  targetAmount: number;
  currency: string;
  coverImageUrl: string | null;
  endsAt: string | null;
  cardNumber: string | null;
  raffles: RafflePrizeRequest[] | null;
}

export interface UpdateCampaignRequest {
  title: string;
  description: string;
  targetAmount: number;
  currency: string;
  coverImageUrl: string | null;
  endsAt: string | null;
  cardNumber: string | null;
  raffles: RafflePrizeRequest[] | null;
}

export interface AddReportRequest {
  title: string;
  description: string;
  imageUrl?: string;
  withdrawalId?: string;
}

export interface CreateCampaignResponse {
  id: string;
}

export interface WithdrawFundsResponse {
  withdrawalId: string;
}

export interface CloseCampaignResponse {
  winnerParticipantId: string;
}

export interface UploadImageResponse {
  url: string;
}

