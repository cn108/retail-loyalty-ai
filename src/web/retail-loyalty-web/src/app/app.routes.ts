import { Routes } from '@angular/router';
import { authGuard, guestGuard, roleGuard } from './core/auth/auth.guards';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'app' },
  {
    path: 'sign-in',
    title: 'Sign in | Retail Loyalty Intelligence Platform',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/sign-in-page').then((module) => module.SignInPage),
  },
  {
    path: 'register',
    title: 'Create a demo account | Retail Loyalty Intelligence Platform',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./features/auth/register-page').then((module) => module.RegisterPage),
  },
  {
    path: 'forbidden',
    title: 'Permission denied | Retail Loyalty Intelligence Platform',
    loadComponent: () =>
      import('./features/auth/forbidden-page').then((module) => module.ForbiddenPage),
  },
  {
    path: 'app',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/customer-shell').then((module) => module.CustomerShell),
    children: [
      {
        path: '',
        title: 'Overview | Retail Loyalty Intelligence Platform',
        loadComponent: () =>
          import('./features/customer/customer-home-page').then((module) => module.CustomerHomePage),
      },
    ],
  },
  {
    path: 'admin',
    canActivate: [roleGuard(['RetailerAdmin'])],
    loadComponent: () =>
      import('./layout/retailer-admin-shell').then((module) => module.RetailerAdminShell),
    children: [
      {
        path: '',
        title: 'Retailer workspace | Retail Loyalty Intelligence Platform',
        loadComponent: () =>
          import('./features/admin/retailer-workspace-page').then(
            (module) => module.RetailerWorkspacePage,
          ),
      },
    ],
  },
  {
    path: 'platform',
    canActivate: [roleGuard(['PlatformAdmin'])],
    loadComponent: () =>
      import('./layout/platform-admin-shell').then((module) => module.PlatformAdminShell),
    children: [
      {
        path: '',
        title: 'Platform status | Retail Loyalty Intelligence Platform',
        loadComponent: () =>
          import('./features/platform/platform-status-page').then(
            (module) => module.PlatformStatusPage,
          ),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
