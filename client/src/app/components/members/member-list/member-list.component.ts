import { Component, inject, OnInit } from '@angular/core';
import { AccountService } from '../../../services/account.service';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { FormBuilder, FormControl, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MemberService } from '../../../services/member.service';
import { MemberCardComponent } from "../member-card/member-card.component";
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSliderModule } from '@angular/material/slider';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { Member } from '../../../models/new models/member.model';
import { Pagination } from '../../../models/new models/helpers/pagiation';
import { MemberParams } from '../../../models/new models/helpers/member-params';
import { PaginatedResult } from '../../../models/new models/helpers/paginatedResult';

@Component({
  selector: 'app-member-list',
  imports: [MatCardModule, MatIconModule, MemberCardComponent,
    MatPaginatorModule, MatFormFieldModule, MatSelectModule,
    MatSliderModule, ReactiveFormsModule, FormsModule, MatInputModule, MatButtonModule,],
  templateUrl: './member-list.component.html',
  styleUrl: './member-list.component.scss'
})
export class MemberListComponent implements OnInit {
private _fB = inject(FormBuilder)

  accountservics = inject(AccountService);
  memberService = inject(MemberService);
  members: Member[] | undefined;
  pageSizeOptions = [5, 10, 25];
  pageEvent: PageEvent | undefined;
  pagination: Pagination | undefined;

  orderOptions: string[] = ['lastActive', 'created', 'age'];
  orderOptionsView: string[] = ['Last Active', 'Created', 'Age'];
  memberParams: MemberParams | undefined;
  readonly minAge: number = 18;
  readonly maxAge: number = 99;

  filterFg = this._fB.group({
    searchCtrl: ['', []],
    orderByCtrl: ['lastActive'],
    minAgeCtrl: [this.minAge, []], // magic numbers
    maxAgeCtrl: [this.maxAge, []],
  });

  formatAge(value: number): string {
  return `${value}`;
}

  get SearchCtrl(): FormControl {
    return this.filterFg.get('searchCtrl') as FormControl;
  }

  get OrderByCtrl(): FormControl {
    return this.filterFg.get('orderByCtrl') as FormControl;
  }

  get MinAgeCtrl(): FormControl {
    return this.filterFg.get('minAgeCtrl') as FormControl;
  }

  get MaxAgeCtrl(): FormControl {
    return this.filterFg.get('maxAgeCtrl') as FormControl;
  }


  ngOnInit(): void {
    this.memberParams = new MemberParams;

    this.getAll();
  }

  getAll(): void {
    if (this.memberParams)
      this.memberService.getAll(this.memberParams).subscribe({
        next: (response: PaginatedResult<Member[]>) => {
          if (response.body && response.pagination) {
            this.members = response.body;
            this.pagination = response.pagination;
          }
        }
      })
  }

  handlePageEvent(e: PageEvent): void {
    if (this.memberParams) {
      if (e.pageSize !== this.memberParams.pageSize)
        e.pageIndex = 0;

      this.pageEvent = e;
      this.memberParams.pageSize = e.pageSize;
      this.memberParams.pageNumber = e.pageIndex + 1;

      this.getAll();
    }
  }


  updateMemberParams(): void {
    if (this.memberParams) {
      this.memberParams.orderBy = this.OrderByCtrl.value,
        this.memberParams.search = this.SearchCtrl.value,
        this.memberParams.minAge = this.MinAgeCtrl.value,
        this.memberParams.maxAge = this.MaxAgeCtrl.value
    }
  }

  reset(): void {
    this.OrderByCtrl.setValue('lastActive');
    this.SearchCtrl.setValue('');
    this.MinAgeCtrl.setValue(this.minAge);
    this.MaxAgeCtrl.setValue(this.maxAge);

    this.updateMemberParams()
    this.getAll()
  }
}
