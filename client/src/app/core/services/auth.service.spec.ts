import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { AuthService } from './auth.service';
import { AuthResponse } from '../models/auth.models';
import { HttpErrorResponse } from '@angular/common/http';
import { environment } from '../../../environments/environment';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [AuthService]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
    
    const initReq = httpMock.match(`${environment.apiBaseUrl}/api/auth/me`);
    initReq.forEach(req => req.flush(null, { status: 401, statusText: 'Unauthorized' }));
  });

  afterEach(() => {
    httpMock.verify();
    TestBed.resetTestingModule();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
    const req = httpMock.match(`${environment.apiBaseUrl}/api/auth/me`);
    req.forEach(r => r.flush(null, { status: 401, statusText: 'Unauthorized' }));
  });

  describe('register', () => {
    it('should register a new user', () => {
      const registerRequest = {
        email: 'test@example.com',
        password: 'Password123!',
        displayName: 'Test User'
      };

      const mockResponse = {
        user: {
          userId: 'user-id',
          email: 'test@example.com',
          displayName: 'Test User',
          role: 'Donor'
        },
        accessToken: 'access-token'
      };

      service.register(registerRequest).subscribe(response => {
        expect(response.user.email).toBe('test@example.com');
        expect(response.user.id).toBe('user-id');
        expect(response.accessToken).toBe('access-token');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/register`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual(registerRequest);
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockResponse);
    });

    it('should handle registration errors', () => {
      const registerRequest = {
        email: 'test@example.com',
        password: 'Password123!'
      };

      service.register(registerRequest).subscribe({
        next: () => {
          throw new Error('should have failed');
        },
        error: (error: HttpErrorResponse) => {
          expect(error.status).toBe(400);
        }
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/register`);
      req.flush({ error: 'User already exists' }, { status: 400, statusText: 'Bad Request' });
    });
  });

  describe('login', () => {
    it('should login user', () => {
      const loginRequest = {
        email: 'test@example.com',
        password: 'Password123!'
      };

      const mockResponse = {
        user: {
          userId: 'user-id',
          email: 'test@example.com',
          displayName: 'Test User',
          role: 'Creator'
        },
        accessToken: 'access-token'
      };

      service.login(loginRequest).subscribe(response => {
        expect(response.user.email).toBe('test@example.com');
        expect(response.user.id).toBe('user-id');
        expect(response.accessToken).toBe('access-token');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/login`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual(loginRequest);
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockResponse);
    });

    it('should handle login errors', () => {
      const loginRequest = {
        email: 'test@example.com',
        password: 'WrongPassword'
      };

      service.login(loginRequest).subscribe({
        next: () => {
          throw new Error('should have failed');
        },
        error: (error: HttpErrorResponse) => {
          expect(error.status).toBe(401);
        }
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/login`);
      req.flush({ error: 'Invalid credentials' }, { status: 401, statusText: 'Unauthorized' });
    });
  });

  describe('logout', () => {
    it('should logout user', () => {
      service.logout().subscribe(() => {
        expect(service.getCurrentUserValue()).toBeNull();
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/logout`);
      expect(req.request.method).toBe('POST');
      expect(req.request.withCredentials).toBe(true);
      req.flush(null);
    });

    it('should clear user even if logout fails', () => {
      service.logout().subscribe(() => {
        expect(service.getCurrentUserValue()).toBeNull();
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/logout`);
      req.flush(null, { status: 500, statusText: 'Internal Server Error' });
    });
  });

  describe('getCurrentUser', () => {
    it('should fetch current user', () => {
      const mockUser = {
        id: 'user-id',
        email: 'test@example.com',
        displayName: 'Test User',
        role: 'Creator'
      };

      service.getCurrentUser().subscribe(user => {
        expect(user.id).toBe('user-id');
        expect(user.email).toBe('test@example.com');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/me`);
      expect(req.request.method).toBe('GET');
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockUser);
    });

    it('should handle 401 errors', () => {
      service.getCurrentUser().subscribe({
        next: () => {
          throw new Error('should have failed');
        },
        error: (error: HttpErrorResponse) => {
          expect(error.status).toBe(401);
        }
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/me`);
      req.flush(null, { status: 401, statusText: 'Unauthorized' });
    });
  });

  describe('refreshToken', () => {
    it('should refresh access token', () => {
      const mockResponse = {
        user: {
          userId: 'user-id',
          email: 'test@example.com',
          displayName: 'Test User',
          role: 'Creator'
        },
        accessToken: 'new-access-token'
      };

      service.refreshToken().subscribe(user => {
        expect(user.id).toBe('user-id');
        expect(user.email).toBe('test@example.com');
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/refresh`);
      expect(req.request.method).toBe('POST');
      expect(req.request.withCredentials).toBe(true);
      req.flush(mockResponse);
    });

    it('should handle refresh token errors', () => {
      service.refreshToken().subscribe({
        next: () => {
          throw new Error('should have failed');
        },
        error: (error: HttpErrorResponse) => {
          expect(error.status).toBe(401);
        }
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/refresh`);
      req.flush(null, { status: 401, statusText: 'Unauthorized' });
    });
  });

  describe('isAuthenticated', () => {
    it('should return false when user is null', () => {
      expect(service.isAuthenticated()).toBe(false);
    });

    it('should return true when user exists', () => {
      const mockUser = {
        id: 'user-id',
        email: 'test@example.com',
        role: 'Creator'
      };

      service.getCurrentUser().subscribe();
      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/me`);
      req.flush(mockUser);
      
      expect(service.isAuthenticated()).toBe(true);
    });
  });

  describe('isAdmin', () => {
    it('should return true for Admin role', () => {
      const mockUser = {
        id: 'user-id',
        email: 'admin@example.com',
        role: 'Admin'
      };
      
      service.getCurrentUser().subscribe();
      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/me`);
      req.flush(mockUser);
      
      expect(service.isAdmin()).toBe(true);
    });

    it('should return true for role "2"', () => {
      const mockUser = {
        id: 'user-id',
        email: 'admin@example.com',
        role: '2'
      };
      
      service.getCurrentUser().subscribe();
      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/me`);
      req.flush(mockUser);
      
      expect(service.isAdmin()).toBe(true);
    });

    it('should return false for non-admin roles', () => {
      const mockUser = {
        id: 'user-id',
        email: 'user@example.com',
        role: 'Creator'
      };
      
      service.getCurrentUser().subscribe();
      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/me`);
      req.flush(mockUser);
      
      expect(service.isAdmin()).toBe(false);
    });
  });

  describe('hasRole', () => {
    it('should return true for matching role', () => {
      const mockUser = {
        id: 'user-id',
        email: 'user@example.com',
        role: 'Creator'
      };
      
      service.getCurrentUser().subscribe();
      const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/auth/me`);
      req.flush(mockUser);
      
      expect(service.hasRole('Creator')).toBe(true);
    });

    it('should return false when user is null', () => {
      expect(service.hasRole('Creator')).toBe(false);
    });
  });
});

