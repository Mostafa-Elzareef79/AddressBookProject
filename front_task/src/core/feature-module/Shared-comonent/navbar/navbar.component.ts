import { Component, OnDestroy } from '@angular/core';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../../../services/login/auth.service';
import { Subscription } from 'rxjs';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatIconModule } from '@angular/material/icon';
import { DialogComponent } from '../dialog/dialog.component';
import { DialogData } from '../../../../interfaces/common';
import { MatDialog } from '@angular/material/dialog';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterModule ,MatIconModule,MatTooltipModule],
templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css'
})
export class NavbarComponent implements OnDestroy {
private subs=new Subscription()

constructor(private authServices:AuthService, private dialog: MatDialog){

}


  logout() {
   
  const activeDialogData: DialogData = {
    title: 'Confirm Message',
    message: 'Do You Confirm Logout?',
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
       this.subs.add(   this.authServices.logout().subscribe({

    }))
      }
    });
  }
  }
    ngOnDestroy(): void {
   this.subs.unsubscribe()
  }
}
