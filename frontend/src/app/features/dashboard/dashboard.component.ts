import { Component, OnInit, signal } from '@angular/core';
import { NgFor, NgIf } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatSidenav, MatSidenavModule } from '@angular/material/sidenav';
import { MatTableModule } from '@angular/material/table';
import { ApiClient, Customer, LeadScoreResult } from '../../core/api-client';

@Component({
  standalone: true,
  selector: 'crm-dashboard',
  imports: [
    NgFor,
    NgIf,
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressBarModule,
    MatSidenavModule,
    MatTableModule
  ],
  template: `
    <mat-sidenav-container class="h-screen bg-cloud">
      <mat-sidenav #drawer [mode]="isMobile() ? 'over' : 'side'" [opened]="!isMobile()" class="w-72 max-w-[86vw] border-r border-slate-200 bg-white">
        <div class="flex h-full flex-col px-5 py-6">
          <div class="flex items-center justify-between">
            <h1 class="text-xl font-extrabold text-ink">Enterprise CRM</h1>
            <button mat-icon-button type="button" class="lg:hidden" (click)="drawer.close()" aria-label="Close navigation">
              <mat-icon>close</mat-icon>
            </button>
          </div>
          <nav class="mt-8 grid gap-2">
            <button mat-button class="justify-start" [class.bg-white]="activeView() === 'dashboard'" (click)="setView('dashboard', drawer)">
              <mat-icon>dashboard</mat-icon>Dashboard
            </button>
            <button mat-button class="justify-start" [class.bg-white]="activeView() === 'customers'" (click)="setView('customers', drawer)">
              <mat-icon>groups</mat-icon>Customers
            </button>
            <button mat-button class="justify-start" [class.bg-white]="activeView() === 'pipeline'" (click)="setView('pipeline', drawer)">
              <mat-icon>account_tree</mat-icon>Pipeline
            </button>
            <button mat-button class="justify-start" [class.bg-white]="activeView() === 'ai'" (click)="setView('ai', drawer)">
              <mat-icon>smart_toy</mat-icon>AI Assistant
            </button>
            <button mat-button class="justify-start" [class.bg-white]="activeView() === 'billing'" (click)="setView('billing', drawer)">
              <mat-icon>payments</mat-icon>Billing
            </button>
          </nav>
          <div class="mt-auto border-t border-slate-200 pt-4">
            <button mat-stroked-button color="warn" class="w-full justify-start" type="button" (click)="logout()">
              <mat-icon>logout</mat-icon>
              Logout
            </button>
          </div>
        </div>
      </mat-sidenav>

      <mat-sidenav-content>
        <header class="flex flex-col gap-4 border-b border-slate-200 bg-white px-4 py-4 sm:px-6 lg:flex-row lg:items-center lg:justify-between lg:px-8">
          <div class="flex items-center gap-3">
            <button mat-icon-button type="button" (click)="drawer.toggle()" class="lg:hidden" aria-label="Open navigation">
              <mat-icon>menu</mat-icon>
            </button>
            <div>
            <p class="text-sm font-semibold text-mint">Workspace overview</p>
              <h2 class="text-xl font-bold text-ink sm:text-2xl">{{ viewTitle() }}</h2>
            </div>
          </div>
          <div class="grid grid-cols-2 gap-2 sm:flex">
            <button mat-stroked-button color="primary" (click)="createCheckout('monthly')">
              <mat-icon>credit_card</mat-icon>
              Monthly
            </button>
            <button mat-flat-button color="primary" (click)="createCheckout('annual')">
              <mat-icon>workspace_premium</mat-icon>
              Annual
            </button>
          </div>
        </header>

        <main class="grid gap-5 p-4 sm:p-6 lg:p-8">
          <section *ngIf="activeView() === 'dashboard'" class="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
            <div class="rounded-lg border border-slate-200 bg-white p-5" *ngFor="let metric of metrics">
              <p class="text-sm font-semibold text-steel">{{ metric.label }}</p>
              <p class="mt-3 text-2xl font-extrabold text-ink sm:text-3xl">{{ metric.value }}</p>
              <p class="mt-2 text-sm text-mint">{{ metric.delta }}</p>
            </div>
          </section>

          <section *ngIf="activeView() === 'dashboard' || activeView() === 'customers'" class="grid gap-6 xl:grid-cols-[1fr_360px]">
            <div class="min-w-0 rounded-lg border border-slate-200 bg-white">
              <div class="flex flex-col gap-3 border-b border-slate-200 px-4 py-4 sm:flex-row sm:items-center sm:justify-between sm:px-5">
                <h3 class="text-lg font-bold text-ink">Customers</h3>
                <button mat-flat-button color="primary" (click)="createCustomer()">
                  <mat-icon>add</mat-icon>
                  Add
                </button>
              </div>
              <div class="overflow-x-auto">
              <table mat-table [dataSource]="customers()" class="min-w-[680px] w-full">
                <ng-container matColumnDef="companyName">
                  <th mat-header-cell *matHeaderCellDef>Company</th>
                  <td mat-cell *matCellDef="let customer">{{ customer.companyName }}</td>
                </ng-container>
                <ng-container matColumnDef="contactName">
                  <th mat-header-cell *matHeaderCellDef>Contact</th>
                  <td mat-cell *matCellDef="let customer">{{ customer.contactName }}</td>
                </ng-container>
                <ng-container matColumnDef="lifecycleStage">
                  <th mat-header-cell *matHeaderCellDef>Stage</th>
                  <td mat-cell *matCellDef="let customer">{{ customer.lifecycleStage }}</td>
                </ng-container>
                <ng-container matColumnDef="aiLeadScore">
                  <th mat-header-cell *matHeaderCellDef>AI Score</th>
                  <td mat-cell *matCellDef="let customer">
                    <div class="flex items-center gap-3">
                      <span class="w-8 font-bold">{{ customer.aiLeadScore }}</span>
                      <mat-progress-bar class="w-28" mode="determinate" [value]="customer.aiLeadScore"></mat-progress-bar>
                    </div>
                  </td>
                </ng-container>
                <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
                <tr mat-row *matRowDef="let row; columns: displayedColumns;" (click)="selectedCustomer.set(row)"></tr>
              </table>
              </div>
            </div>

            <aside class="rounded-lg border border-slate-200 bg-white p-5">
              <h3 class="text-lg font-bold text-ink">AI lead assistant</h3>
              <form [formGroup]="leadForm" class="mt-5 grid gap-4">
                <mat-form-field appearance="outline">
                  <mat-label>Lead notes</mat-label>
                  <textarea matInput rows="6" formControlName="notes"></textarea>
                </mat-form-field>
                <button mat-flat-button color="primary" type="button" [disabled]="!selectedCustomer()" (click)="scoreLead()">
                  <mat-icon>auto_awesome</mat-icon>
                  Score lead
                </button>
              </form>
              <div *ngIf="leadScore()" class="mt-5 rounded-lg border border-slate-200 bg-cloud p-4">
                <p class="text-4xl font-extrabold text-mint">{{ leadScore()?.score }}</p>
                <p class="mt-3 text-sm text-steel">{{ leadScore()?.rationale }}</p>
                <p class="mt-3 text-sm font-semibold text-ink">{{ leadScore()?.recommendedNextStep }}</p>
              </div>
            </aside>
          </section>

          <section *ngIf="activeView() === 'pipeline'" class="grid gap-4 lg:grid-cols-3">
            <div class="rounded-lg border border-slate-200 bg-white p-5" *ngFor="let column of pipelineColumns">
              <div class="flex items-center justify-between">
                <h3 class="text-lg font-bold text-ink">{{ column.name }}</h3>
                <span class="text-sm font-semibold text-steel">{{ column.deals.length }}</span>
              </div>
              <div class="mt-4 grid gap-3">
                <button type="button" class="rounded-lg border border-slate-200 bg-cloud p-4 text-left" *ngFor="let deal of column.deals">
                  <p class="font-bold text-ink">{{ deal.title }}</p>
                  <p class="mt-1 text-sm text-steel">{{ deal.customer }}</p>
                  <p class="mt-3 text-sm font-bold text-mint">{{ deal.value }}</p>
                </button>
              </div>
            </div>
          </section>

          <section *ngIf="activeView() === 'ai'" class="grid gap-6 lg:grid-cols-[1fr_380px]">
            <div class="rounded-lg border border-slate-200 bg-white p-5">
              <h3 class="text-lg font-bold text-ink">AI recommendations</h3>
              <div class="mt-4 grid gap-3">
                <div class="rounded-lg border border-slate-200 bg-cloud p-4" *ngFor="let recommendation of aiRecommendations">
                  <p class="font-bold text-ink">{{ recommendation.title }}</p>
                  <p class="mt-2 text-sm text-steel">{{ recommendation.body }}</p>
                </div>
              </div>
            </div>
            <aside class="rounded-lg border border-slate-200 bg-white p-5">
              <h3 class="text-lg font-bold text-ink">Meeting summary demo</h3>
              <p class="mt-3 text-sm text-steel">Decision: proceed with security review. Risk: procurement timeline. Next action: send implementation plan by Friday.</p>
            </aside>
          </section>

          <section *ngIf="activeView() === 'billing'" class="grid gap-4 lg:grid-cols-2">
            <div class="rounded-lg border border-slate-200 bg-white p-5">
              <h3 class="text-lg font-bold text-ink">Monthly plan</h3>
              <p class="mt-3 text-4xl font-extrabold text-ink">$50</p>
              <p class="mt-2 text-sm text-steel">Per month for local test subscriptions.</p>
              <button class="mt-5" mat-flat-button color="primary" (click)="createCheckout('monthly')">
                <mat-icon>credit_card</mat-icon>
                Start monthly
              </button>
            </div>
            <div class="rounded-lg border border-slate-200 bg-white p-5">
              <h3 class="text-lg font-bold text-ink">Annual plan</h3>
              <p class="mt-3 text-4xl font-extrabold text-ink">$500</p>
              <p class="mt-2 text-sm text-steel">Uses your configured Stripe annual price ID.</p>
              <button class="mt-5" mat-flat-button color="primary" (click)="createCheckout('annual')">
                <mat-icon>workspace_premium</mat-icon>
                Start annual
              </button>
            </div>
          </section>
        </main>
      </mat-sidenav-content>
    </mat-sidenav-container>
  `
})
export class DashboardComponent implements OnInit {
  readonly activeView = signal<'dashboard' | 'customers' | 'pipeline' | 'ai' | 'billing'>('dashboard');
  readonly displayedColumns = ['companyName', 'contactName', 'lifecycleStage', 'aiLeadScore'];
  readonly customers = signal<Customer[]>([]);
  readonly selectedCustomer = signal<Customer | null>(null);
  readonly leadScore = signal<LeadScoreResult | null>(null);
  readonly isMobile = signal(window.matchMedia('(max-width: 1023px)').matches);
  readonly metrics = [
    { label: 'Pipeline', value: '$428k', delta: '+18% this month' },
    { label: 'Win rate', value: '31%', delta: '+4.2 pts' },
    { label: 'AI qualified', value: '84', delta: '+16 leads' },
    { label: 'MRR', value: '$24.8k', delta: '+9% net expansion' }
  ];
  readonly pipelineColumns = [
    {
      name: 'Qualified',
      deals: [
        { title: 'Security automation rollout', customer: 'Northstar Robotics', value: '$82k' },
        { title: 'Regional CRM migration', customer: 'HelioGrid Energy', value: '$64k' }
      ]
    },
    {
      name: 'Proposal',
      deals: [
        { title: 'Enterprise support expansion', customer: 'Atlas Finance', value: '$120k' },
        { title: 'AI insights pilot', customer: 'Cobalt Health', value: '$38k' }
      ]
    },
    {
      name: 'Negotiation',
      deals: [
        { title: 'Annual platform subscription', customer: 'Vertex Supply', value: '$210k' }
      ]
    }
  ];
  readonly aiRecommendations = [
    {
      title: 'Prioritize Northstar Robotics',
      body: 'High intent signals and budget approval make this the strongest account for a same-week technical discovery call.'
    },
    {
      title: 'Send Atlas Finance procurement packet',
      body: 'The deal is in proposal stage and likely blocked by vendor approval. Send security, compliance, and billing documents.'
    },
    {
      title: 'Follow up on stale discovery leads',
      body: 'Three opportunities have no logged activity this week. Trigger an email sequence and assign next-step owners.'
    }
  ];

  readonly leadForm = this.fb.nonNullable.group({
    notes: ['Interested in annual rollout, has budget approval, wants security review.', Validators.required]
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly api: ApiClient,
    private readonly router: Router
  ) {
    window.matchMedia('(max-width: 1023px)').addEventListener('change', (event) => {
      this.isMobile.set(event.matches);
    });
  }

  ngOnInit(): void {
    this.loadCustomers();
  }

  setView(view: 'dashboard' | 'customers' | 'pipeline' | 'ai' | 'billing', drawer: MatSidenav): void {
    this.activeView.set(view);
    if (this.isMobile()) {
      void drawer.close();
    }
  }

  viewTitle(): string {
    const titles = {
      dashboard: 'Revenue command center',
      customers: 'Customer management',
      pipeline: 'Sales pipeline',
      ai: 'AI assistant',
      billing: 'Billing and subscriptions'
    };
    return titles[this.activeView()];
  }

  loadCustomers(): void {
    this.api.getCustomers().subscribe({
      next: (customers) => this.customers.set(customers),
      error: () => this.customers.set(this.demoCustomers())
    });
  }

  createCustomer(): void {
    this.api.createCustomer({
      companyName: 'Northstar Robotics',
      contactName: 'Avery Stone',
      email: 'avery@northstar.example',
      lifecycleStage: 'Qualified'
    }).subscribe({
      next: (customer) => this.customers.update((items) => [customer, ...items]),
      error: () => this.customers.update((items) => [this.demoCustomers()[0], ...items])
    });
  }

  scoreLead(): void {
    const customer = this.selectedCustomer();
    if (!customer || this.leadForm.invalid) {
      return;
    }

    this.api.scoreLead(customer.id, this.leadForm.getRawValue().notes).subscribe({
      next: (score) => this.leadScore.set(score),
      error: () => this.leadScore.set({
        score: 82,
        rationale: 'Strong buying signals, clear budget, and near-term implementation timeline.',
        recommendedNextStep: 'Send security package and book technical discovery.'
      })
    });
  }

  createCheckout(planCode: 'monthly' | 'annual'): void {
    this.api.createCheckout(planCode).subscribe((result) => {
      window.location.href = result.url;
    });
  }

  logout(): void {
    localStorage.removeItem('crm.accessToken');
    localStorage.removeItem('crm.refreshToken');
    localStorage.removeItem('crm.tenantId');
    void this.router.navigateByUrl('/login');
  }

  private demoCustomers(): Customer[] {
    return [
      {
        id: 'demo-1',
        companyName: 'Northstar Robotics',
        contactName: 'Avery Stone',
        email: 'avery@northstar.example',
        lifecycleStage: 'Qualified',
        aiLeadScore: 82
      },
      {
        id: 'demo-2',
        companyName: 'HelioGrid Energy',
        contactName: 'Mira Patel',
        email: 'mira@heliogrid.example',
        lifecycleStage: 'Proposal',
        aiLeadScore: 74
      },
      {
        id: 'demo-3',
        companyName: 'Atlas Finance',
        contactName: 'Jon Bell',
        email: 'jon@atlas.example',
        lifecycleStage: 'Discovery',
        aiLeadScore: 61
      }
    ];
  }
}
