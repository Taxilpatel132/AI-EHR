export const MAX_FILE_SIZE = 20 * 1024 * 1024;

export const ALLOWED_EXTENSIONS = [
  '.jpg',
  '.jpeg',
  '.png',
  '.heic',
  '.pdf'
] as const;

export const ALLOWED_FILE_ACCEPT =
  ALLOWED_EXTENSIONS.join(',');

export interface FileValidationResult {
  isValid: boolean;
  error: string | null;
}

export function validateDocumentFile(
  file: File | null
): FileValidationResult {

  // Check whether a file was selected
  if (!file) {
    return {
      isValid: false,
      error: 'Please select a document.'
    };
  }

  // Check for empty files
  if (file.size === 0) {
    return {
      isValid: false,
      error: 'The selected file is empty.'
    };
  }

  // Check maximum file size
  if (file.size > MAX_FILE_SIZE) {
    return {
      isValid: false,
      error: 'File size cannot exceed 20 MiB.'
    };
  }

  // Extract the file extension
  const extensionIndex =
    file.name.lastIndexOf('.');

  const extension =
    extensionIndex >= 0
      ? file.name
          .substring(extensionIndex)
          .toLowerCase()
      : '';

  // Validate the extension
  const isSupported =
    ALLOWED_EXTENSIONS.some(
      allowed => allowed === extension
    );

  if (!isSupported) {
    return {
      isValid: false,
      error:
        'Only JPEG, PNG, HEIC and PDF files are supported.'
    };
  }

  // Basic frontend validation passed
  return {
    isValid: true,
    error: null
  };
}