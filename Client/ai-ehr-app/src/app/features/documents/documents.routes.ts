import { Routes } from '@angular/router';

export const DOCUMENT_ROUTES: Routes = [

  {
    path: 'upload',

    loadComponent: () =>
      import(
        './pages/document-upload/document-upload.component'
      ).then(
        m => m.DocumentUploadComponent
      )
  }

];