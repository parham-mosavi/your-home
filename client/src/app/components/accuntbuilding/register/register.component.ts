// import { Component, inject } from '@angular/core';
// import { RouterModule } from '@angular/router';
// import { MatButtonModule } from '@angular/material/button';
// import { MatFormFieldModule } from '@angular/material/form-field';
// import { MatInputModule } from '@angular/material/input';
// import { FormBuilder, FormControl, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
// import { Observable } from 'rxjs';
// import { MatRadioModule } from '@angular/material/radio';
// import { MatDatepickerModule } from '@angular/material/datepicker';
// import { AccountService } from '../../../services/account.service';
// import { LoggedInUser } from '../../../models/new models/logged-in-user.model';
// import { RegisterUser } from '../../../models/new models/register-user.model';


// @Component({
//   selector: 'app-register',
//   standalone: true,
//   imports: [RouterModule, MatRadioModule,
//     FormsModule, ReactiveFormsModule, MatFormFieldModule,
//     MatButtonModule, MatInputModule, MatDatepickerModule],
//   templateUrl: './register.component.html',
//   styleUrl: './register.component.scss'
// })
// export class RegisterComponent {
//   accountService = inject(AccountService);
//   fB = inject(FormBuilder);
//   userResponse: LoggedInUser | undefined | null;

//   passwordMatch: boolean = true;

//   registerFg = this.fB.group({
//     roleCtrl: [''],
//     userNameCtrl: ['', [Validators.required, Validators.minLength(1), Validators.maxLength(30)]],
//     firstNameCtrl: ['', [Validators.required, Validators.minLength(1), Validators.maxLength(30)]],
//     lastNameCtrl: ['', [Validators.required, Validators.minLength(1), Validators.maxLength(30)]],
//     jobCtrl: ['', [Validators.required, Validators.minLength(1), Validators.maxLength(30)]],
//     phoneNumberCtrl: ['', [Validators.required]],
//     passwordCtrl: ['', [Validators.required]],
//     confirmPasswordCtrl: ['', [Validators.required]],
//   });

//   get UserNameCtrl(): FormControl {
//     return this.registerFg.get('userNameCtrl') as FormControl;
//   }

//   get FirstNameCtrl(): FormControl {
//     return this.registerFg.get('firstNameCtrl') as FormControl;
//   }

//   get LastNameCtrl(): FormControl {
//     return this.registerFg.get('lastNameCtrl') as FormControl;
//   }

//   get PhoneNumberCtrl(): FormControl {
//     return this.registerFg.get('phoneNumberCtrl') as FormControl;
//   }

//   get PasswordCtrl(): FormControl {
//     return this.registerFg.get('passwordCtrl') as FormControl;
//   }

//   get ConfirmPasswordCtrl(): FormControl {
//     return this.registerFg.get('confirmPasswordCtrl') as FormControl;
//   }

//   get Job(): FormControl {
//     return this.registerFg.get('jobCtrl') as FormControl;
//   }

//   get Role(): FormControl {
//     return this.registerFg.get('roleCtrl') as FormControl;
//   }

//   register(): void {
//     if (this.PasswordCtrl.value === this.ConfirmPasswordCtrl.value) {

//       let userInput: RegisterUser = {
//         userName: this.UserNameCtrl.value,
//         firstName: this.FirstNameCtrl.value,
//         lastName: this.LastNameCtrl.value,
//         phoneNumber: this.PhoneNumberCtrl.value,
//         password: this.PasswordCtrl.value,
//         confirmPassword: this.ConfirmPasswordCtrl.value,
//         job: this.Job.value,
//       }

//       let response$: Observable<LoggedInUser | null>;

//       switch (this.Role.value) {

//         case 'manager':
//           response$ = this.accountService.registerManager(userInput);
//           break;

//         case 'technician':
//           response$ = this.accountService.registerTechnician(userInput);
//           break;

//         default:
//           return;
//       }

//       response$.subscribe({
//         next: (res) => {
//           console.log(res);
//           this.userResponse = res;
//         },
//       });
//     }
//     this.passwordMatch = false;
//   }
// }

import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import {
  FormBuilder,
  FormControl,
  FormsModule,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Observable } from 'rxjs';
import { MatRadioModule } from '@angular/material/radio';
import { MatDatepickerModule } from '@angular/material/datepicker';

import { AccountService } from '../../../services/account.service';
import { LoggedInUser } from '../../../models/new models/logged-in-user.model';
import { RegisterUser } from '../../../models/new models/register-user.model';


@Component({
  selector: 'app-register',

  standalone: true,

  imports: [
    RouterModule,
    MatRadioModule,
    FormsModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatButtonModule,
    MatInputModule,
    MatDatepickerModule
  ],

  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {

  accountService = inject(AccountService);
  fB = inject(FormBuilder);

  userResponse: LoggedInUser | undefined | null;

  passwordMatch: boolean = true;


  registerFg = this.fB.group({

    roleCtrl: [''],

    userNameCtrl: [
      '',
      [
        Validators.required,
        Validators.minLength(1),
        Validators.maxLength(30)
      ]
    ],

    firstNameCtrl: [
      '',
      [
        Validators.required,
        Validators.minLength(1),
        Validators.maxLength(30)
      ]
    ],

    lastNameCtrl: [
      '',
      [
        Validators.required,
        Validators.minLength(1),
        Validators.maxLength(30)
      ]
    ],

    jobCtrl: [
      '',
      [
        Validators.minLength(1),
        Validators.maxLength(30)
      ]
    ],

    phoneNumberCtrl: [
      '',
      [
        Validators.required
      ]
    ],

    passwordCtrl: [
      '',
      [
        Validators.required
      ]
    ],

    confirmPasswordCtrl: [
      '',
      [
        Validators.required
      ]
    ]

  });


  // -----------------------------
  // Form Controls
  // -----------------------------

  get UserNameCtrl(): FormControl {
    return this.registerFg.get('userNameCtrl') as FormControl;
  }

  get FirstNameCtrl(): FormControl {
    return this.registerFg.get('firstNameCtrl') as FormControl;
  }

  get LastNameCtrl(): FormControl {
    return this.registerFg.get('lastNameCtrl') as FormControl;
  }

  get PhoneNumberCtrl(): FormControl {
    return this.registerFg.get('phoneNumberCtrl') as FormControl;
  }

  get PasswordCtrl(): FormControl {
    return this.registerFg.get('passwordCtrl') as FormControl;
  }

  get ConfirmPasswordCtrl(): FormControl {
    return this.registerFg.get('confirmPasswordCtrl') as FormControl;
  }

  get Job(): FormControl {
    return this.registerFg.get('jobCtrl') as FormControl;
  }

  get Role(): FormControl {
    return this.registerFg.get('roleCtrl') as FormControl;
  }


  // -----------------------------
  // Register
  // -----------------------------

  register(): void {

    // Password validation
    if (this.PasswordCtrl.value !== this.ConfirmPasswordCtrl.value) {

      this.passwordMatch = false;

      return;
    }

    this.passwordMatch = true;


    // Common user information
    const userInput: RegisterUser = {

      userName: this.UserNameCtrl.value,

      firstName: this.FirstNameCtrl.value,

      lastName: this.LastNameCtrl.value,

      phoneNumber: this.PhoneNumberCtrl.value,

      password: this.PasswordCtrl.value,

      confirmPassword: this.ConfirmPasswordCtrl.value
    };


    // Job is only for Technician
    if (this.Role.value === 'technician') {

      userInput.job = this.Job.value;

    }


    // Select registration service
    let response$: Observable<LoggedInUser | null>;


    switch (this.Role.value) {

      case 'manager':

        response$ =
          this.accountService.registerManager(userInput);

        break;


      case 'technician':

        response$ =
          this.accountService.registerTechnician(userInput);

        break;


      default:

        console.log('Please select a role.');

        return;
    }


    // Send request
    response$.subscribe({

      next: (res) => {

        console.log('Registration successful:', res);

        this.userResponse = res;

      },

      error: (err) => {

        console.error('Registration failed:', err);

      }

    });

  }

}