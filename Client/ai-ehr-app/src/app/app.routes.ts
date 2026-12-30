import { Routes } from '@angular/router';

export const routes: Routes = [

  {
    path: 'documents',

    loadChildren: () =>
      import(
        './features/documents/documents.routes'
      ).then(
        m => m.DOCUMENT_ROUTES
      )
  },

  {
    path: '',
    redirectTo: 'documents/upload',
    pathMatch: 'full'
  }

];