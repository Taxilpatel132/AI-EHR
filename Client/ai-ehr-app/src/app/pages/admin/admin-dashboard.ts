import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AppointmentService, AdminStats, AdminAppointment, DoctorAdmin } from '../../services/appointment.service';

@Component({
  selector: 'app-admin-dashboard',
  imports: [DatePipe, FormsModule],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.scss'
})
export class AdminDashboard implements OnInit {
  private readonly api = inject(AppointmentService);

  stats = signal<AdminStats | null>(null);
  appointments = signal<AdminAppointment[]>([]);
  doctors = signal<DoctorAdmin[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  actionError = signal<string | null>(null);

  filterDate = '';
  filterDoctorId: number | null = null;
  filterStatus = '';

  // reschedule state
  reschedulingId: number | null = null;
  rescheduleDate = '';
  rescheduleTime = '';

  ngOnInit(): void {
    this.loadAll();
  }

  loadAll(): void {
    this.loading.set(true);
    this.error.set(null);
    this.api.getStats().subscribe(s => this.stats.set(s));
    this.api.getAdminDoctors().subscribe(d => this.doctors.set(d));
    this.loadAppointments();
  }

  loadAppointments(): void {
    this.api.getAdminAppointments({
      date: this.filterDate || undefined,
      doctorId: this.filterDoctorId ?? undefined,
      status: this.filterStatus || undefined
    }).subscribe({
      next: items => {
        this.appointments.set(items);
        this.loading.set(false);
        this.api.getStats().subscribe(s => this.stats.set(s));
      },
      error: () => {
        this.error.set('Could not load appointments.');
        this.loading.set(false);
      }
    });
  }

  act(id: number, action: 'approve' | 'reject' | 'complete' | 'cancel'): void {
    this.actionError.set(null);
    this.api.appointmentAction(id, action).subscribe({
      next: () => this.loadAll(),
      error: err => this.actionError.set(err?.error?.error ?? `Failed to ${action} appointment.`)
    });
  }

  startReschedule(a: AdminAppointment): void {
    this.reschedulingId = a.appointmentId;
    this.rescheduleDate = a.appointmentDate;
    this.rescheduleTime = (a.startTime || '').substring(0, 5);
    this.actionError.set(null);
  }

  submitReschedule(): void {
    if (this.reschedulingId === null || !this.rescheduleDate || !this.rescheduleTime) return;
    this.api.reschedule(this.reschedulingId, this.rescheduleDate, this.rescheduleTime).subscribe({
      next: () => {
        this.reschedulingId = null;
        this.loadAll();
      },
      error: err => {
        this.actionError.set(err?.error?.error ?? 'Reschedule failed.');
        this.reschedulingId = null;
      }
    });
  }

  canReschedule(a: AdminAppointment): boolean {
    return a.status === 'Pending' || a.status === 'Confirmed';
  }

  canApprove(a: AdminAppointment): boolean { return a.status === 'Pending'; }
  canReject(a: AdminAppointment): boolean { return a.status === 'Pending'; }
  canComplete(a: AdminAppointment): boolean { return a.status === 'Confirmed'; }
  canCancel(a: AdminAppointment): boolean {
    return a.status === 'Pending' || a.status === 'Confirmed';
  }
}
