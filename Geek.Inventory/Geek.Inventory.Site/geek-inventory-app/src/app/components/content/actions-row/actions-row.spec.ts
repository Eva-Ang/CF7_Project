import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ActionsRow } from './actions-row';

describe('ActionsRow', () => {
  let component: ActionsRow;
  let fixture: ComponentFixture<ActionsRow>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ActionsRow]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ActionsRow);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
