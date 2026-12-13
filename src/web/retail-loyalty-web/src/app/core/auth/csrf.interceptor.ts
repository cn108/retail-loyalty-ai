import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { CsrfTokenStore } from './csrf-token.store';

const stateChangingMethods = new Set(['POST', 'PUT', 'PATCH', 'DELETE']);

/**
 * Adds the anti-forgery header to requests that change state. The API validates
 * it for JSON endpoints, which is what stops cross-site request forgery.
 */
export const csrfInterceptor: HttpInterceptorFn = (request, next) => {
  if (!stateChangingMethods.has(request.method)) {
    return next(request);
  }

  const token = inject(CsrfTokenStore).token;
  if (!token) {
    return next(request);
  }

  return next(request.clone({ setHeaders: { 'X-CSRF-TOKEN': token } }));
};
