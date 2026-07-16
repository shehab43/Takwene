import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter, ActivatedRoute, convertToParamMap } from '@angular/router';
import { of } from 'rxjs';

import { TrackDetail } from './track-detail';
import { DistributionStatus, TrackStatus } from '../models/track.model';

describe('TrackDetail', () => {
  let component: TrackDetail;
  let fixture: ComponentFixture<TrackDetail>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TrackDetail],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        {
          provide: ActivatedRoute,
          useValue: {
            paramMap: of(convertToParamMap({ id: '11111111-1111-1111-1111-111111111111' })),
            snapshot: {
              paramMap: convertToParamMap({ id: '11111111-1111-1111-1111-111111111111' }),
            },
          },
        },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(TrackDetail);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should map distribution status labels', () => {
    expect(component.getDistributionStatusLabel(DistributionStatus.Live)).toBe('Live');
    expect(component.getTrackStatusLabel(TrackStatus.Draft)).toBe('Draft');
  });
});
