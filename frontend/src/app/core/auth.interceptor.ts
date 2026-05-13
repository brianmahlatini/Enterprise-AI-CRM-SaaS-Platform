import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const token = localStorage.getItem('crm.accessToken');
  const tenantId = localStorage.getItem('crm.tenantId');

  let headers = request.headers;
  if (token) {
    headers = headers.set('Authorization', `Bearer ${token}`);
  }

  if (tenantId) {
    headers = headers.set('X-Tenant-Id', tenantId);
  }

  return next(request.clone({ headers }));
};

