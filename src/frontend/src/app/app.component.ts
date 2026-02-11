import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  accountsFile: File | null = null;
  locationsFile: File | null = null;
  loading = false;
  responseJson = '';
  errorMessage = '';
  private apiUrl = '/api/import/upload';

  constructor(private http: HttpClient) {}

  onAccountsSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.accountsFile = input.files?.[0] ?? null;
  }

  onLocationsSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.locationsFile = input.files?.[0] ?? null;
  }

  submit(): void {
    this.errorMessage = '';
    this.responseJson = '';
    if (!this.accountsFile || !this.locationsFile) {
      this.errorMessage = 'Please select both accounts and locations CSV files.';
      return;
    }
    this.loading = true;
    const formData = new FormData();
    formData.append('accountsFile', this.accountsFile);
    formData.append('locationsFile', this.locationsFile);
    this.http.post<unknown>(this.apiUrl, formData).subscribe({
      next: (res) => {
        this.responseJson = JSON.stringify(res, null, 2);
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = err?.error?.message || err?.message || 'Request failed.';
        this.responseJson = err?.error ? JSON.stringify(err.error, null, 2) : '';
        this.loading = false;
      }
    });
  }
}
