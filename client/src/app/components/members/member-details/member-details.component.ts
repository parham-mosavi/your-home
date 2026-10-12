import { Component, inject, OnInit } from '@angular/core';
import { MemberService } from '../../../services/member.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ActivatedRoute } from '@angular/router';
import { take } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { Member } from '../../../models/new models/member.model';
import { IntlModule } from "angular-ecmascript-intl";

@Component({
  selector: 'app-member-details',
  standalone: true,
  imports: [
    MatIconModule, MatTabsModule, IntlModule
  ],
  templateUrl: './member-details.component.html',
  styleUrl: './member-details.component.scss'
})
export class MemberDetailsComponent implements OnInit {
  private _route = inject(ActivatedRoute);
  private _memberService = inject(MemberService);

  member: Member | undefined;
  apiUrl = environment.baseApiUrl;

  ngOnInit(): void {
    const userName: string | null = this._route.snapshot.paramMap.get('userName');

    if (userName) {
      this._memberService.getByUserName(userName).subscribe({
        next: (res: Member) => {
          this.member = res;

          console.log(this.member);
        }
      });
    }
  }
}
