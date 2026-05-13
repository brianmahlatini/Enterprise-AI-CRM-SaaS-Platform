import { createReducer, on } from '@ngrx/store';
import { createActionGroup, emptyProps, props } from '@ngrx/store';
import { Customer } from '../core/api-client';

export interface CrmState {
  customers: Customer[];
  selectedCustomerId: string | null;
  loading: boolean;
}

export const crmActions = createActionGroup({
  source: 'CRM',
  events: {
    'Load Customers': emptyProps(),
    'Load Customers Success': props<{ customers: Customer[] }>(),
    'Select Customer': props<{ customerId: string }>()
  }
});

export const initialState: CrmState = {
  customers: [],
  selectedCustomerId: null,
  loading: false
};

export const crmReducer = createReducer(
  initialState,
  on(crmActions.loadCustomers, (state) => ({ ...state, loading: true })),
  on(crmActions.loadCustomersSuccess, (state, { customers }) => ({ ...state, customers, loading: false })),
  on(crmActions.selectCustomer, (state, { customerId }) => ({ ...state, selectedCustomerId: customerId }))
);

