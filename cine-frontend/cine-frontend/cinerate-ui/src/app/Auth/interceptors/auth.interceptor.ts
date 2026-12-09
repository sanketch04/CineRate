
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { switchMap } from 'rxjs';

import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const authService = inject(AuthService);

  // Only handle our backend API requests.
  const isApiRequest = req.url.startsWith('/api/');

  if (!isApiRequest) {
    return next(req);
  }

  // Browser sends HttpOnly authentication cookies automatically.
  const apiRequest = req.clone({
    withCredentials: true
  });

  // Safe HTTP methods do not require CSRF validation.
  const safeMethods = ['GET', 'HEAD', 'OPTIONS'];

  if (safeMethods.includes(req.method.toUpperCase())) {
    return next(apiRequest);
  }

  // Obtain CSRF token and attach it to unsafe requests.
  return authService.getCsrfToken().pipe(
    switchMap(token => {
      const csrfRequest = apiRequest.clone({
        setHeaders: {
          'X-CSRF-TOKEN': token
        }
      });

      return next(csrfRequest);
    })
  );
};
