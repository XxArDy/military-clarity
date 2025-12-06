import { TestBed } from '@angular/core/testing';
import { of, firstValueFrom } from 'rxjs';
import { AdminFacadeService, PagedResult } from './admin-facade.service';
import { AdminService } from '../../../core/services/admin.service';
import { CampaignService } from '../../../core/services/campaign.service';
import { UserDto } from '../../../core/models/admin.models';
import { CampaignDto } from '../../../core/models/campaign.models';
import { describe, it, expect, beforeEach, afterEach, vi } from 'vitest';

describe('AdminFacadeService', () => {
  let service: AdminFacadeService;
  let adminServiceMock: {
    getAllUsers: ReturnType<typeof vi.fn>;
    verifyUser: ReturnType<typeof vi.fn>;
    blockUser: ReturnType<typeof vi.fn>;
    unblockUser: ReturnType<typeof vi.fn>;
    closeCampaign: ReturnType<typeof vi.fn>;
  };
  let campaignServiceMock: {
    getAllPaginated: ReturnType<typeof vi.fn>;
  };

  const mockUsers: UserDto[] = [
    { id: '1', email: 'user1@test.com', displayName: 'User One', role: 'User', isVerified: true, createdAt: '2024-01-01T00:00:00Z' },
    {
      id: '2',
      email: 'user2@test.com',
      displayName: 'User Two',
      role: 'Creator',
      isVerified: false,
      createdAt: '2024-01-02T00:00:00Z',
    },
    { id: '3', email: 'admin@test.com', displayName: 'Admin', role: 'Admin', isVerified: true, createdAt: '2024-01-03T00:00:00Z' },
  ];

  const mockCampaigns: CampaignDto[] = [
    {
      id: '1',
      title: 'Campaign One',
      status: 'Active',
      description: 'Test campaign',
      creatorId: '2',
      targetAmount: 1000,
      currentAmount: 500,
      currency: 'UAH',
      coverImageUrl: '',
      endsAt: '2024-12-31',
      rafflePrizes: [],
    },
    {
      id: '2',
      title: 'Campaign Two',
      status: 'Closed',
      description: 'Another campaign',
      creatorId: '2',
      targetAmount: 2000,
      currentAmount: 2000,
      currency: 'UAH',
      coverImageUrl: '',
      endsAt: '2024-11-30',
      rafflePrizes: [],
    },
  ];

  beforeEach(() => {
    adminServiceMock = {
      getAllUsers: vi.fn().mockReturnValue(of(mockUsers)),
      verifyUser: vi.fn().mockReturnValue(of(void 0)),
      blockUser: vi.fn().mockReturnValue(of(void 0)),
      unblockUser: vi.fn().mockReturnValue(of(void 0)),
      closeCampaign: vi.fn().mockReturnValue(of({ winnerParticipantId: 'winner-123' })),
    };

    campaignServiceMock = {
      getAllPaginated: vi.fn().mockReturnValue(
        of({ items: mockCampaigns, page: 1, totalPages: 1, totalCount: 2 })
      ),
    };

    TestBed.configureTestingModule({
      providers: [
        AdminFacadeService,
        { provide: AdminService, useValue: adminServiceMock },
        { provide: CampaignService, useValue: campaignServiceMock },
      ],
    });

    service = TestBed.inject(AdminFacadeService);
  });

  afterEach(() => {
    service.destroy();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('User Pagination', () => {
    it('should paginate users correctly with page size 10', async () => {
      const result = await firstValueFrom(service.usersPaged$);
      expect(result.items.length).toBeLessThanOrEqual(10);
      expect(result.page).toBe(1);
      expect(result.totalCount).toBe(3);
    });

    it('should filter users by email', async () => {
      service.setUsersSearch('user1');

      const result = await firstValueFrom(service.usersPaged$);
      expect(result.items.length).toBe(1);
      expect(result.items[0].email).toBe('user1@test.com');
      expect(result.totalCount).toBe(1);
    });

    it('should filter users by role', async () => {
      service.setUsersSearch('admin');

      const result = await firstValueFrom(service.usersPaged$);
      expect(result.items.length).toBe(1);
      expect(result.items[0].role).toBe('Admin');
    });

    it('should reset to page 1 when searching', async () => {
      service.goToUsersPage(2);
      service.setUsersSearch('test');

      const result = await firstValueFrom(service.usersPaged$);
      expect(result.page).toBe(1);
    });
  });

  describe('Campaign Pagination', () => {
    it('should paginate campaigns correctly', async () => {
      const result = await firstValueFrom(service.campaignsPaged$);
      expect(result.items.length).toBe(2);
      expect(result.page).toBe(1);
      expect(result.totalCount).toBe(2);
    });

    it('should filter campaigns by title', async () => {
      service.setCampaignsSearch('Campaign One');

      const result = await firstValueFrom(service.campaignsPaged$);
      expect(result.items.length).toBe(1);
      expect(result.items[0].title).toBe('Campaign One');
    });

    it('should filter campaigns by status', async () => {
      service.setCampaignsSearch('Closed');

      const result = await firstValueFrom(service.campaignsPaged$);
      expect(result.items.length).toBe(1);
      expect(result.items[0].status).toBe('Closed');
    });
  });

  describe('Admin Actions', () => {
    it('should call verifyUser on adminService', () => {
      service.verifyUser('user-123');

      expect(adminServiceMock.verifyUser).toHaveBeenCalledWith('user-123');
    });

    it('should call blockUser on adminService', () => {
      service.blockUser('user-456');

      expect(adminServiceMock.blockUser).toHaveBeenCalledWith('user-456');
    });

    it('should call unblockUser on adminService', () => {
      service.unblockUser('user-789');

      expect(adminServiceMock.unblockUser).toHaveBeenCalledWith('user-789');
    });

    it('should call closeCampaign on adminService', () => {
      service.closeCampaign('campaign-999');

      expect(adminServiceMock.closeCampaign).toHaveBeenCalledWith('campaign-999');
    });
  });

  describe('Reload Functionality', () => {
    it('should reload data when reload() is called', async () => {
      await firstValueFrom(service.usersPaged$);
      
      service.reload();
      
      await firstValueFrom(service.usersPaged$);
      
      expect(adminServiceMock.getAllUsers).toHaveBeenCalledTimes(2);
    });
  });
});
