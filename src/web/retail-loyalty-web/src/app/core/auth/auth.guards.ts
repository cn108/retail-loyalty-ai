import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';
import { Role } from './auth.models';

/** Requires any signed-in session. Sends anonymous visitors to sign-in. */
export const authGuard: CanActivateFn = async (_route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  await auth.ensureSession();

  return auth.isSignedIn()
    ? true
    : router.createUrlTree(['/sign-in'], { queryParams: { returnUrl: state.url } });
};

/** Keeps signed-in users away from sign-in and registration (KI-11). */
export const guestGuard: CanActivateFn = async () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  await auth.ensureSession();

  const user = auth.user();
  return auth.isSignedIn() && user !== null
    ? router.createUrlTree([auth.landingRoute(user)])
    : true;
};

/** Requires a signed-in session with one of the allowed roles. */
export const roleGuard = (allowed: readonly Role[]): CanActivateFn => async () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  await auth.ensureSession();

  if (!auth.isSignedIn()) {
    return router.createUrlTree(['/sign-in']);
  }

  const user = auth.user();
  const permitted = user !== null && allowed.some((role) => user.roles.includes(role));

  return permitted ? true : router.createUrlTree(['/forbidden']);
};
