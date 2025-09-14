import { CommonModule, DatePipe } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { AllowonlynumbersDirective } from '../../../../directive/allowonlynumbers.directive';
import { ToastrService } from 'ngx-toastr';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { Subscription } from 'rxjs/internal/Subscription';
import { AddressBookModel, SearchAddressBookQuery, SearchAddressBookResponse } from '../../../../interfaces/address-book';
import { AddressBookService } from '../../../../services/addressBook/addressBook.service';
import { deleteModel, DialogData } from '../../../../interfaces/common';
import { DialogComponent } from '../../Shared-comonent/dialog/dialog.component';
import { AddEditAddressBookComponent } from '../add-edit-address-book/add-edit-address-book.component';

// Angular Material imports for standalone usage
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatButtonModule,
    MatCardModule,
    MatDatepickerModule,
    MatNativeDateModule,
  ],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css',
  providers: [DatePipe]
})
export class HomeComponent {
  addressBook!: SearchAddressBookResponse[];
  searchAddressBooks!: AddressBookModel[];
  pageSize: number = 10;
  searchForm!: FormGroup;
  loading: boolean = false;
  private subs: Subscription = new Subscription();
  showAdvancedSearch = false;


  constructor(
    private addressUsersServices: AddressBookService,
    private dialog: MatDialog,
    private router: Router,
    private dataPipe: DatePipe,
    private toastr: ToastrService,
    private formBuilder: FormBuilder
  ) {
    this.searchForm = this.formBuilder.group({
      FullName: [''],
      JobId: [null],
      DepartmentId: [null],
      MobileNumber: [''],
      Email: [''],
      Address: [''],
      DateOfBirthFrom: [null],
      DateOfBirthTo: [null],
      UserId: [null],
      Page: [1],
      PageSize: [10]
    });
  }

  ngOnInit(): void {
    this.onserach();
  }

  onserach() {
    if (this.searchForm.valid) {
      let serachModel: SearchAddressBookQuery = {
        FullName: this.searchForm.get('FullName')?.value,
        JobId: this.searchForm.get('JobId')?.value,
        DepartmentId: this.searchForm.get('DepartmentId')?.value,
        MobileNumber: this.searchForm.get('MobileNumber')?.value,
        Email: this.searchForm.get('Email')?.value,
        Address: this.searchForm.get('Address')?.value,
        DateOfBirthFrom: this.searchForm.get('DateOfBirthFrom')?.value,
        DateOfBirthTo: this.searchForm.get('DateOfBirthTo')?.value,
        UserId: this.searchForm.get('UserId')?.value,
        Page: this.searchForm.get('Page')?.value,
        PageSize: this.searchForm.get('PageSize')?.value
      };
      this.getAddressBooks(serachModel);
    }
  }
  toggleAdvancedSearch() {
    this.showAdvancedSearch = !this.showAdvancedSearch;
  }
  getAddressBooks(serachModel: SearchAddressBookQuery) {
    this.subs.add(
      this.addressUsersServices.searchAddressBooks(serachModel).subscribe(
        (res) => {
          if (res?.succeeded) {
            this.addressBook = res?.data.map(o => ({
              ...o,
              DateOfBirth: o.DateOfBirth ? (this.dataPipe.transform(new Date(o.DateOfBirth), 'yyyy-MM-dd') || '') : ""
            }));
          }
        },
        (err) => {
        }
      )
    );
  }
  exportToExcel(){
    this.subs.add(this.addressUsersServices.exportExel().subscribe((res) => {
      if (res.succeeded) {
        const byteCharacters = atob(res.data.fileBase64);
        const byteNumbers = new Array(byteCharacters.length);
      
        for (let i = 0; i < byteCharacters.length; i++) {
          byteNumbers[i] = byteCharacters.charCodeAt(i);
        }
      
        const byteArray = new Uint8Array(byteNumbers);
      
        const blob = new Blob([byteArray], {
          type: res.data.contentType
        });
      
        const blobUrl = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = blobUrl;
        a.download = res.data.fileName;
        a.click();
        URL.revokeObjectURL(blobUrl);
      }
      
    }));
  }
  openDeleteDialog(addressBookId: number) {
    const activeDialogData: DialogData = {
      title: 'Confirm Message',
      message: 'Do You Confirm Delete This Address Book?',
      confrimButton: 'Confirm',
      cancelButton: 'Cancel',
      showConfrimButton: true,
      showCancelButton: true
    };

    if (this.dialog.openDialogs.length == 0) {
      let dialogRef = this.dialog.open(DialogComponent, {
        data: activeDialogData,
        direction: "ltr",
        hasBackdrop: true,
        width: "400px"
      });

      dialogRef.afterClosed().subscribe((result) => {
        if (result == 'ok') {
          let deletedItem: deleteModel = { Id: addressBookId };
          this.subs.add(this.addressUsersServices.deleteAddressBook(deletedItem).subscribe((res) => {
            if (res.succeeded) {
              this.onserach();
            }
          }));
        }
      });

      this.router.events.subscribe(() => {
        dialogRef.close();
      });
    }
  }

  openAddAddressBookForm() {
    if (this.dialog.openDialogs.length == 0) {
      let dialogRef = this.dialog.open(AddEditAddressBookComponent, {
        data: { mode: 'add' },
        direction: "ltr",
        hasBackdrop: true,
        width: '520vw',
        height: 'auto',
        panelClass: 'custom-dialog-container'
      });

      dialogRef.afterClosed().subscribe((result) => {
        if (result == 'ok') {
          this.onserach();
        }
      });

      this.router.events.subscribe(() => {
        dialogRef.close();
      });
    }
  }

  openEditAddressBookForm(id: number) {
    if (this.dialog.openDialogs.length == 0) {
      let dialogRef = this.dialog.open(AddEditAddressBookComponent, {
        data: { mode: 'edit', id: id },
        direction: "ltr",
        hasBackdrop: true,
        width: '520vw',
        height: 'auto',
      });

      dialogRef.afterClosed().subscribe((result) => {
        if (result == 'ok') {
          this.onserach();
        }
      });

      this.router.events.subscribe(() => {
        dialogRef.close();
      });
    }
  }

  openViewAddressBookForm(id: number) {
    if (this.dialog.openDialogs.length == 0) {
      let dialogRef = this.dialog.open(AddEditAddressBookComponent, {
        data: { mode: 'view', id: id },
        direction: "ltr",
        hasBackdrop: true,
        width: '800px',
        height: 'auto',
        maxWidth: '90vw'
      });

      dialogRef.afterClosed().subscribe((result) => {
        if (result == 'ok') {
          this.onserach();
        }
      });

      this.router.events.subscribe(() => {
        dialogRef.close();
      });
    }
  }

  ngOnDestroy(): void {
    this.subs.unsubscribe();
  }
}