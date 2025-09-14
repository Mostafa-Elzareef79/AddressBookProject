// add-edit-view-job.component.ts
import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { JobService } from '../../../../services/jobs/jobs-service';
import { IdJobModel } from '../../../../interfaces/jobs';
import { DDLDto, DdlService } from '../../../../services/common-services/ddl.services';
import { MatIconModule } from '@angular/material/icon';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { MatSelectModule } from '@angular/material/select';
@Component({
  selector: 'app-add-edit-view-jobs',
  standalone: true,
  imports: [     CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatSelectModule],
  templateUrl: './add-edit-view-jobs.component.html',
  styleUrl: './add-edit-view-jobs.component.css'
})
export class AddEditViewJobsComponent implements OnInit {


  form!: FormGroup;
  mode: 'add' | 'edit' | 'view' = 'add';
  title: string = 'Add Job';
  id: number | null = null;
  departments: DDLDto[] = [];
  constructor(
    private fb: FormBuilder,
    private service: JobService,
    private toastr: ToastrService,
        private ddlService:DdlService,
    public dialogRef: MatDialogRef<AddEditViewJobsComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {}

  ngOnInit(): void {
    this.id = this.data?.id ?? null;
    this.mode = this.data?.mode ?? 'add';

    if (this.mode === 'add') this.title = 'Add Job';
    if (this.mode === 'edit') this.title = 'Update Job';
    if (this.mode === 'view') this.title = 'View Job';

    this.form = this.fb.group({
      id: [0],
      title: ['', Validators.required],
      descreption:[''],
      deparId:['',Validators.required]

    });
    this.loadDepartments()
    if (this.mode !== 'add' && this.id) {
      this.loadData();
    }

    if (this.mode === 'view') {
      this.form.disable();
    }
  }
loadDepartments() {
  this.ddlService.getDDL('departments').subscribe({
    next: (res) => {
      this.departments = res
    }
  });
}
  loadData() {
    let model: IdJobModel = {
      Id: this.id ?? 0
    };
    this.service.getJobById(model).subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          this.form.patchValue(res.data);
          this.form.get('deparId')?.setValue(res.data.departmentId)
        }
      }
    });
  }

  save() {
    if (this.form.invalid) return;

    const body = {
      Id: this.form.value.id,
      Title: this.form.value.title,
      Descreption:this.form.value.descreption,
      DepartmentId:this.form.value.deparId,
    };

    if (this.mode === 'add') {
      this.service.addJob(body).subscribe({
        next: (res) => {
          if (res.succeeded) {
            // this.toastr.success('Job added successfully');
            this.dialogRef.close("ok");
          }
        }
      });
    } else if (this.mode === 'edit') {
      this.service.editJob(body).subscribe({
        next: (res) => {
          if (res.succeeded) {
            // this.toastr.success('Job updated successfully');
            this.dialogRef.close("ok");
          }
        }
      });
    }
  }


}
