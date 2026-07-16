import { Routes } from '@angular/router';
import { TrackList } from './track-list/track-list';

export const routes: Routes = [
  { path: 'track-list', component: TrackList },
  {
    path: 'tracks/:id',
    loadComponent: () => import('./track-detail/track-detail').then((m) => m.TrackDetail),
  },
  { path: '', redirectTo: 'track-list', pathMatch: 'full' },
  { path: '**', redirectTo: 'track-list' },
];