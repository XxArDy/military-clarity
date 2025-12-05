import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, BehaviorSubject, throwError, of } from 'rxjs';
import { tap, catchError, switchMap, take, filter, map } from 'rxjs/operators';
import { TranslateService } from '@ngx-translate/core';
import { environment } from '../../../environments/environment';
import { AuthResponse, LoginRequest, RegisterRequest } from '../models/auth.models';
import { translateAuthError } from '../utils/auth-error-translator';
import { hasRole as checkRole } from '../utils/role-helper';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiBaseUrl;

  private currentUserSubject = new BehaviorSubject<AuthResponse['user'] | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();
  private isRefreshing = false;

  constructor() {
    this.initializeAuth();
  }

  private initializeAuth(): void {
    this.getCurrentUser().subscribe({
      next: (user) => {
        if (user) {
          console.log('[AuthService] User authenticated:', user.email);
          this.currentUserSubject.next(user);
        } else {
          this.currentUserSubject.next(null);
        }
      },
      error: (error) => {
        console.error('[AuthService] Failed to get current user:', error.status, error.message);
        if (error.status !== 401) {
          this.currentUserSubject.next(null);
        } else {
          console.log('[AuthService] Attempting to refresh token...');
          this.refreshToken().subscribe({
            next: (refreshed) => {
              if (refreshed) {
                console.log('[AuthService] Token refreshed successfully');
                this.currentUserSubject.next(refreshed);
              } else {
                console.warn('[AuthService] Token refresh returned no user');
                this.currentUserSubject.next(null);
              }
            },
            error: (refreshError) => {
              console.error('[AuthService] Token refresh failed:', refreshError);
              this.currentUserSubject.next(null);
            },
          });
        }
      },
    });
  }

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http
      .post<{
        user: {
          userId: string;
          email: string;
          displayName?: string;
          role: string;
        };
        accessToken: string;
      }>(`${this.apiUrl}/api/auth/register`, request, {
        withCredentials: true,
      })
      .pipe(
        map((response) => ({
          user: {
            id: response.user.userId,
            email: response.user.email,
            displayName: response.user.displayName,
            role: response.user.role,
          },
          accessToken: response.accessToken,
        })),
        tap((response) => {
          this.currentUserSubject.next(response.user);
        }),
        catchError(this.handleError)
      );
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<{
        user: {
          userId: string;
          email: string;
          displayName?: string;
          role: string;
        };
        accessToken: string;
      }>(`${this.apiUrl}/api/auth/login`, request, {
        withCredentials: true,
      })
      .pipe(
        map((response) => ({
          user: {
            id: response.user.userId,
            email: response.user.email,
            displayName: response.user.displayName,
            role: response.user.role,
          },
          accessToken: response.accessToken,
        })),
        tap((response) => {
          this.currentUserSubject.next(response.user);
        }),
        catchError(this.handleError)
      );
  }

  logout(): Observable<any> {
    return this.http
      .post(
        `${this.apiUrl}/api/auth/logout`,
        {},
        {
          withCredentials: true,
        }
      )
      .pipe(
        tap(() => {
          this.currentUserSubject.next(null);
        }),
        catchError(() => {
          this.currentUserSubject.next(null);
          return of(null);
        })
      );
  }

  getCurrentUser(): Observable<AuthResponse['user']> {
    return this.http
      .get<{
        id: string;
        email: string;
        displayName?: string;
        phoneNumber?: string;
        role: string;
      }>(`${this.apiUrl}/api/auth/me`, {
        withCredentials: true,
      })
      .pipe(
        map((response) => ({
          id: response.id,
          email: response.email,
          displayName: response.displayName,
          role: response.role,
        })),
        catchError(this.handleError)
      );
  }

  refreshToken(): Observable<AuthResponse['user']> {
    if (this.isRefreshing) {
      return this.currentUser$.pipe(
        filter((user): user is AuthResponse['user'] => user !== null),
        take(1)
      );
    }

    this.isRefreshing = true;
    return this.http
      .post<{
        user: {
          userId: string;
          email: string;
          displayName?: string;
          role: string;
        };
        accessToken: string;
      }>(
        `${this.apiUrl}/api/auth/refresh`,
        {},
        {
          withCredentials: true,
        }
      )
      .pipe(
        map((response) => ({
          user: {
            id: response.user.userId,
            email: response.user.email,
            displayName: response.user.displayName,
            role: response.user.role,
          },
          accessToken: response.accessToken,
        })),
        tap((response) => {
          this.currentUserSubject.next(response.user);
          this.isRefreshing = false;
        }),
        catchError((error) => {
          this.isRefreshing = false;
          this.currentUserSubject.next(null);
          console.error('[AuthService] Refresh token failed:', error);
          return throwError(() => error);
        }),
        switchMap((response) => of(response.user))
      );
  }

  isAuthenticated(): boolean {
    return this.currentUserSubject.value !== null;
  }

  getCurrentUserValue(): AuthResponse['user'] | null {
    return this.currentUserSubject.value;
  }

  isAdmin(): boolean {
    const user = this.currentUserSubject.value;
    return user?.role === 'Admin' || user?.role === '2';
  }

  isCreator(): boolean {
    const user = this.currentUserSubject.value;
    return user?.role === 'Creator' || user?.role === '1';
  }

  isCreator$(): Observable<boolean> {
    return this.currentUser$.pipe(
      map((user) => user?.role === 'Creator' || user?.role === '1' || false)
    );
  }

  isUser(): boolean {
    const user = this.currentUserSubject.value;
    return (
      user?.role === 'Creator' || user?.role === 'Donor' || user?.role === '1' || user?.role === '0'
    );
  }

  hasRole(role: string): boolean {
    return checkRole(this.currentUserSubject.value, role);
  }

  private handleError = (error: HttpErrorResponse): Observable<never> => {
    if (error.status === 401) {
      this.currentUserSubject.next(null);
    }
    return throwError(() => error);
  };

  parseAuthError(err: any, translateService: TranslateService, isRegister: boolean): string {
    let errorMsg = '';

    if (err.error?.error) {
      const backendError = err.error.error;
      errorMsg = translateAuthError(backendError, translateService);
    } else if (err.error?.errors && Array.isArray(err.error.errors)) {
      errorMsg = err.error.errors
        .map((e: string) => translateAuthError(e, translateService))
        .join(', ');
    }

    if (!errorMsg) {
      errorMsg = isRegister
        ? translateService.instant('auth.registerError')
        : translateService.instant('auth.loginError');
    }

    return errorMsg;
  }
}
