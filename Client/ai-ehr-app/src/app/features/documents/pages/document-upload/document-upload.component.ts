import {
  Component,
  DestroyRef,
  inject,
  signal
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import {
  HttpErrorResponse,
  HttpEventType
} from '@angular/common/http';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import { finalize } from 'rxjs';

import { DocumentService }
  from '../../services/document.service';

import {
  DOCUMENT_TYPES,
  RequestedDocumentType,
  DocumentUploadResponse
} from '../../models/document.model';

import {
  validateDocumentFile,
  ALLOWED_FILE_ACCEPT
} from '../../validators/document-file.validator';

@Component({
  selector: 'app-document-upload',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './document-upload.component.html',
  styleUrl: './document-upload.component.css'
})
export class DocumentUploadComponent {

  // Dependencies

  private readonly documentService =
    inject(DocumentService);

  private readonly destroyRef =
    inject(DestroyRef);

  // Constants

  readonly documentTypes = DOCUMENT_TYPES;

  readonly allowedFileAccept =
    ALLOWED_FILE_ACCEPT;

  // Form fields

  requestedType: RequestedDocumentType | '' = '';

  requestedPatientId = '';

  requestedAppointmentId = '';

  // Component state

  readonly selectedFile =
    signal<File | null>(null);

  readonly isDragging = signal(false);

  readonly isUploading = signal(false);

  readonly uploadProgress =
    signal<number | null>(null);

  readonly errorMessage = signal('');

  readonly uploadResult =
    signal<DocumentUploadResponse | null>(null);

  // File selection

  onFileSelected(event: Event): void {

    const input =
      event.target as HTMLInputElement;

    const file =
      input.files?.[0] ?? null;

    if (file) {
      this.selectFile(file);
    }

    // Allow the same file to be selected again

    input.value = '';
  }

  // Drag and drop

  onDragOver(event: DragEvent): void {

    event.preventDefault();

    if (!this.isUploading()) {
      this.isDragging.set(true);
    }
  }

  onDragLeave(event: DragEvent): void {

    event.preventDefault();

    this.isDragging.set(false);
  }

  onDrop(event: DragEvent): void {

    event.preventDefault();

    this.isDragging.set(false);

    if (this.isUploading()) {
      return;
    }

    const files = event.dataTransfer?.files;

    if (!files || files.length === 0) {
      return;
    }

    if (files.length > 1) {

      this.removeFile();

      this.errorMessage.set(
        'Please upload one document at a time.'
      );

      return;
    }

    this.selectFile(files[0]);
  }

  // Validate and select a document

  private selectFile(file: File): void {

    if (this.isUploading()) {
      return;
    }

    this.errorMessage.set('');
    this.uploadResult.set(null);
    this.uploadProgress.set(null);

    const validation =
      validateDocumentFile(file);

    if (!validation.isValid) {

      this.selectedFile.set(null);

      this.errorMessage.set(
        validation.error ?? 'Invalid file.'
      );

      return;
    }

    this.selectedFile.set(file);
  }

  // Remove the selected file

  removeFile(): void {

    if (this.isUploading()) {
      return;
    }

    this.selectedFile.set(null);
    this.errorMessage.set('');
    this.uploadProgress.set(null);
    this.uploadResult.set(null);
  }

  // Display readable file size

  formatFileSize(bytes: number): string {

    if (bytes < 1024) {
      return `${bytes} B`;
    }

    if (bytes < 1024 * 1024) {
      return `${(bytes / 1024).toFixed(2)} KiB`;
    }

    return `${
      (bytes / (1024 * 1024)).toFixed(2)
    } MiB`;
  }

  // Upload document

  upload(): void {

    if (this.isUploading()) {
      return;
    }

    const file = this.selectedFile();

    const validation =
      validateDocumentFile(file);

    if (!file || !validation.isValid) {

      this.errorMessage.set(
        validation.error ??
        'Please select a document.'
      );

      return;
    }

    this.errorMessage.set('');
    this.uploadResult.set(null);
    this.uploadProgress.set(0);
    this.isUploading.set(true);

    this.documentService.uploadDocument({

      file: file,

      source: 'StaffUpload',

      requestedType:
        this.requestedType || undefined,

      requestedPatientId:
        this.requestedPatientId.trim()
        || undefined,

      requestedAppointmentId:
        this.requestedAppointmentId.trim()
        || undefined

    })
    .pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => {
        this.isUploading.set(false);
      })

    )
    .subscribe({

      next: event => {

        // Upload progress event

        if (
          event.type ===
          HttpEventType.UploadProgress
        ) {

          if (event.total && event.total > 0) {

            const progress = Math.round(
              (event.loaded / event.total) * 100
            );

            this.uploadProgress.set(
              Math.min(progress, 100)
            );

          } else {

            this.uploadProgress.set(null);
          }
        }

        // Final backend response

        if (
          event.type === HttpEventType.Response
        ) {

          if (!event.body) {

            this.errorMessage.set(
              'The server returned an empty response.'
            );

            return;
          }

          this.uploadProgress.set(100);

          this.uploadResult.set(event.body);

          this.selectedFile.set(null);
        }
      },

      error: (error: HttpErrorResponse) => {

        this.uploadProgress.set(null);

        this.errorMessage.set(
          this.getErrorMessage(error)
        );
      }

    });
  }

  // Handle backend errors

  private getErrorMessage(
    error: HttpErrorResponse
  ): string {

    if (error.status === 0) {

      return 'Unable to connect to the server. ' +
        'Please check whether the API is running.';
    }

    if (
      typeof error.error?.message === 'string'
    ) {
      return error.error.message;
    }

    if (error.status === 413) {
      return 'File size cannot exceed 20 MiB.';
    }

    if (error.status === 400) {
      return 'Invalid document or upload information.';
    }

    if (error.status === 401) {
      return 'Please sign in before uploading.';
    }

    if (error.status === 403) {
      return 'You do not have permission to upload.';
    }

    if (error.status === 415) {
      return 'Unsupported document format.';
    }

    if (error.status >= 500) {
      return 'Document upload failed on the server.';
    }

    return 'An unexpected upload error occurred.';
  }
}