import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateDonationRequest, LiqPayForm } from '../models/donation.models';

@Injectable({
  providedIn: 'root',
})
export class DonationService {
  private readonly http = inject(HttpClient);
  readonly apiUrl = environment.apiBaseUrl;

  createPayment(request: CreateDonationRequest): Observable<LiqPayForm> {
    return this.http.post<LiqPayForm>(`${this.apiUrl}/api/donations`, request, {
      withCredentials: true,
    });
  }
}
