// import { CommonModule } from '@angular/common';
// import { Component, inject, Inject } from '@angular/core';
// import { MatButtonModule } from '@angular/material/button';
// import { MatDividerModule } from '@angular/material/divider';
// import { MatIconModule } from '@angular/material/icon';
// import { MatListModule } from '@angular/material/list';
// import { MatMenuModule } from '@angular/material/menu';
// import { MatToolbarModule } from '@angular/material/toolbar';
// import { Router, RouterLink, RouterModule } from '@angular/router';
// import { AccountService } from '../../services/account.service';
// import { Member } from '../../models/new models/member.model';
// import { environment } from '../../../environments/environment.development';
// import { MatTabsModule } from '@angular/material/tabs';

import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { environment } from '../../../environments/environment.development';
import { RouterLink, RouterModule } from '@angular/router';
import { AccountService } from '../../services/account.service';

import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatMenuModule } from '@angular/material/menu';
import { MatDividerModule } from '@angular/material/divider';
import { MatListModule } from '@angular/material/list';
import { MatTabNavPanel, MatTabsModule } from '@angular/material/tabs';
import { Member } from '../../models/new models/member.model';

@Component({
  selector: 'app-navbar',
  imports: [CommonModule,
    RouterModule, RouterLink,
    MatButtonModule, MatToolbarModule, MatIconModule,
    MatMenuModule, MatDividerModule, MatListModule,
    MatTabsModule],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss'
})
export class NavbarComponent {
  accountService = inject(AccountService);
  member: Member | undefined
  apiUrl = environment.baseApiUrl;
  links: string[] = ['home', 'technicians', 'about', 'store'];
  // links: string[] = ['members', 'friends', 'messages'];
  navPanel: MatTabNavPanel | undefined;


  logout() {
    this.accountService.logout();
  }
}
