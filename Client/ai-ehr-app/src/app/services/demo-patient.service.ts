import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, of, shareReplay, tap, throwError } from 'rxjs';
import { environment } from '../../environments/environment';

export interface DemoPatient {
  patientId: number;
  fullName: string;
  age: number;
  gender: string;
  phoneNumber: string;
  email?: string | null;
  patientCode: string;
}

@Injectable({ providedIn: 'root' })
export class DemoPatientService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/api`;

  readonly patient = signal<DemoPatient | null>(null);
  readonly name = computed(() => this.patient()?.fullName ?? 'Preya');
  readonly code = computed(() => this.patient()?.patientCode ?? 'P001');

  private request$: Observable<DemoPatient> | null = null;

  ensure(): Observable<DemoPatient> {
    const current = this.patient();
    if (current) return of(current);

    this.request$ ??= this.http.get<DemoPatient>(`${this.base}/patients/demo`).pipe(
      tap(patient => this.patient.set(patient)),
      catchError(err => {
        this.request$ = null;
        return throwError(() => err);
      }),
      shareReplay({ bufferSize: 1, refCount: true })
    );
    return this.request$;
  }
}
