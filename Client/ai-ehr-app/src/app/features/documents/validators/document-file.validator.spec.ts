import { describe, it, expect } from 'vitest';

import {
  validateDocumentFile,
  MAX_FILE_SIZE
} from './document-file.validator';

describe('Document File Validator', () => {

  it('should reject a missing file', () => {

    const result = validateDocumentFile(null);

    expect(result.isValid).toBe(false);

  });

  it('should reject an empty file', () => {

    const file = new File([], 'empty.pdf');

    const result = validateDocumentFile(file);

    expect(result.isValid).toBe(false);

  });

  it.each([
    'insurance.jpg',
    'insurance.jpeg',
    'insurance.png',
    'insurance.heic',
    'lab-report.pdf'
  ])('should accept extension: %s', (fileName) => {

    const file = new File(
      ['synthetic test content'],
      fileName
    );

    const result = validateDocumentFile(file);

    expect(result.isValid).toBe(true);

  });

  it('should accept uppercase extensions', () => {

    const file = new File(
      ['synthetic test content'],
      'REPORT.PDF'
    );

    const result = validateDocumentFile(file);

    expect(result.isValid).toBe(true);

  });

  it('should reject unsupported extensions', () => {

    const file = new File(
      ['sample text'],
      'notes.txt'
    );

    const result = validateDocumentFile(file);

    expect(result.isValid).toBe(false);

  });

  it('should reject a file without an extension', () => {

    const file = new File(
      ['sample content'],
      'document'
    );

    const result = validateDocumentFile(file);

    expect(result.isValid).toBe(false);

  });

  it('should accept exactly 20 MiB', () => {

    const file = new File(
      [new Uint8Array(MAX_FILE_SIZE)],
      'at-limit.png'
    );

    const result = validateDocumentFile(file);

    expect(result.isValid).toBe(true);

  });

  it('should reject a file exceeding 20 MiB', () => {

    const file = new File(
      [new Uint8Array(MAX_FILE_SIZE + 1)],
      'oversized.png'
    );

    const result = validateDocumentFile(file);

    expect(result.isValid).toBe(false);

  });

});