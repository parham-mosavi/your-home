import { inject, Injectable, signal } from '@angular/core';
import { Buildingm } from '../models/buildingm.model';
import { map, Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Login } from '../models/login-model';
import { Router } from '@angular/router';
import { RegisterBM } from '../models/register-bm';
import { RegisterUser } from '../models/new models/register-user.model';
import { LoggedInUser } from '../models/new models/logged-in-user.model';

@Injectable({
  providedIn: 'root'
})
export class AccountRegisterService {
  http = inject(HttpClient)
  router = inject(Router);
  loggedInUserSig = signal<LoggedInUser | null>(null);

  private readonly _baseApiUrl: string = 'http://localhost:5000/api/'

  register(userInput: RegisterUser): Observable<LoggedInUser | null> {
    let respons$: Observable<LoggedInUser | null> =
      this.http.post<LoggedInUser>(this._baseApiUrl + 'bmaccount/register', userInput)
        .pipe(map(res => {
          if (res) {
            this.setCurrentUser(res);

            this.router.navigateByUrl('/homebui');
          }
          return null
        }))


    return respons$;
  }

  login(userInput: Login): Observable<LoggedInUser | null> {
    let respons$: Observable<LoggedInUser | null> =
      this.http.post<LoggedInUser>(this._baseApiUrl + 'bmaneger/login', userInput)
        .pipe(map(res => {
          if (res) {
            this.setCurrentUser(res);

            this.router.navigateByUrl('/homebui');
          }

          return null

        }))


    return respons$;
  }

  relodloggedInManeger(): void {
    this.http.get<LoggedInUser>(this._baseApiUrl + 'bmaccount').subscribe()
  }

  logoutm(): void {
    this.loggedInUserSig.set(null)

    localStorage.clear();

    this.router.navigateByUrl('/');
  }

  setCurrentUser(userInput: LoggedInUser): void {
    this.loggedInUserSig.set(userInput);

    localStorage.setItem('loggedIn', JSON.stringify(userInput));
  }
}