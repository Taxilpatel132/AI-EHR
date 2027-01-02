import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AppointmentService } from '../../services/appointment.service';
import { DemoPatientService } from '../../services/demo-patient.service';
import { Doctor, Slot, SlotsResponse } from '../../models/appointment.models';

@Component({
  selector: 'app-booking',
  imports: [FormsModule],
  templateUrl: './booking.html',
  styleUrl: './booking.scss'
})
export class BookingPage implements OnInit {
  private readonly api = inject(AppointmentService);
  protected readonly demoPatient = inject(DemoPatientService);

  doctors = signal<Doctor[]>([]);
  slotsResponse = signal<SlotsResponse | null>(null);
  selectedSlot = signal<Slot | null>(null);

  doctorId: number | null = null;
  date = '';
  reasonForVisit = '';

  loadingSlots = signal(false);
  booking = signal(false);
  error = signal<string | null>(null);
  confirmation = signal<string | null>(null);

  ngOnInit(): void {
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 1);
    this.date = tomorrow.toISOString().slice(0, 10);

    this.demoPatient.ensure().subscribe({
      next: () => this.api.getDoctors().subscribe(d => this.doctors.set(d)),
      error: () => this.error.set('Could not load the demo patient.')
    });
  }

  loadSlots(): void {
    this.selectedSlot.set(null);
    this.confirmation.set(null);
    this.error.set(null);
    if (!this.doctorId || !this.date) return;
    this.loadingSlots.set(true);
    this.api.getSlots(this.doctorId, this.date).subscribe({
      next: res => {
        this.slotsResponse.set(res);
        this.loadingSlots.set(false);
      },
      error: () => {
        this.error.set('Could not load slots. Is the API running?');
        this.loadingSlots.set(false);
      }
    });
  }

  selectSlot(slot: Slot): void {
    if (slot.isAvailable) this.selectedSlot.set(slot);
  }

  confirmBooking(): void {
    const slot = this.selectedSlot();
    const res = this.slotsResponse();
    const patientId = this.demoPatient.patient()?.patientId;
    if (!slot || !res || !this.doctorId || !patientId) return;

    this.booking.set(true);
    this.error.set(null);
    this.confirmation.set(null);

    this.api.bookAppointment({
      patientId,
      doctorId: this.doctorId,
      appointmentDate: this.date,
      startTime: slot.startTime,
      reasonForVisit: this.reasonForVisit || undefined
    }).subscribe({
      next: appt => {
        this.booking.set(false);
        this.confirmation.set(
          `Appointment #${appt.appointmentId} requested with ${res.doctorName} on ${this.date} at ${slot.startTime}. Status: Pending — the clinic will confirm it shortly.`);
        this.loadSlots();
        this.selectedSlot.set(null);
        this.reasonForVisit = '';
      },
      error: err => {
        this.booking.set(false);
        this.error.set(err?.error?.error ?? 'Booking failed. The slot may have just been taken.');
        this.loadSlots();
      }
    });
  }
}
