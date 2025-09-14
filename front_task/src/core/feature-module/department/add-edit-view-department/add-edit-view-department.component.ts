import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { DepartmentService } from '../../../../services/department/department-service';
import { DepartmentResponse, IdDepartmentModel } from '../../../../interfaces/department';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialogModule } from '@angular/material/dialog';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'app-add-edit-view-department',
  standalone: true,
  imports: [       CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
  MatDialogModule
],
  templateUrl: './add-edit-view-department.component.html',
  styleUrl: './add-edit-view-department.component.css'
})
export class AddEditViewDepartmentComponent implements OnInit {

  form!: FormGroup;
  mode: 'add' | 'edit' | 'view' = 'add';
  title: string = 'Add Department';
  id: number | null = null;

  constructor(
    private fb: FormBuilder,
    private service: DepartmentService,
    private toastr: ToastrService,
    public dialogRef: MatDialogRef<AddEditViewDepartmentComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {}

  ngOnInit(): void {
    this.id = this.data?.id ?? null;
    this.mode = this.data?.mode ?? 'add';

    if (this.mode === 'add') this.title = 'Add Department';
    if (this.mode === 'edit') this.title = 'Update Department';
    if (this.mode === 'view') this.title = 'View Department';

    this.form = this.fb.group({
      id: [0],
      name: ['', Validators.required],
      descreption:['']
    });

    if (this.mode !== 'add' && this.id) {
      this.loadData();
    }

    if (this.mode === 'view') {
      this.form.disable();
    }
  }

  loadData() {
    debugger
    let model:IdDepartmentModel={
      Id:this.id ??0
    }
    this.service.getDepartmentById(model).subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          this.form.patchValue(res.data);
        }
      }
    });
  }

  save() {
    if (this.form.invalid) return;

    // Map form values to DepartmentModel
    const body = {
      Id: this.form.value.id,
      Name: this.form.value.name,
      Descreption:this.form.value.descreption
    };

    if (this.mode === 'add') {
      this.service.addDepartment(body).subscribe({
        next: (res) => {
          if (res.succeeded) {
            // this.toastr.success('Department added successfully');
            this.dialogRef.close("ok");
          }
        }
      });
    } else if (this.mode === 'edit') {
      this.service.editDepartment(body).subscribe({
        next: (res) => {
          if (res.succeeded) {
            // this.toastr.success('Department updated successfully');
            this.dialogRef.close("ok");
          }
        }
      });
    }
  }
}
