import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { CampaignService } from './campaign.service';
import { CampaignDto } from '../models/campaign.models';
import { AuthService } from './auth.service';
import { of, BehaviorSubject, firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';

describe('CampaignService', () => {
  let service: CampaignService;
  let httpMock: HttpTestingController;
  let authServiceSpy: Partial<AuthService>;
  let currentUserSubject: BehaviorSubject<any>;

  beforeEach(() => {
    currentUserSubject = new BehaviorSubject({ id: 'user-1', email: 'test@test.com', role: 'Creator' });
    authServiceSpy = {
      isAuthenticated: () => false,
      isAdmin: () => false,
      currentUser$: currentUserSubject.asObservable()
    };

    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [
        CampaignService,
        { provide: AuthService, useValue: authServiceSpy as AuthService }
      ]
    });

    service = TestBed.inject(CampaignService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    if (httpMock) {
      httpMock.verify();
    }
    TestBed.resetTestingModule();
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('getAll', () => {
    it('should fetch all campaigns', () => {
      const mockCampaigns: CampaignDto[] = [
        {
          id: '1',
          title: 'Campaign 1',
          description: 'Description 1',
          targetAmount: 10000,
          currentAmount: 5000,
          currency: 'UAH',
          status: 'Active'
        }
      ];

      service.getAll().subscribe(campaigns => {
        expect(campaigns).toEqual(mockCampaigns);
        expect(campaigns.length).toBe(1);
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns`);
      expect(req.request.method).toBe('GET');
      req.flush(mockCampaigns);
    });
  });

  describe('getAllPaginated', () => {
    it('should fetch paginated campaigns', () => {
      const mockResponse = {
        items: [
          {
            id: '1',
            title: 'Campaign 1',
            description: 'Description 1',
            targetAmount: 10000,
            currentAmount: 5000,
            currency: 'UAH',
            status: 'Active'
          }
        ],
        pageNumber: 1,
        totalPages: 1,
        totalCount: 1,
        hasPreviousPage: false,
        hasNextPage: false
      };

      service.getAllPaginated(1, 10).subscribe(response => {
        expect(response.items.length).toBe(1);
        expect(response.pageNumber).toBe(1);
        expect(response.totalCount).toBe(1);
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns?page=1&pageSize=10`);
      expect(req.request.method).toBe('GET');
      req.flush(mockResponse);
    });
  });

  describe('getById', () => {
    it('should fetch campaign by id and normalize image URLs', () => {
      const mockCampaign: CampaignDto = {
        id: '1',
        title: 'Campaign 1',
        description: 'Description 1',
        targetAmount: 10000,
        currentAmount: 5000,
        currency: 'UAH',
        status: 'Active',
        coverImageUrl: '/uploads/image.jpg'
      };

      service.getById('1').subscribe(campaign => {
        expect(campaign.id).toBe('1');
        expect(campaign.coverImageUrl).toBe(`${environment.apiBaseUrl}/uploads/image.jpg`);
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns/1`);
      expect(req.request.method).toBe('GET');
      req.flush(mockCampaign);
    });

    it('should not normalize URLs that already start with http', () => {
      const mockCampaign: CampaignDto = {
        id: '1',
        title: 'Campaign 1',
        description: 'Description 1',
        targetAmount: 10000,
        currentAmount: 5000,
        currency: 'UAH',
        status: 'Active',
        coverImageUrl: 'https://example.com/image.jpg'
      };

      service.getById('1').subscribe(campaign => {
        expect(campaign.coverImageUrl).toBe('https://example.com/image.jpg');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns/1`);
      req.flush(mockCampaign);
    });
  });

  describe('getMyCampaigns', () => {
    it('should fetch user campaigns with credentials', () => {
      const mockCampaigns: CampaignDto[] = [
        {
          id: '1',
          title: 'My Campaign',
          description: 'Description',
          targetAmount: 10000,
          currentAmount: 5000,
          currency: 'UAH',
          status: 'Active'
        }
      ];

      service.getMyCampaigns().subscribe(campaigns => {
        expect(campaigns).toEqual(mockCampaigns);
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns/my`);
      expect(req.request.method).toBe('GET');
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockCampaigns);
    });
  });

  describe('createCampaign', () => {
    it('should create a new campaign', () => {
      const campaignData = {
        title: 'New Campaign',
        description: 'Description',
        targetAmount: 10000,
        currency: 'UAH',
        coverImageUrl: null,
        endsAt: null,
        cardNumber: null,
        raffles: null
      };

      const mockResponse = { id: 'new-campaign-id' };

      service.createCampaign(campaignData).subscribe(response => {
        expect(response.id).toBe('new-campaign-id');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual(campaignData);
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockResponse);
    });
  });

  describe('updateCampaign', () => {
    it('should update an existing campaign', () => {
      const campaignData = {
        title: 'Updated Campaign',
        description: 'Updated Description',
        targetAmount: 15000,
        currency: 'UAH',
        coverImageUrl: null,
        endsAt: null,
        cardNumber: null,
        raffles: null
      };

      service.updateCampaign('campaign-id', campaignData).subscribe(() => {
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns/campaign-id`);
      expect(req.request.method).toBe('PUT');
      expect(req.request.body).toEqual(campaignData);
      expect(req.request.withCredentials).toBe(true);
      req.flush(null);
    });
  });

  describe('calculateProgressPercentage', () => {
    it('should calculate progress percentage correctly', () => {
      expect(service.calculateProgressPercentage(5000, 10000)).toBe(50);
      expect(service.calculateProgressPercentage(0, 10000)).toBe(0);
      expect(service.calculateProgressPercentage(10000, 10000)).toBe(100);
      expect(service.calculateProgressPercentage(15000, 10000)).toBe(150);
    });

    it('should return 0 when target amount is 0', () => {
      expect(service.calculateProgressPercentage(1000, 0)).toBe(0);
    });
  });

  describe('getProgressBarWidth', () => {
    it('should return progress percentage when <= 100', () => {
      expect(service.getProgressBarWidth(50)).toBe(50);
      expect(service.getProgressBarWidth(100)).toBe(100);
    });

    it('should return 100 when progress > 100', () => {
      expect(service.getProgressBarWidth(150)).toBe(100);
    });
  });

  describe('canUserEditCampaign', () => {
    it('should return false when user is not authenticated', async () => {
      authServiceSpy.isAuthenticated = () => false;

      const campaign: CampaignDto = {
        id: '1',
        title: 'Campaign',
        description: 'Description',
        targetAmount: 10000,
        currentAmount: 5000,
        currency: 'UAH',
        status: 'Active',
        creatorId: 'user-1'
      };

      const canEdit = await firstValueFrom(service.canUserEditCampaign(campaign));
      expect(canEdit).toBe(false);
    });

    it('should return true when user is admin', async () => {
      authServiceSpy.isAuthenticated = () => true;
      authServiceSpy.isAdmin = () => true;

      const campaign: CampaignDto = {
        id: '1',
        title: 'Campaign',
        description: 'Description',
        targetAmount: 10000,
        currentAmount: 5000,
        currency: 'UAH',
        status: 'Active',
        creatorId: 'other-user'
      };

      const canEdit = await firstValueFrom(service.canUserEditCampaign(campaign));
      expect(canEdit).toBe(true);
    });

    it('should return true when user is the creator', async () => {
      authServiceSpy.isAuthenticated = () => true;
      authServiceSpy.isAdmin = () => false;
      currentUserSubject.next({ id: 'user-1', email: 'test@test.com', role: 'Creator' });

      const campaign: CampaignDto = {
        id: '1',
        title: 'Campaign',
        description: 'Description',
        targetAmount: 10000,
        currentAmount: 5000,
        currency: 'UAH',
        status: 'Active',
        creatorId: 'user-1'
      };

      const canEdit = await firstValueFrom(service.canUserEditCampaign(campaign));
      expect(canEdit).toBe(true);
    });

    it('should return false when user is not the creator', async () => {
      authServiceSpy.isAuthenticated = () => true;
      authServiceSpy.isAdmin = () => false;
      currentUserSubject.next({ id: 'user-2', email: 'test2@test.com', role: 'Donor' });

      const campaign: CampaignDto = {
        id: '1',
        title: 'Campaign',
        description: 'Description',
        targetAmount: 10000,
        currentAmount: 5000,
        currency: 'UAH',
        status: 'Active',
        creatorId: 'user-1'
      };

      const canEdit = await firstValueFrom(service.canUserEditCampaign(campaign));
      expect(canEdit).toBe(false);
    });
  });

  describe('closeCampaign', () => {
    it('should close a campaign', () => {
      const mockResponse = { winnerParticipantId: 'winner-id' };

      service.closeCampaign('campaign-id').subscribe(response => {
        expect(response.winnerParticipantId).toBe('winner-id');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns/campaign-id/close`);
      expect(req.request.method).toBe('POST');
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockResponse);
    });
  });

  describe('withdrawFunds', () => {
    it('should withdraw funds from campaign', () => {
      const mockResponse = { withdrawalId: 'withdrawal-id' };

      service.withdrawFunds('campaign-id', 5000).subscribe(response => {
        expect(response.withdrawalId).toBe('withdrawal-id');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns/campaign-id/withdraw`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual({ amount: 5000 });
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockResponse);
    });
  });

  describe('getCampaignReports', () => {
    it('should fetch campaign reports', () => {
      const mockReports = [
        {
          id: 'report-1',
          title: 'Report 1',
          description: 'Description',
          createdAt: '2024-01-01',
          isRequired: false
        }
      ];

      service.getCampaignReports('campaign-id').subscribe(reports => {
        expect(reports.length).toBe(1);
        expect(reports[0].id).toBe('report-1');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns/campaign-id/reports`);
      expect(req.request.method).toBe('GET');
      req.flush(mockReports);
    });
  });

  describe('addReport', () => {
    it('should add a report to campaign', () => {
      const reportData = {
        title: 'New Report',
        description: 'Report Description',
        imageUrl: 'https://example.com/image.jpg',
        withdrawalId: 'withdrawal-id'
      };

      const mockResponse = { id: 'report-id' };

      service.addReport('campaign-id', reportData).subscribe(response => {
        expect(response.id).toBe('report-id');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/campaigns/campaign-id/reports`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual(reportData);
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockResponse);
    });
  });
});

