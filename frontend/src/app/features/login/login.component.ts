import { NgIf } from '@angular/common';
import { Component, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ApiClient } from '../../core/api-client';

@Component({
  standalone: true,
  selector: 'crm-login',
  imports: [NgIf, ReactiveFormsModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  template: `
    <main class="grid min-h-screen grid-cols-1 bg-cloud lg:grid-cols-[1fr_420px]">
      <section class="flex items-center px-8 py-10 lg:px-16">
        <div class="max-w-3xl">
          <p class="text-sm font-bold uppercase tracking-wide text-mint">Enterprise AI CRM</p>
          <h1 class="mt-4 text-4xl font-extrabold leading-tight text-ink lg:text-6xl">Pipeline, customers, billing, and AI work in one tenant-safe CRM.</h1>
          <div class="mt-10 grid gap-4 md:grid-cols-3">
            <div class="rounded-lg border border-slate-200 bg-white p-5">
              <p class="text-3xl font-bold text-coral">84</p>
              <p class="mt-2 text-sm text-steel">AI-qualified leads</p>
            </div>
            <div class="rounded-lg border border-slate-200 bg-white p-5">
              <p class="text-3xl font-bold text-mint">$428k</p>
              <p class="mt-2 text-sm text-steel">Open pipeline</p>
            </div>
            <div class="rounded-lg border border-slate-200 bg-white p-5">
              <p class="text-3xl font-bold text-amber">12</p>
              <p class="mt-2 text-sm text-steel">Team alerts</p>
            </div>
          </div>
        </div>
      </section>
      <section class="flex items-center border-l border-slate-200 bg-white px-8 py-10">
        <div class="w-full">
          <div class="grid grid-cols-2 gap-2 rounded-lg border border-slate-200 bg-cloud p-1">
            <button mat-button type="button" [class.bg-white]="mode() === 'register'" (click)="mode.set('register')">Sign up</button>
            <button mat-button type="button" [class.bg-white]="mode() === 'login'" (click)="mode.set('login')">Sign in</button>
          </div>

          <form *ngIf="mode() === 'register'" [formGroup]="registerForm" (ngSubmit)="register()" class="mt-8">
            <h2 class="text-2xl font-bold text-ink">Create workspace</h2>
            <div class="mt-8 grid gap-4">
              <mat-form-field appearance="outline">
                <mat-label>Company</mat-label>
                <input matInput formControlName="companyName">
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Workspace slug</mat-label>
                <input matInput formControlName="slug">
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Owner name</mat-label>
                <input matInput formControlName="ownerName">
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Owner email</mat-label>
                <input matInput type="email" formControlName="ownerEmail">
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Password</mat-label>
                <input matInput type="password" formControlName="password">
              </mat-form-field>
              <button mat-flat-button color="primary" type="submit" [disabled]="registerForm.invalid">Create workspace</button>
            </div>
          </form>

          <form *ngIf="mode() === 'login'" [formGroup]="form" (ngSubmit)="submit()" class="mt-8">
            <h2 class="text-2xl font-bold text-ink">Sign in</h2>
            <div class="mt-8 grid gap-4">
              <mat-form-field appearance="outline">
                <mat-label>Workspace</mat-label>
                <input matInput formControlName="tenantSlug">
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Email</mat-label>
                <input matInput type="email" formControlName="email">
              </mat-form-field>
              <mat-form-field appearance="outline">
                <mat-label>Password</mat-label>
                <input matInput type="password" formControlName="password">
              </mat-form-field>
              <button mat-flat-button color="primary" type="submit" [disabled]="form.invalid">Sign in</button>
            </div>
          </form>
        </div>
      </section>
    </main>
  `
})
export class LoginComponent {
  readonly mode = signal<'register' | 'login'>('register');

  readonly form = this.fb.nonNullable.group({
    tenantSlug: ['demo', Validators.required],
    email: ['owner@example.com', [Validators.required, Validators.email]],
    password: ['Password123!', Validators.required]
  });

  readonly registerForm = this.fb.nonNullable.group({
    companyName: ['Demo CRM Ltd', Validators.required],
    slug: ['demo', Validators.required],
    ownerName: ['Demo Owner', Validators.required],
    ownerEmail: ['owner@example.com', [Validators.required, Validators.email]],
    password: ['Password123!', Validators.required]
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly api: ApiClient,
    private readonly router: Router
  ) {}

  submit(): void {
    if (this.form.invalid) {
      return;
    }

    this.api.login(this.form.getRawValue()).subscribe((result) => {
      localStorage.setItem('crm.accessToken', result.accessToken);
      localStorage.setItem('crm.refreshToken', result.refreshToken);
      localStorage.setItem('crm.tenantId', result.tenantId);
      void this.router.navigateByUrl('/');
    });
  }

  register(): void {
    if (this.registerForm.invalid) {
      return;
    }

    this.api.registerCompany(this.registerForm.getRawValue()).subscribe((result) => {
      localStorage.setItem('crm.accessToken', result.accessToken);
      localStorage.setItem('crm.refreshToken', result.refreshToken);
      localStorage.setItem('crm.tenantId', result.tenantId);
      void this.router.navigateByUrl('/');
    });
  }
}
