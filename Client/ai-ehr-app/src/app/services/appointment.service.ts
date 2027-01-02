import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Appointment, Doctor, Patient, SlotsResponse } from '../models/appointment.models';

export interface AdminStats {
  totalDoctors: number;
  totalAppointments: number;
  pending: number;
  confirmed: number;
  completed: number;
  cancelled: number;
}

export interface DoctorAdmin extends Doctor {
  isActive: boolean;
  email?: string | null;
  phoneNumber?: string | null;
  availabilityCount: number;
}

export interface AvailabilityRow {
  availabilityId: number;
  dayOfWeek: number;
  startTime: string;
  endTime: string;
  slotDurationMinutes: number;
  isAvailable: boolean;
}

export interface AdminAppointment extends Appointment {
  patientPhone?: string | null;
  doctorSpecialization?: string | null;
}

@Injectable({ providedIn: 'root' })
export class AppointmentService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/api`;

  // ---- public / patient ----
  getDoctors(): Observable<Doctor[]> {
    return this.http.get<Doctor[]>(`${this.base}/doctors`);
  }

  getSlots(doctorId: number, date: string): Observable<SlotsResponse> {
    return this.http.get<SlotsResponse>(`${this.base}/doctors/${doctorId}/slots`, {
      params: new HttpParams().set('date', date)
    });
  }

  bookAppointment(request: {
    patientId: number;
    doctorId: number;
    appointmentDate: string;
    startTime: string;
    reasonForVisit?: string;
  }): Observable<Appointment> {
    return this.http.post<Appointment>(`${this.base}/appointments`, request);
  }

  getMyAppointments(patientId: number): Observable<Appointment[]> {
    return this.http.get<Appointment[]>(`${this.base}/patients/${patientId}/appointments`);
  }

  // ---- admin ----
  getStats(): Observable<AdminStats> {
    return this.http.get<AdminStats>(`${this.base}/admin/stats`);
  }

  getAdminDoctors(): Observable<DoctorAdmin[]> {
    return this.http.get<DoctorAdmin[]>(`${this.base}/admin/doctors`);
  }

  createDoctor(d: {
    doctorName: string; specialization: string;
    email?: string; phoneNumber?: string; isActive?: boolean;
  }): Observable<DoctorAdmin> {
    return this.http.post<DoctorAdmin>(`${this.base}/admin/doctors`, d);
  }

  updateDoctor(id: number, d: {
    doctorName: string; specialization: string;
    email?: string; phoneNumber?: string; isActive?: boolean;
  }): Observable<DoctorAdmin> {
    return this.http.put<DoctorAdmin>(`${this.base}/admin/doctors/${id}`, d);
  }

  deleteDoctor(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/admin/doctors/${id}`);
  }

  getAvailability(doctorId: number): Observable<AvailabilityRow[]> {
    return this.http.get<AvailabilityRow[]>(`${this.base}/admin/doctors/${doctorId}/availability`);
  }

  setAvailability(doctorId: number, window: {
    days: number[]; startTime: string; endTime: string;
    slotDurationMinutes: number; isAvailable?: boolean;
  }): Observable<{ message: string }> {
    return this.http.put<{ message: string }>(
      `${this.base}/admin/doctors/${doctorId}/availability`, window);
  }

  getAdminAppointments(filters?: { date?: string; doctorId?: number; status?: string }): Observable<AdminAppointment[]> {
    let params = new HttpParams();
    if (filters?.date) params = params.set('date', filters.date);
    if (filters?.doctorId) params = params.set('doctorId', filters.doctorId);
    if (filters?.status) params = params.set('status', filters.status);
    return this.http.get<AdminAppointment[]>(`${this.base}/admin/appointments`, { params });
  }

  appointmentAction(id: number, action: 'approve' | 'reject' | 'complete' | 'cancel'): Observable<any> {
    return this.http.post(`${this.base}/admin/appointments/${id}/${action}`, {});
  }

  reschedule(id: number, appointmentDate: string, startTime: string): Observable<any> {
    return this.http.post(`${this.base}/admin/appointments/${id}/reschedule`,
      { appointmentDate, startTime });
  }
}
