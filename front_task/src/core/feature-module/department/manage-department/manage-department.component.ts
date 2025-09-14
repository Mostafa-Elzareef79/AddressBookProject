import { Component, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { DepartmentResponse, IdDepartmentModel } from '../../../../interfaces/department';
import { ToastrService } from 'ngx-toastr';
import { DepartmentService } from '../../../../services/department/department-service';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { AddEditViewDepartmentComponent } from '../add-edit-view-department/add-edit-view-department.component';
import { MatIconModule } from '@angular/material/icon';
import { deleteModel, DialogData } from '../../../../interfaces/common';
import { DialogComponent } from '../../Shared-comonent/dialog/dialog.component';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-manage-department',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatInputModule,
    MatFormFieldModule,
    MatIconModule
  ],
  templateUrl: './manage-department.component.html',
  styleUrls: ['./manage-department.component.css']
})
export class ManageDepartmentComponent implements OnInit {
subs=new Subscription();
  departments: DepartmentResponse[] = [];
  filtered: DepartmentResponse[] = [];
  searchForm!: FormGroup;

  constructor(
    private service: DepartmentService,
    private dialog: MatDialog,
    private toastr: ToastrService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
    this.searchForm = this.fb.group({
      searchText: ['']
    });
    this.searchForm.get('searchText')?.valueChanges.subscribe(val => {
      this.search(val);
    });

    this.loadDepartments();
  }

  loadDepartments() {
    this.service.getAllDepartments().subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          this.departments = res.data;
          this.filtered = [...this.departments];
        }
      }
    });
  }

  search(val?: string) {
    const searchText = val ?? this.searchForm.get('searchText')?.value ?? '';
    this.filtered = this.departments.filter(d =>
      d.name.toLowerCase().includes(searchText.toLowerCase()) ||
      d.descreption.toLowerCase().includes(searchText.toLowerCase())
    );
  }
  clearSearch() {
    this.searchForm.get('searchText')?.setValue('');
    this.filtered = [...this.departments];
  }

  openDialog(mode: 'add' | 'edit' | 'view', id?: number) {
    const model: IdDepartmentModel = { Id: id ?? 0 };
    const dialogRef = this.dialog.open(AddEditViewDepartmentComponent, {
      width: '400px',
      data: { mode, id: model.Id }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result === 'ok') this.loadDepartments();
    });
  }


deleteDepartment(id: number) {
  const activeDialogData: DialogData = {
    title: 'Confirm Message',
    message: 'Do You Confirm Delete This Department?',
    confrimButton: 'Confirm',
    cancelButton: 'Cancel',
    showConfrimButton: true,
    showCancelButton: true
  };

  if (this.dialog.openDialogs.length === 0) {
    const dialogRef = this.dialog.open(DialogComponent, {
      data: activeDialogData,
      direction: 'ltr',
      hasBackdrop: true,
      width: '400px' 
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result === 'ok') {
        const model: IdDepartmentModel = { Id: id };
        this.service.deleteDepartment(model).subscribe({
          next: (res) => {
            if (res.succeeded) {
              // this.toastr.success('Department deleted successfully');
              this.loadDepartments();
            }
          },
          error: (err) => {
            // this.toastr.error('Error deleting department');
          }
        });
      }
    });
  }
}
}