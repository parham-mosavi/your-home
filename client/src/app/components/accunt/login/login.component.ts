import { Component, inject } from '@angular/core';
import { FormBuilder, FormControl, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { RouterModule } from '@angular/router';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { LoggedInUser } from '../../../models/new models/logged-in-user.model';
import { AccountService } from '../../../services/account.service';
import { Login } from '../../../models/new models/login.model';
import { MatIcon } from '@angular/material/icon';

@Component({
  selector: 'app-login',
  imports: [RouterModule,
    FormsModule, ReactiveFormsModule,
    MatInputModule, MatButtonModule, MatIcon],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  accountService = inject(AccountService);
  fB = inject(FormBuilder);
  userResponse: LoggedInUser | undefined | null;
  error: string | undefined;
  hidePassword: boolean = false;

  registerFg = this.fB.group({
    userNameOrPhoneNumberCtrl: ['', [Validators.required]],
    passwordCtrl: ['', [Validators.required]]
  });

  get PhoneNumberOrUserNameCtrl(): FormControl {
    return this.registerFg.get('userNameOrPhoneNumberCtrl') as FormControl;
  }

  get PasswordCtrl(): FormControl {
    return this.registerFg.get('passwordCtrl') as FormControl;
  }

  login(): void {
    let userInput: Login = {
      phoneNumberOrUserName: this.PhoneNumberOrUserNameCtrl.value,
      password: this.PasswordCtrl.value
    }

    let response$: Observable<LoggedInUser | null> = this.accountService.login(userInput);

    response$.subscribe({
      next: (res) => {
        console.log(res);
        this.userResponse = res;
      },
      error: (err) => {
        console.log(err.error);
        this.error = err.error;
      }
    });
  }
}
