import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { map } from 'rxjs';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.accessToken) {
    router.navigate(['/login']);
    return false;
  }

  if (auth.isTokenExpired) {
    return auth.refreshAccessToken().pipe(
      map(res => {
        if (res) return true;
        router.navigate(['/login']);
        return false;
      })
    );
  }

  return true;
};
