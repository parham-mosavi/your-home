import { Component, Input } from '@angular/core';
import { Member } from '../../../models/new models/member.model';
import { environment } from '../../../../environments/environment.development';
import { MatCard, MatCardSubtitle, MatCardHeader } from '@angular/material/card';
import { MatIcon } from '@angular/material/icon';

@Component({
  selector: 'app-member-card',
  imports: [MatCard, MatCardSubtitle, MatCardHeader, MatIcon],
  templateUrl: './member-card.component.html',
  styleUrl: './member-card.component.scss'
})
export class MemberCardComponent {
  @Input('memberIn') member: Member | undefined;
  // photos: Photo | undefined;
  apiUrl = environment.baseApiUrl;
}
