
import { Component, inject, signal } from '@angular/core';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../services/auth.service';
import { ApiErrorService } from '../../../core/services/api-error.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.scss'
})
export class Register {

  #apiErrorService = inject(ApiErrorService);
  #fb = inject(FormBuilder);
  #authService = inject(AuthService);
  #router = inject(Router);

  loading = signal(false);
  errorMessage = signal('');

  registerForm = this.#fb.nonNullable.group({
    userName: ['', [
      Validators.required,
      Validators.minLength(3)
    ]],

    displayName: ['', [
      Validators.required,
      Validators.minLength(2)
    ]],

    email: ['', [
      Validators.required,
      Validators.email
    ]],

    password: ['', [
      Validators.required,
      Validators.minLength(8)
    ]]
  });

  onSubmit(): void {

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.#authService.register(this.registerForm.getRawValue()).subscribe({
      next: response => {

        if (response.role?.toLowerCase() === 'admin') {
          this.#router.navigate(['/admin/movies']);
        } else {
          this.#router.navigate(['/home']);
        }
      },

     error: error => {
  this.errorMessage.set(
    this.#apiErrorService.getMessage(error, 'Unable to create your account. Please try again.'),
  );

        this.loading.set(false);
      },

      complete: () => this.loading.set(false)
    });
  }
}
