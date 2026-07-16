import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  inject,
  OnInit,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { filter, switchMap, tap } from 'rxjs';
import { TrackService } from '../services/track.service';
import {
  DistributionStatus,
  TrackDetailsResponse,
  TrackDistributionResponse,
  TrackStatus,
} from '../models/track.model';

@Component({
  selector: 'app-track-detail',
  imports: [CommonModule, RouterLink],
  templateUrl: './track-detail.html',
  styleUrl: './track-detail.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TrackDetail implements OnInit {
  private readonly trackService = inject(TrackService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  readonly track = signal<TrackDetailsResponse | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.route.paramMap
      .pipe(
        tap(() => {
          this.loading.set(true);
          this.error.set(null);
          this.track.set(null);
        }),
        filter((params) => !!params.get('id')),
        switchMap((params) => this.trackService.getTrackDetails(params.get('id')!)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (details) => {
          this.track.set(details);
          this.loading.set(false);
        },
        error: (err: unknown) => {
          this.error.set(this.resolveErrorMessage(err));
          this.loading.set(false);
        },
      });
  }

  retry(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.trackService
      .getTrackDetails(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (details) => {
          this.track.set(details);
          this.loading.set(false);
        },
        error: (err: unknown) => {
          this.error.set(this.resolveErrorMessage(err));
          this.loading.set(false);
        },
      });
  }

  getTrackStatusLabel(status: TrackStatus): string {
    switch (status) {
      case TrackStatus.Draft:
        return 'Draft';
      case TrackStatus.Submitted:
        return 'Submitted';
      case TrackStatus.Distributed:
        return 'Distributed';
      default:
        return 'Unknown';
    }
  }

  getTrackStatusClass(status: TrackStatus): string {
    switch (status) {
      case TrackStatus.Draft:
        return 'status-badge status-draft';
      case TrackStatus.Submitted:
        return 'status-badge status-submitted';
      case TrackStatus.Distributed:
        return 'status-badge status-distributed';
      default:
        return 'status-badge';
    }
  }

  getDistributionStatusLabel(status: DistributionStatus): string {
    switch (status) {
      case DistributionStatus.Pending:
        return 'Pending';
      case DistributionStatus.Live:
        return 'Live';
      case DistributionStatus.Rejected:
        return 'Rejected';
      default:
        return 'Unknown';
    }
  }

  getDistributionStatusClass(status: DistributionStatus): string {
    switch (status) {
      case DistributionStatus.Pending:
        return 'status-badge dist-pending';
      case DistributionStatus.Live:
        return 'status-badge dist-live';
      case DistributionStatus.Rejected:
        return 'status-badge dist-rejected';
      default:
        return 'status-badge';
    }
  }

  hasDistributions(distributions: TrackDistributionResponse[] | undefined): boolean {
    return !!distributions?.length;
  }

  private resolveErrorMessage(err: unknown): string {
    if (err instanceof HttpErrorResponse) {
      if (err.status === 404) {
        return 'Track not found';
      }
      if (typeof err.error === 'string' && err.error) {
        return err.error;
      }
      if (err.error?.title) {
        return err.error.title;
      }
      return err.message || 'Failed to load track details';
    }
    return 'Failed to load track details';
  }
}
