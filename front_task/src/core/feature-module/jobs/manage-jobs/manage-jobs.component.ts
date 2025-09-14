// manage-job.component.ts
import { Component, OnInit } from '@angular/core';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { IdJobModel, JobResponse } from '../../../../interfaces/jobs';
import { JobService } from '../../../../services/jobs/jobs-service';
import { AddEditViewJobsComponent } from '../add-edit-view-jobs/add-edit-view-jobs.component';
import { MatIconModule } from '@angular/material/icon';
import { DialogData } from '../../../../interfaces/common';
import { DialogComponent } from '../../Shared-comonent/dialog/dialog.component';

@Component({
  selector: 'app-manage-jobs',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule
  ],
  templateUrl: './manage-jobs.component.html',
  styleUrls: ['./manage-jobs.component.css']
})
export class ManageJobsComponent implements OnInit {

  jobs: JobResponse[] = [];
  filtered: JobResponse[] = [];
  searchForm!: FormGroup;

  constructor(
    private service: JobService,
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

    this.loadJobs();
  }

  loadJobs() {
    this.service.getAllJobs().subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          this.jobs = res.data;
          this.filtered = [...this.jobs];
        }
      }
    });
  }

  search(val: string) {
    this.filtered = this.jobs.filter(j =>
      j.title.toLowerCase().includes(val.toLowerCase())
    );
  }

  openDialog(mode: 'add' | 'edit' | 'view', id?: number) {
    let model: IdJobModel = {
      Id: id ?? 0
    };
    const dialogRef = this.dialog.open(AddEditViewJobsComponent, {
      width: '400px',
      data: { mode, id: model.Id }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result === 'ok') this.loadJobs();
    });
  }

  clearSearch() {
    this.searchForm.get('searchText')?.setValue('');
    this.filtered = [...this.jobs];
  }

  handleDelete(id: number) {
    const activeDialogData: DialogData = {
      title: 'Confirm Message',
      message: 'Do You Confirm Delete This Job?',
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
          let model: IdJobModel = { Id: id };

          this.service.deleteJob(model).subscribe({
            next: (res) => {
              if (res.succeeded) {
                this.toastr.success('Job deleted successfully');
                this.loadJobs();
              }
            }
          });
        }
      });
    }
  }
}
