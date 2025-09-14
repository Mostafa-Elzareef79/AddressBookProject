import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddEditViewDepartmentComponent } from './add-edit-view-department.component';

describe('AddEditViewDepartmentComponent', () => {
  let component: AddEditViewDepartmentComponent;
  let fixture: ComponentFixture<AddEditViewDepartmentComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddEditViewDepartmentComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddEditViewDepartmentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
