import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { AppointmentService } from '../../services/appointment.service';
import { DemoPatientService } from '../../services/demo-patient.service';
import { Appointment } from '../../models/appointment.models';

@Component({
  selector: 'app-patient-dashboard',
  imports: [DatePipe],
  templateUrl: './patient-dashboard.html',
  styleUrl: './patient-dashboard.scss'
})
export class PatientDashboard implements OnInit {
  private readonly api = inject(AppointmentService);
  protected readonly demoPatient = inject(DemoPatientService);

  appointments = signal<Appointment[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  tab = signal<'upcoming' | 'past'>('upcoming');

  upcoming = computed(() =>
    this.appointments().filter(a =>
      (a.status === 'Pending' || a.status === 'Confirmed')
      && new Date(a.appointmentDate) >= this.startOfToday()));

  past = computed(() =>
    this.appointments().filter(a => !this.upcoming().includes(a)));

  ngOnInit(): void {
    this.demoPatient.ensure().subscribe({
      next: () => this.load(),
      error: () => this.error.set('Could not load the demo patient.')
    });
  }

  load(): void {
    const patientId = this.demoPatient.patient()?.patientId;
    if (!patientId) return;
    this.loading.set(true);
    this.error.set(null);
    this.api.getMyAppointments(patientId).subscribe({
      next: items => {
        this.appointments.set(items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load your appointments. Is the API running?');
        this.loading.set(false);
      }
    });
  }

  private startOfToday(): Date {
    const d = new Date();
    d.setHours(0, 0, 0, 0);
    return d;
  }
}
