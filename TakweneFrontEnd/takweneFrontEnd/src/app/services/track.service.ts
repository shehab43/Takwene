import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';
import { GetTracksParams, PaginatedList, TrackDetailsResponse, TrackResponse } from '../models/track.model';

@Injectable({
  providedIn: 'root'
})
export class TrackService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/tracks`;

  getTracks(params?: GetTracksParams): Observable<PaginatedList<TrackResponse>> {
    let httpParams = new HttpParams();

    if (params?.artistId) {
      httpParams = httpParams.set('artistId', params.artistId);
    }
    if (params?.genre) {
      httpParams = httpParams.set('genre', params.genre);
    }
    if (params?.status !== undefined && params?.status !== null) {
      httpParams = httpParams.set('status', params.status.toString());
    }
    if (params?.pageNumber) {
      httpParams = httpParams.set('pageNumber', params.pageNumber.toString());
    }
    if (params?.pageSize) {
      httpParams = httpParams.set('pageSize', params.pageSize.toString());
    }

    return this.http.get<PaginatedList<TrackResponse>>(this.baseUrl, { params: httpParams });
  }

  getTrackDetails(id: string): Observable<TrackDetailsResponse> {
    return this.http.get<TrackDetailsResponse>(`${this.baseUrl}/${id}`);
  }
}
