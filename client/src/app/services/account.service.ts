import { HttpClient } from '@angular/common/http';
import { inject, Injectable, PLATFORM_ID, signal } from '@angular/core';
import { map, Observable } from 'rxjs';
import { Router } from '@angular/router';
import { isPlatformBrowser } from '@angular/common';
import { LoggedInUser } from '../models/new models/logged-in-user.model';
import { Login } from '../models/new models/login.model';
import { RegisterUser } from '../models/new models/register-user.model';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class AccountService {
  http = inject(HttpClient);
  router = inject(Router);
  platformId = inject(PLATFORM_ID);
  loggedInSig = signal<LoggedInUser | null>(null);

  private readonly _baseApiUrl: string = environment.baseApiUrl + 'api/';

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

  login(userInput: Login): Observable<LoggedInUser | null> {
    let respons$: Observable<LoggedInUser | null> =
      this.http.post<LoggedInUser>(this._baseApiUrl + 'account/login', userInput)
        .pipe(map(res => {
          if (res) {
            this.setCurrentUser(res);

            this.router.navigateByUrl('/hometec')
          }
          return null;
        }))

    return respons$;
  }

  authorizeLoggedInUser(): void {
    this.http.get<LoggedInUser>(this._baseApiUrl + 'account').subscribe({
      error: (err) => {
        console.log(err.error);
        this.logout();
      }
    });
  }

  logout(): void {
    this.loggedInSig.set(null)

    localStorage.clear();

    this.router.navigateByUrl('/');
  }

  setCurrentUser(userInput: LoggedInUser): void {
    this.loggedInSig.set(userInput);

    this.setLoggedInUserRoles(userInput)

    if (isPlatformBrowser(this.platformId))
      localStorage.setItem('loggedIn', JSON.stringify(userInput));
  }

  setLoggedInUserRoles(loggedInUser: LoggedInUser): void {
    loggedInUser.roles = [];

    const roles: string | string[] = JSON.parse(atob(loggedInUser.token.split('.')[1])).role;

    Array.isArray(roles) ? loggedInUser.roles = roles : loggedInUser.roles.push(roles);
  }
}