import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AppointmentService, DoctorAdmin, AvailabilityRow } from '../../services/appointment.service';

const DAY_NAMES = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];

@Component({
  selector: 'app-admin-doctors',
  imports: [FormsModule],
  templateUrl: './admin-doctors.html',
  styleUrl: './admin-doctors.scss'
})
export class AdminDoctors implements OnInit {
  private readonly api = inject(AppointmentService);

  readonly dayNames = DAY_NAMES;
  doctors = signal<DoctorAdmin[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);

  showForm = signal(false);
  editingId: number | null = null;
  form = { doctorName: '', specialization: '', email: '', phoneNumber: '', isActive: true };

  // availability editor
  availDoctor: DoctorAdmin | null = null;
  availRows = signal<AvailabilityRow[]>([]);
  availDays: number[] = [];
  availStart = '10:00';
  availEnd = '17:00';
  availDuration = 30;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.api.getAdminDoctors().subscribe({
      next: d => { this.doctors.set(d); this.loading.set(false); },
      error: () => { this.error.set('Could not load doctors.'); this.loading.set(false); }
    });
  }

  openAdd(): void {
    this.editingId = null;
    this.form = { doctorName: '', specialization: '', email: '', phoneNumber: '', isActive: true };
    this.showForm.set(true);
  }

  openEdit(d: DoctorAdmin): void {
    this.editingId = d.doctorId;
    this.form = {
      doctorName: d.doctorName,
      specialization: d.specialization,
      email: d.email ?? '',
      phoneNumber: d.phoneNumber ?? '',
      isActive: d.isActive
    };
    this.showForm.set(true);
  }

  save(): void {
    this.error.set(null);
    const payload = {
      doctorName: this.form.doctorName,
      specialization: this.form.specialization,
      email: this.form.email || undefined,
      phoneNumber: this.form.phoneNumber || undefined,
      isActive: this.form.isActive
    };
    const req = this.editingId === null
      ? this.api.createDoctor(payload)
      : this.api.updateDoctor(this.editingId, payload);

    req.subscribe({
      next: () => {
        this.showForm.set(false);
        this.success.set(this.editingId === null ? 'Doctor added.' : 'Doctor updated.');
        this.load();
      },
      error: err => this.error.set(err?.error?.error ?? 'Save failed.')
    });
  }

  remove(d: DoctorAdmin): void {
    if (!confirm(`Delete ${d.doctorName}? This cannot be undone.`)) return;
    this.api.deleteDoctor(d.doctorId).subscribe({
      next: () => { this.success.set(`${d.doctorName} deleted.`); this.load(); },
      error: err => this.error.set(err?.error?.error ?? 'Delete failed.')
    });
  }

  toggleActive(d: DoctorAdmin): void {
    this.api.updateDoctor(d.doctorId, {
      doctorName: d.doctorName,
      specialization: d.specialization,
      email: d.email ?? undefined,
      phoneNumber: d.phoneNumber ?? undefined,
      isActive: !d.isActive
    }).subscribe({ next: () => this.load() });
  }

  openAvailability(d: DoctorAdmin): void {
    this.availDoctor = d;
    this.availDays = [];
    this.api.getAvailability(d.doctorId).subscribe(rows => {
      this.availRows.set(rows);
      // prefill from first window
      if (rows.length) {
        this.availStart = rows[0].startTime.substring(0, 5);
        this.availEnd = rows[0].endTime.substring(0, 5);
        this.availDuration = rows[0].slotDurationMinutes;
        this.availDays = [...new Set(rows.filter(r => r.isAvailable).map(r => r.dayOfWeek))];
      }
    });
  }

  toggleDay(day: number): void {
    this.availDays = this.availDays.includes(day)
      ? this.availDays.filter(d => d !== day)
      : [...this.availDays, day].sort();
  }

  saveAvailability(): void {
    if (!this.availDoctor) return;
    this.api.setAvailability(this.availDoctor.doctorId, {
      days: this.availDays,
      startTime: this.availStart,
      endTime: this.availEnd,
      slotDurationMinutes: this.availDuration,
      isAvailable: true
    }).subscribe({
      next: () => {
        this.success.set('Availability updated.');
        this.error.set(null);
        this.availDoctor = null;
        this.load();
      },
      error: err => this.error.set(err?.error?.error ?? 'Could not save availability.')
    });
  }

  summarize(days: number[]): string {
    return days.map(d => this.dayNames[d]).join(', ');
  }
}
