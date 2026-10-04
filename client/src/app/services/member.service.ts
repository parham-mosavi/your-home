  import { HttpClient, HttpParams } from '@angular/common/http';
  import { inject, Injectable } from '@angular/core';
  import { Observable } from 'rxjs';
import { environment } from '../../environments/environment.development';
import { PaginationHandler } from '../../extensions/paginationHandler';
import { MemberParams } from '../models/new models/helpers/member-params';
import { PaginatedResult } from '../models/new models/helpers/paginatedResult';
import { Member } from '../models/new models/member.model';


  @Injectable({
    providedIn: 'root'
  })
  export class MemberService {
    http = inject(HttpClient);
    private readonly _baseApiUrl: string = environment.baseApiUrl + 'api/member/';
    private _paginationHandler = new PaginationHandler();

    getAll(memberParams: MemberParams): Observable<PaginatedResult<Member[]>> {
      const params = this.getHttpParams(memberParams);


      return this._paginationHandler.getPaginatedResult<Member[]>(this._baseApiUrl + 'get-all', params);
    }

    getByUserName(userName: string): Observable<Member> {
      let response$: Observable<Member> =
        this.http.get<Member>(this._baseApiUrl + 'get-by-username/' + userName);

      return response$;
    }

    private getHttpParams(memberParams : MemberParams): HttpParams {
      let params = new HttpParams();

      if(MemberParams){
        params = params.append('search', memberParams.search);
        params = params.append('pageSize', memberParams.pageSize);
        params = params.append('pageNumber', memberParams.pageNumber);
        params = params.append('orderBy', memberParams.orderBy);
        params = params.append('minAge', memberParams.minAge);
        params = params.append('maxAge', memberParams.maxAge);
      }

      return params
    }
  }