import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

import { TrackList } from './track-list';

describe('TrackList', () => {
  let component: TrackList;
  let fixture: ComponentFixture<TrackList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TrackList],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    fixture = TestBed.createComponent(TrackList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
