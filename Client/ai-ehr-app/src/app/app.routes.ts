import { Routes } from '@angular/router';
import { BookingPage } from './pages/booking/booking';
import { PatientDashboard } from './pages/patient/patient-dashboard';
import { AdminDashboard } from './pages/admin/admin-dashboard';
import { AdminDoctors } from './pages/admin/admin-doctors';

export const routes: Routes = [
  { path: '', redirectTo: 'book', pathMatch: 'full' },
  { path: 'book', component: BookingPage },
  { path: 'patient', component: PatientDashboard },
  { path: 'admin', component: AdminDashboard },
  { path: 'admin/doctors', component: AdminDoctors }
];
