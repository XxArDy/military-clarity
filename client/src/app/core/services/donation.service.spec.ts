import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { DonationService } from './donation.service';
import { CreateDonationRequest, LiqPayForm } from '../models/donation.models';
import { environment } from '../../../environments/environment';

describe('DonationService', () => {
  let service: DonationService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [DonationService]
    });

    service = TestBed.inject(DonationService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    if (httpMock) {
      httpMock.verify();
    }
    TestBed.resetTestingModule();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('createPayment', () => {
    it('should create a payment and return LiqPay form', () => {
      const donationRequest: CreateDonationRequest = {
        campaignId: 'campaign-id',
        amount: 1000,
        currency: 'UAH',
        isAnonymous: false,
        payerEmail: 'donor@example.com',
        payerName: 'Donor Name'
      };

      const mockResponse: LiqPayForm = {
        data: 'encoded-data',
        signature: 'signature',
        checkoutUrl: 'https://www.liqpay.ua/api/checkout'
      };

      service.createPayment(donationRequest).subscribe(response => {
        expect(response.data).toBe('encoded-data');
        expect(response.signature).toBe('signature');
        expect(response.checkoutUrl).toBe('https://www.liqpay.ua/api/checkout');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/donations`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual(donationRequest);
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockResponse);
    });

    it('should create anonymous donation', () => {
      const donationRequest: CreateDonationRequest = {
        campaignId: 'campaign-id',
        amount: 500,
        currency: 'UAH',
        isAnonymous: true
      };

      const mockResponse: LiqPayForm = {
        data: 'encoded-data',
        signature: 'signature',
        checkoutUrl: 'https://www.liqpay.ua/api/checkout'
      };

      service.createPayment(donationRequest).subscribe(response => {
        expect(response).toBeDefined();
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/donations`);
      expect(req.request.body.isAnonymous).toBe(true);
      req.flush(mockResponse);
    });
  });
});

