export type DocumentSource =
  | 'PatientIntake'
  | 'StaffUpload';

export type DocumentType =
  | 'Unknown'
  | 'InsuranceCard'
  | 'PhotoId'
  | 'LabReport'
  | 'OutsideNote';

export type RequestedDocumentType =
  Exclude<DocumentType, 'Unknown'>;

export type DocumentStatus =
  | 'Received'
  | 'Ocr'
  | 'Classified'
  | 'Extracted'
  | 'Linked'
  | 'InReview'
  | 'Filed'
  | 'Rejected';

export interface DocumentUploadRequest {
  file: File;
  source: DocumentSource;
  requestedType?: RequestedDocumentType;
  requestedPatientId?: string;
  requestedAppointmentId?: string;
  intakeSessionId?: string;
}

export interface DocumentUploadResponse {
  documentId: string;
  fileName: string;
  contentType: string;
  fileSizeBytes: number;
  source: DocumentSource;
  requestedType: DocumentType | null;
  detectedType: DocumentType;
  status: DocumentStatus;
  createdAtUtc: string;
}

export const DOCUMENT_SOURCES: {
  value: DocumentSource;
  label: string;
}[] = [
  {
    value: 'StaffUpload',
    label: 'Staff Upload'
  },
  {
    value: 'PatientIntake',
    label: 'Patient Intake'
  }
];

export const DOCUMENT_TYPES: {
  value: RequestedDocumentType;
  label: string;
}[] = [
  {
    value: 'InsuranceCard',
    label: 'Insurance Card'
  },
  {
    value: 'PhotoId',
    label: 'Photo Identification'
  },
  {
    value: 'LabReport',
    label: 'Laboratory Report'
  },
  {
    value: 'OutsideNote',
    label: 'Outside Clinical Note'
  }
];