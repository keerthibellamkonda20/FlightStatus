import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { FlightStatusResult } from '../models/flight-status-result.model';

@Injectable({ providedIn: 'root' })
export class FlightStatusService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5000';

  getStatus(flightNumber: string, date: string): Observable<FlightStatusResult> {
    const params = new URLSearchParams({
      flightNumber,
      date
    });

    return this.http.get<FlightStatusResult>(`${this.baseUrl}/flights/status?${params.toString()}`);
  }
}
