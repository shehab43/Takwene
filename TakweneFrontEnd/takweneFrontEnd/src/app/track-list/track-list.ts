import {
  ChangeDetectionStrategy,
  Component,
  computed,
  DestroyRef,
  inject,
  OnInit,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { Subject, debounceTime, distinctUntilChanged } from 'rxjs';
import { TrackService } from '../services/track.service';
import {
  TrackResponse,
  TrackStatus,
  PaginatedList,
  GetTracksParams,
} from '../models/track.model';

@Component({
  selector: 'app-track-list',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './track-list.html',
  styleUrl: './track-list.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TrackList implements OnInit {
  private readonly trackService = inject(TrackService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly genreSearch$ = new Subject<string>();

  readonly tracks = signal<TrackResponse[]>([]);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  readonly pageNumber = signal(1);
  readonly pageSize = signal(10);
  readonly pageCount = signal(0);
  readonly hasPreviousPage = signal(false);
  readonly hasNextPage = signal(false);

  readonly genreFilter = signal('');
  readonly statusFilter = signal('');

  readonly displayPageCount = computed(() => Math.max(this.pageCount(), 1));

  readonly statusOptions = computed(() => [
    { label: 'All', value: '' },
    { label: 'Draft', value: '0' },
    { label: 'Submitted', value: '1' },
    { label: 'Distributed', value: '2' },
  ]);

  ngOnInit(): void {
    this.genreSearch$
      .pipe(debounceTime(300), distinctUntilChanged(), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.pageNumber.set(1);
        this.loadTracks();
      });

    this.loadTracks();
  }

  loadTracks(): void {
    this.loading.set(true);
    this.error.set(null);

    const params: GetTracksParams = {
      pageNumber: this.pageNumber(),
      pageSize: this.pageSize(),
    };

    const genre = this.genreFilter().trim();
    if (genre) {
      params.genre = genre;
    }

    const status = this.statusFilter();
    if (status !== '') {
      params.status = Number(status) as TrackStatus;
    }

    this.trackService
      .getTracks(params)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result: PaginatedList<TrackResponse>) => {
          this.tracks.set(result.items);
          this.pageCount.set(result.pageCount);
          this.hasPreviousPage.set(result.hasPreviousPage);
          this.hasNextPage.set(result.hasNextPage);
          this.loading.set(false);
        },
        error: (err: unknown) => {
          this.error.set(this.resolveErrorMessage(err));
          this.loading.set(false);
        },
      });
  }

  onGenreChange(value: string): void {
    this.genreFilter.set(value);
    this.genreSearch$.next(value);
  }

  onStatusChange(value: string): void {
    this.statusFilter.set(value);
    this.onFilterChange();
  }

  onFilterChange(): void {
    this.pageNumber.set(1);
    this.loadTracks();
  }

  previousPage(): void {
    if (this.hasPreviousPage()) {
      this.pageNumber.update((p) => p - 1);
      this.loadTracks();
    }
  }

  nextPage(): void {
    if (this.hasNextPage()) {
      this.pageNumber.update((p) => p + 1);
      this.loadTracks();
    }
  }

  getStatusLabel(status: TrackStatus): string {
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

  getStatusClass(status: TrackStatus): string {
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

  private resolveErrorMessage(err: unknown): string {
    if (err instanceof HttpErrorResponse) {
      if (typeof err.error === 'string' && err.error) {
        return err.error;
      }
      if (err.error?.title) {
        return err.error.title;
      }
      return err.message || 'Failed to load tracks';
    }
    return 'Failed to load tracks';
  }
}
