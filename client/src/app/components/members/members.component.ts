import { Component, inject, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { AccountService } from '../../services/account.service';
import { LoggedInUser } from '../../models/new models/logged-in-user.model';

@Component({
  selector: 'app-members',
  imports: [MatButtonModule,  MatCardModule, MatIconModule],
  templateUrl: './members.component.html',
  styleUrl: './members.component.scss'
})
export class MembersComponent {
  accountservice = inject(AccountService);
  members: LoggedInUser[] | undefined;

  ngOnInit(): void {
    // this.getAll();
    console.log('parham')
  }

//   getAll(): void {
//     let allTec: Observable<LoggedInUser[]> = this.accountservice.getalltec();

//     allTec.subscribe({
//       next: (res) => {
//         console.log(res);
//         this.members = res
//         // console.log('parham')
//       }
//     });
//   }
}
