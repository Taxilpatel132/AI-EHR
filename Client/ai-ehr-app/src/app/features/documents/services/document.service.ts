import { Injectable, inject } from '@angular/core';

import {
  HttpClient,
  HttpEvent
} from '@angular/common/http';

import { Observable } from 'rxjs';

import {
  DocumentUploadRequest,
  DocumentUploadResponse
} from '../models/document.model';

@Injectable({
  providedIn: 'root'
})
export class DocumentService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = '/api/documents';

  uploadDocument(
    request: DocumentUploadRequest
  ): Observable<HttpEvent<DocumentUploadResponse>> {

    const formData = new FormData();

    // Required fields

    formData.append(
      'File',
      request.file,
      request.file.name
    );

    formData.append(
      'Source',
      request.source
    );

    // Optional fields

    if (request.requestedType) {
      formData.append(
        'RequestedType',
        request.requestedType
      );
    }

    if (request.requestedPatientId?.trim()) {
      formData.append(
        'RequestedPatientId',
        request.requestedPatientId.trim()
      );
    }

    if (request.requestedAppointmentId?.trim()) {
      formData.append(
        'RequestedAppointmentId',
        request.requestedAppointmentId.trim()
      );
    }

    if (request.intakeSessionId?.trim()) {
      formData.append(
        'IntakeSessionId',
        request.intakeSessionId.trim()
      );
    }

    return this.http.post<DocumentUploadResponse>(
      `${this.apiUrl}/upload`,
      formData,
      {
        reportProgress: true,
        observe: 'events'
      }
    );
  }
}