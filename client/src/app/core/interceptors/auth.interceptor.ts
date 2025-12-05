import { Injectable, inject } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { catchError, switchMap, filter, take } from 'rxjs/operators';
import { AuthService } from '../services/auth.service';
import { AuthResponse } from '../models/auth.models';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  private readonly authService = inject(AuthService);
  private isRefreshing = false;
  private refreshTokenSubject: BehaviorSubject<boolean | null> = new BehaviorSubject<
    boolean | null
  >(null);

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<any> {
    const clonedRequest = req.clone({
      withCredentials: true,
    });

    return next.handle(clonedRequest).pipe(
      catchError((error: HttpErrorResponse) => {
        const isAuthEndpoint =
          req.url.includes('/api/auth/login') ||
          req.url.includes('/api/auth/register') ||
          req.url.includes('/api/auth/refresh');

        if (error.status === 401 && !this.isRefreshing && !isAuthEndpoint) {
          return this.handle401Error(req, next);
        }

        return throwError(() => error);
      })
    );
  }

  private handle401Error(request: HttpRequest<any>, next: HttpHandler): Observable<any> {
    if (!this.isRefreshing) {
      this.isRefreshing = true;
      this.refreshTokenSubject.next(null);

      return this.authService.refreshToken().pipe(
        switchMap((user: AuthResponse['user']) => {
          this.isRefreshing = false;
          this.refreshTokenSubject.next(true);
          const retryRequest = request.clone({
            withCredentials: true,
          });
          return next.handle(retryRequest);
        }),
        catchError((err: HttpErrorResponse) => {
          this.isRefreshing = false;
          this.refreshTokenSubject.next(null);
          this.authService.logout().subscribe();
          return throwError(() => err);
        })
      );
    } else {
      return this.refreshTokenSubject.pipe(
        filter((token: boolean | null): token is boolean => token !== null),
        take(1),
        switchMap(() => {
          const retryRequest = request.clone({
            withCredentials: true,
          });   
          return next.handle(retryRequest);
        })
      );
    }
  }
}
