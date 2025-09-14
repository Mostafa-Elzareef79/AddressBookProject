import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { AddressBookService } from '../../../../services/addressBook/addressBook.service';
import { AddressBookModel } from '../../../../interfaces/address-book';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { DDLDto, DdlService } from '../../../../services/common-services/ddl.services';
import { MatSelectModule } from '@angular/material/select';
import { MatDialogModule } from '@angular/material/dialog';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
@Component({
  selector: 'app-add-edit-address-book',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatButtonModule,
    MatSelectModule,
    MatDialogModule,
      MatDatepickerModule,
  MatNativeDateModule
  ],
  templateUrl: './add-edit-address-book.component.html',
  styleUrls: ['./add-edit-address-book.component.css']
})
export class AddEditAddressBookComponent implements OnInit {
  form!: FormGroup;
  mode: 'add' | 'edit' | 'view' = 'add';
  title: string = 'Add Address Book';
  id: number | null = null;

  jobs: DDLDto[] = [];
  departments: DDLDto[] = [];
  constructor(
    private fb: FormBuilder,
    private service: AddressBookService,
    private toastr: ToastrService,
    private ddlService:DdlService,
    public dialogRef: MatDialogRef<AddEditAddressBookComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {}

  ngOnInit(): void {
    this.id = this.data?.id ?? null;
    this.mode = this.data?.mode ?? 'add';
  
    if (this.mode === 'add') this.title = 'Add Address Book';
    if (this.mode === 'edit') this.title = 'Update Address Book';
    if (this.mode === 'view') this.title = 'View Address Book';
  
    this.form = this.fb.group({
      id: [0],
      fullName: ['', Validators.required],
      jobId: [null, Validators.required],
      departmentId: [null, Validators.required],
      mobileNumber: ['', Validators.required],
      dateOfBirth: ['', Validators.required],
      address: [''],
      email: ['', [Validators.required, Validators.email]],
      password: [''],
      photoUrl: [''],
      photoName: ['']
    });
  
    this.loadDepartments();
  
    this.form.get('departmentId')?.valueChanges.subscribe(deptId => {
      if (deptId) {
        this.loadJobs(deptId);
        this.form.get('jobId')?.reset(); 
      } else {
        this.jobs = [];
        this.form.get('jobId')?.reset();
      }
    });
  
    if (this.mode !== 'add' && this.id) {
      this.loadData();
    }
  }
  
loadJobs(departmentId: number, callback?: () => void) {
  this.ddlService.getDDL(`jobs`, departmentId).subscribe({
    next: (res) => {
      this.jobs = res;
      if (callback) callback();
    }
  });
}


loadDepartments() {
  this.ddlService.getDDL('departments').subscribe({
    next: (res) => {
      this.departments = res;
    }
  });
}
  // ================== File Upload ==================
  onFileSelected(event: any) {
    const file: File = event.target.files[0];
    if (file) {
      this.service.uploadFile(file).subscribe(res => {
        this.form.get('photoUrl')?.setValue(res.path);
        this.form.get('photoName')?.setValue(file.name);
      });
    }
  }

  viewImage() {
    const photoUrl = this.form.get('photoUrl')?.value;
    debugger
    if (photoUrl) {
      window.open(photoUrl, '_blank');
    }
  }

  removeImage() {
    this.form.get('photoUrl')?.setValue(null);
    this.form.get('photoName')?.setValue(null);
  }

  // ================== Load Data for edit/view ==================
  loadData() {
    this.service.getAddressBookById(this.id!).subscribe({
      next: (res) => {
        if (res.succeeded && res.data) {
          const deptId = res.data.departmentId;
  
          if (deptId) {
            // ✅ نحمّل الوظائف ثم نملأ النموذج
            this.loadJobs(deptId, () => {
              this.form.patchValue(res.data);
  
              // ✅ لو view نوقف الفورم بعد ما يتم تحميل كل حاجة
              if (this.mode === 'view') {
                this.form.disable();
                this.form.get('photoUrl')?.enable();
              }
            });
          } else {
            this.form.patchValue(res.data);
  
            if (this.mode === 'view') {
              this.form.disable();
              this.form.get('photoUrl')?.enable();
            }
          }
  
          if (res.data.photoUrl) {
            this.form.get('photoUrl')?.setValue(res.data.photoUrl);
            this.form.get('photoName')?.setValue(res.data.photoName);
          }
        }
      }
    });
  }
  



  // ================== Save Data ==================
  save() {
    if (this.form.invalid) return;

    const body: AddressBookModel = this.form.value;

    if (this.mode === 'add') {
      this.service.addAddressBook(body).subscribe({
        next: (res) => {
          if (res.succeeded) {
            // this.toastr.success('Data has been added successfully');
            this.dialogRef.close('ok');
          }
        }
      });
    } else if (this.mode === 'edit') {
      this.service.editAddressBook(body).subscribe({
        next: (res) => {
          if (res.succeeded) {
            // this.toastr.success('Data has been updated successfully');
            this.dialogRef.close('ok');
          }
        }
      });
    }
  }
}
