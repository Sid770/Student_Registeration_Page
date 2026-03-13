import { Injectable, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private base = 'http://localhost:5001/api';
  private isBrowser = isPlatformBrowser(inject(PLATFORM_ID));

  constructor(private http: HttpClient) {}

  login(username: string, password: string) {
    return this.http.post<{ message: string; username: string }>(
      `${this.base}/auth/login`,
      { username, password }
    );
  }

  register(student: any) {
    return this.http.post(`${this.base}/student/register`, student);
  }

  setSession(username: string) {
    if (this.isBrowser) sessionStorage.setItem('user', username);
  }

  isLoggedIn(): boolean {
    return this.isBrowser && !!sessionStorage.getItem('user');
  }

  logout() {
    if (this.isBrowser) sessionStorage.removeItem('user');
  }

  getUser(): string | null {
    return this.isBrowser ? sessionStorage.getItem('user') : null;
  }
}
