export enum TrackStatus {
  Draft = 0,
  Submitted = 1,
  Distributed = 2
}

export enum DistributionStatus {
  Pending = 0,
  Live = 1,
  Rejected = 2
}

export interface TrackResponse {
  id: string;
  title: string;
  isr: string;
  genre: string;
  releaseDate: string;
  status: TrackStatus;
  artistId: string;
  artistName: string;
}

export interface TrackDistributionResponse {
  dspId: string;
  dspName: string;
  submittedAt: string;
  status: DistributionStatus;
}

export interface TrackDetailsResponse {
  id: string;
  title: string;
  isr: string;
  genre: string;
  releaseDate: string;
  status: TrackStatus;
  artistId: string;
  artistName: string;
  trackDistributions: TrackDistributionResponse[];
}

export interface PaginatedList<T> {
  items: T[];
  pageNumber: number;
  pageCount: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface GetTracksParams {
  artistId?: string;
  genre?: string;
  status?: TrackStatus;
  pageNumber?: number;
  pageSize?: number;
}
