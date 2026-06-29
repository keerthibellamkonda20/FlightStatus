import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { FlightStatusResult, UnifiedStatus } from './models/flight-status-result.model';
import { FlightStatusService } from './services/flight-status.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  private readonly flightStatusService = inject(FlightStatusService);

  protected flightNumber = 'SR101';
  protected date = new Date().toISOString().slice(0, 10);
  protected loading = false;
  protected error = '';
  protected result: FlightStatusResult | null = null;

  protected search(): void {
    this.error = '';
    this.result = null;

    const flightNumber = this.flightNumber.trim();
    if (!flightNumber || !this.date) {
      this.error = 'Flight number and date are required.';
      return;
    }

    this.loading = true;

    this.flightStatusService.getStatus(flightNumber, this.date).subscribe({
      next: result => {
        this.result = result;
        this.loading = false;
      },
      error: response => {
        this.error = response.error?.error ?? 'Unable to retrieve flight status.';
        this.loading = false;
      }
    });
  }

  protected statusClass(status: UnifiedStatus): string {
    return status.replace(/([a-z])([A-Z])/g, '$1-$2').toLowerCase();
  }

  protected formatDateTime(value?: string | null): string {
    if (!value) {
      return 'Not provided';
    }

    return new Intl.DateTimeFormat(undefined, {
      dateStyle: 'medium',
      timeStyle: 'short'
    }).format(new Date(value));
  }
}
