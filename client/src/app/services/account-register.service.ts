import { inject, Injectable, signal } from '@angular/core';
import { map, Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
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

  registerManager(userInput: RegisterUser): Observable<LoggedInUser | null> {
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

  registerTechnician(userInput: RegisterUser): Observable<LoggedInUser | null> {
    let respons$: Observable<LoggedInUser | null> =
      this.http.post<LoggedInUser>(this._baseApiUrl + 'tecaccount/register', userInput)
        .pipe(map(res => {
          if (res) {
            this.setCurrentUser(res);

            this.router.navigateByUrl('/hometec')
          }
          return null;
        }))

    return respons$;
  }

  setCurrentUser(userInput: LoggedInUser): void {
    this.loggedInUserSig.set(userInput);

    localStorage.setItem('loggedIn', JSON.stringify(userInput));
  }
}