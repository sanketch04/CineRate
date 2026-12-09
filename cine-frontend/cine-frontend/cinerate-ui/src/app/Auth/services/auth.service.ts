
import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of, map, tap } from 'rxjs';

import { API_CONSTANTS } from '../../../app/core/constants/api.constants';
import {
  LoginRequest,
  RegisterRequest
} from '../models/auth-request.model';
import { AuthResponse } from '../models/auth-response.model';

interface CsrfResponse {
  requestToken: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  #authUrl = `${API_CONSTANTS.BASE_URL}/api/Auth`;
  #csrfToken: string | null = null;

  currentUser = signal<AuthResponse | null>(null);

  constructor(private http: HttpClient) {}

  // Get and cache the antiforgery request token.
  getCsrfToken(): Observable<string> {

    if (this.#csrfToken) {
      return of(this.#csrfToken);
    }

    return this.http.get<CsrfResponse>(
      `${this.#authUrl}/csrf`,
      { withCredentials: true }
    ).pipe(
      map(response => response.requestToken),
      tap(token => this.#csrfToken = token)
    );
  }

  // Login
  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.#authUrl}/login`,
      request,
      { withCredentials: true }
    ).pipe(
      tap(response => this.currentUser.set(response))
    );
  }

  // Register
  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.#authUrl}/register`,
      request,
      { withCredentials: true }
    ).pipe(
      tap(response => this.currentUser.set(response))
    );
  }

  // Refresh authentication cookies.
  refreshToken(): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.#authUrl}/refresh`,
      {},
      { withCredentials: true }
    ).pipe(
      tap(response => this.currentUser.set(response))
    );
  }

  // Logout
  logout(): Observable<void> {
    return this.http.post<void>(
      `${this.#authUrl}/logout`,
      {},
      { withCredentials: true }
    ).pipe(
      tap(() => this.currentUser.set(null))
    );
  }

  clearAuth(): void {
    this.currentUser.set(null);
  }

  isAuthenticated(): boolean {
    return this.currentUser() !== null;
  }

  isAdmin(): boolean {
    return this.currentUser()?.role?.toLowerCase() === 'admin';
  }
}
