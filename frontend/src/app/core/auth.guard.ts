import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';

export const authGuard: CanActivateFn = () => {
  if (localStorage.getItem('crm.accessToken')) {
    return true;
  }

  return inject(Router).createUrlTree(['/login']);
};

