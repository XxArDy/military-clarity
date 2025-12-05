import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./features/campaigns/campaign-list/campaign-list.component').then(m => m.CampaignListComponent)
  },
  {
    path: 'campaigns/:id',
    loadComponent: () => import('./features/campaigns/campaign-details/campaign-details.component').then(m => m.CampaignDetailsComponent)
  },
  {
    path: 'my-campaigns',
    loadComponent: () => import('./features/campaigns/my-campaigns/my-campaigns.component').then(m => m.MyCampaignsComponent)
  },
  {
    path: 'admin',
    loadComponent: () => import('./features/admin/admin.component').then(m => m.AdminComponent)
  },
  {
    path: '**',
    redirectTo: ''
  }
];
