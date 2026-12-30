import { TestBed } from '@angular/core/testing';

import {
  provideHttpClient,
  HttpEventType
} from '@angular/common/http';

import {
  provideHttpClientTesting,
  HttpTestingController
} from '@angular/common/http/testing';

import {
  describe,
  it,
  expect,
  beforeEach,
  afterEach
} from 'vitest';

import { DocumentService } from './document.service';

import {
  DocumentUploadResponse
} from '../models/document.model';

describe('DocumentService', () => {

  let service: DocumentService;
  let httpMock: HttpTestingController;

  beforeEach(() => {

    TestBed.configureTestingModule({
      providers: [
        DocumentService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(DocumentService);

    httpMock = TestBed.inject(
      HttpTestingController
    );

  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should create the service', () => {

    expect(service).toBeTruthy();

  });

  it('should send a multipart POST request', () => {

    const file = new File(
      ['synthetic content'],
      'insurance.png',
      { type: 'image/png' }
    );

    service.uploadDocument({
      file,
      source: 'StaffUpload'
    }).subscribe();

    const request = httpMock.expectOne(
      '/api/documents/upload'
    );

    expect(request.request.method).toBe('POST');

    expect(
      request.request.body
    ).toBeInstanceOf(FormData);

    const body =
      request.request.body as FormData;

    expect(body.get('File')).toBeInstanceOf(File);

    expect(body.get('Source')).toBe('StaffUpload');

    expect(body.has('RequestedType')).toBe(false);

    expect(
      request.request.reportProgress
    ).toBe(true);

    request.flush(null);

  });

  it('should include optional document metadata', () => {

    const file = new File(
      ['synthetic content'],
      'insurance.png'
    );

    service.uploadDocument({
      file,
      source: 'PatientIntake',
      requestedType: 'InsuranceCard',
      requestedPatientId: 'P-TEST-001',
      requestedAppointmentId: 'A-TEST-001',
      intakeSessionId: 'INT-TEST-001'
    }).subscribe();

    const request = httpMock.expectOne(
      '/api/documents/upload'
    );

    const body =
      request.request.body as FormData;

    expect(
      body.get('RequestedType')
    ).toBe('InsuranceCard');

    expect(
      body.get('RequestedPatientId')
    ).toBe('P-TEST-001');

    expect(
      body.get('RequestedAppointmentId')
    ).toBe('A-TEST-001');

    expect(
      body.get('IntakeSessionId')
    ).toBe('INT-TEST-001');

    request.flush(null);

  });

  it('should receive the successful upload response', () => {

    const file = new File(
      ['synthetic content'],
      'insurance.png'
    );

    const mockResponse: DocumentUploadResponse = {
      documentId: 'test-document-001',
      fileName: 'insurance.png',
      contentType: 'image/png',
      fileSizeBytes: file.size,
      source: 'StaffUpload',
      requestedType: null,
      detectedType: 'Unknown',
      status: 'Received',
      createdAtUtc: '2026-12-29T05:00:00Z'
    };

    let receivedResponse:
      DocumentUploadResponse | null = null;

    service.uploadDocument({
      file,
      source: 'StaffUpload'
    }).subscribe(event => {

      if (event.type === HttpEventType.Response) {
        receivedResponse = event.body;
      }

    });

    const request = httpMock.expectOne(
      '/api/documents/upload'
    );

    request.flush(mockResponse, {
      status: 201,
      statusText: 'Created'
    });

    expect(receivedResponse).toEqual(mockResponse);

  });

});