export interface Doctor {
  doctorId: number;
  doctorName: string;
  specialization: string;
  email?: string | null;
  phoneNumber?: string | null;
}

export interface Slot {
  startTime: string;
  endTime: string;
  durationMinutes: number;
  isAvailable: boolean;
}

export interface SlotsResponse {
  doctorId: number;
  doctorName: string;
  doctorSpecialization?: string;
  date: string;
  dayOfWeek: string;
  slots: Slot[];
}

export interface Patient {
  patientId: number;
  fullName: string;
  age: number;
  gender: string;
  phoneNumber: string;
  email?: string | null;
}

export type AppointmentStatus =
  'Pending' | 'Confirmed' | 'Rejected' | 'Completed' | 'Cancelled';

export interface Appointment {
  appointmentId: number;
  patientId: number;
  patientName?: string | null;
  doctorId: number;
  doctorName?: string | null;
  doctorSpecialization?: string | null;
  appointmentDate: string;
  startTime: string;
  endTime: string;
  reasonForVisit?: string | null;
  status: AppointmentStatus | string;
  createdAt?: string;
}
