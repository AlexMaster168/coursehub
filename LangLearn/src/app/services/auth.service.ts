import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap, switchMap, catchError, of } from 'rxjs';
import { AuthResponse, User } from '../models/interfaces';
import { environment } from '../../environments/environment';
import { isTokenExpired, decodeTokenPayload } from '../utils/token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private userSubject = new BehaviorSubject<User | null>(null);
  user$ = this.userSubject.asObservable();
  private refreshSubject: BehaviorSubject<AuthResponse | null> | null = null;

  constructor(private http: HttpClient) {
    if (this.accessToken) {
      this.loadUser();
    }
  }

  get currentUser(): User | null {
    return this.userSubject.value;
  }

  get accessToken(): string | null {
    return localStorage.getItem('accessToken');
  }

  get refreshToken(): string | null {
    return localStorage.getItem('refreshToken');
  }

  get isLoggedIn(): boolean {
    return !!this.accessToken;
  }

  get isTokenExpired(): boolean {
    const token = this.accessToken;
    if (!token) return true;
    return isTokenExpired(token);
  }

  get isAdmin(): boolean {
    const token = this.accessToken;
    if (token) {
      const payload = decodeTokenPayload(token);
      if (payload?.['IsAdmin'] === true || payload?.['IsAdmin'] === 'true') return true;
    }
    const user = this.userSubject.value;
    return !!(user as any)?.isAdmin;
  }

  register(username: string, email: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.apiUrl}/auth/register`, { username, email, password })
      .pipe(tap(res => this.storeAuth(res)));
  }

  login(email: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.apiUrl}/auth/login`, { email, password })
      .pipe(tap(res => this.storeAuth(res)));
  }

  refreshAccessToken(): Observable<AuthResponse | null> {
    if (this.refreshSubject) {
      return this.refreshSubject.asObservable();
    }

    const rt = this.refreshToken;
    if (!rt) return of(null);

    this.refreshSubject = new BehaviorSubject<AuthResponse | null>(null);

    return this.http.post<AuthResponse>(`${environment.apiUrl}/auth/refresh`, { refreshToken: rt })
      .pipe(
        tap(res => {
          this.storeAuth(res);
          this.refreshSubject!.next(res);
          this.refreshSubject = null;
        }),
        catchError(() => {
          this.logout();
          this.refreshSubject = null;
          return of(null);
        })
      );
  }

  updateProfile(data: { username?: string; email?: string; avatarUrl?: string }): Observable<User> {
    return this.http.put<User>(`${environment.apiUrl}/auth/me`, data)
      .pipe(tap(user => this.userSubject.next(user)));
  }

  changePassword(currentPassword: string, newPassword: string): Observable<any> {
    return this.http.put(`${environment.apiUrl}/auth/me/password`, { currentPassword, newPassword });
  }

  uploadAvatar(formData: FormData): Observable<{ avatarUrl: string }> {
    return this.http.post<{ avatarUrl: string }>(`${environment.apiUrl}/auth/me/avatar`, formData);
  }

  uploadCover(formData: FormData): Observable<{ coverUrl: string }> {
    return this.http.post<{ coverUrl: string }>(`${environment.apiUrl}/auth/me/cover`, formData);
  }

  logout(): void {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    this.userSubject.next(null);
  }

  loadUser(): void {
    this.http.get<User>(`${environment.apiUrl}/auth/me`).subscribe({
      next: user => this.userSubject.next(user),
      error: () => {}
    });
  }

  private storeAuth(res: AuthResponse): void {
    localStorage.setItem('accessToken', res.accessToken);
    localStorage.setItem('refreshToken', res.refreshToken);
    this.userSubject.next({
      id: res.userId,
      username: res.username,
      email: res.email,
      createdAt: '',
      isAdmin: res.isAdmin
    } as User);
  }
}
