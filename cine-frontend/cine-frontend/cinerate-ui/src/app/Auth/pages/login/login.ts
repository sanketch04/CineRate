import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { Router, RouterLink, ActivatedRoute } from '@angular/router';

import { AuthService } from '../../services/auth.service';
import { ApiErrorService } from '../../../core/services/api-error.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {

  #apiErrorService = inject(ApiErrorService);
  #fb = inject(FormBuilder);
  #authService = inject(AuthService);
  #router = inject(Router);
  #route = inject(ActivatedRoute);

  loading = signal(false);
  errorMessage = signal('');

  loginForm = this.#fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  onSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.#authService.login(this.loginForm.getRawValue()).subscribe({
      next: (response) => {
        const returnUrl = this.#route.snapshot.queryParamMap.get('returnUrl');

        if (returnUrl?.startsWith('/') && !returnUrl.startsWith('//')) {
          this.#router.navigateByUrl(returnUrl);
          return;
        }

        if (response.role?.toLowerCase() === 'admin') {
          this.#router.navigate(['/admin/movies']);
        } else {
          this.#router.navigate(['/home']);
        }
      },

      error: error => {
          this.errorMessage.set(
            this.#apiErrorService.getMessage(
              error,
              'Unable to sign in. Please check your email and password.'
            )
          );
        this.loading.set(false);
      },

      complete: () => this.loading.set(false),
    });
  }
}
