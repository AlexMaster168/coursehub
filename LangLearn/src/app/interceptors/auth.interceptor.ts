import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { switchMap, catchError, of, throwError } from 'rxjs';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const token = auth.accessToken;

  if (token) {
    req = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` }
    });
  }

  return next(req).pipe(
    catchError((error, caught) => {
      if (error.status === 401 && token) {
        return auth.refreshAccessToken().pipe(
          switchMap(newAuth => {
            if (newAuth) {
              const retryReq = req.clone({
                setHeaders: { Authorization: `Bearer ${newAuth.accessToken}` }
              });
              return next(retryReq);
            }
            return throwError(() => error);
          }),
          catchError(() => {
            auth.logout();
            return throwError(() => error);
          })
        );
      }
      return throwError(() => error);
    })
  );
};
