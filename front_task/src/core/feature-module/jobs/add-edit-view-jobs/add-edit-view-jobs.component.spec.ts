import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddEditViewJobsComponent } from './add-edit-view-jobs.component';

describe('AddEditViewJobsComponent', () => {
  let component: AddEditViewJobsComponent;
  let fixture: ComponentFixture<AddEditViewJobsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddEditViewJobsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddEditViewJobsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
