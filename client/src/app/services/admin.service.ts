import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { Observable } from 'rxjs';
import { UserWithRole } from '../models/new models/user-with-role';
import { ApiResponse } from '../models/new models/helpers/api-response.model';

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private _Http = inject(HttpClient);
  private _apiUrl: string = environment.baseApiUrl + 'api/admin';

  getUserWithRoles(): Observable<UserWithRole[]> {
    return this._Http.get<UserWithRole[]>(this._apiUrl + 'get-user-with-role');
  } 

  deleteUser(targetUserName : string | undefined) : Observable<ApiResponse> {
    return this._Http.delete<ApiResponse>(this._apiUrl + 'delete-User/' + targetUserName);
  }
}