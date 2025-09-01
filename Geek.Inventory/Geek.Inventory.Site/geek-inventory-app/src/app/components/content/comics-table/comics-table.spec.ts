import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ComicsTable } from './comics-table';

describe('ComicsTable', () => {
  let component: ComicsTable;
  let fixture: ComponentFixture<ComicsTable>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ComicsTable]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ComicsTable);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
