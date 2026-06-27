import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink],
  template: `
    <div class="auth-page">
      <div class="auth-card">
        <h1>Create Account</h1>
        <p>Start your language learning journey</p>
        @if (error) { <div class="error">{{ error }}</div> }
        <form (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label>Username</label>
            <input type="text" [(ngModel)]="username" name="username" required placeholder="Choose a username">
          </div>
          <div class="form-group">
            <label>Email</label>
            <input type="email" [(ngModel)]="email" name="email" required placeholder="your@email.com">
          </div>
          <div class="form-group">
            <label>Password</label>
            <input type="password" [(ngModel)]="password" name="password" required placeholder="Min 6 characters">
          </div>
          <button type="submit" class="btn btn-primary full" [disabled]="loading">
            {{ loading ? 'Creating...' : 'Sign Up' }}
          </button>
        </form>
        <p class="switch">Already have an account? <a routerLink="/login">Log in</a></p>
      </div>
    </div>
  `,
  styles: [`
    .auth-page {
      display: flex; align-items: center; justify-content: center;
      min-height: 80vh; background: #f5f5f5;
    }
    .auth-card {
      background: #fff; padding: 3rem; border-radius: 16px;
      box-shadow: 0 4px 20px rgba(0,0,0,0.08); width: 100%; max-width: 400px;
    }
    h1 { text-align: center; color: #1a1a2e; margin-bottom: 0.3rem; }
    p { text-align: center; color: #666; margin-bottom: 1.5rem; }
    .form-group { margin-bottom: 1rem; }
    label { display: block; margin-bottom: 0.4rem; font-weight: 500; color: #333; }
    input {
      width: 100%; padding: 0.75rem; border: 1px solid #ddd; border-radius: 8px;
      font-size: 1rem; box-sizing: border-box;
    }
    input:focus { outline: none; border-color: #e94560; }
    .btn { padding: 0.8rem; border-radius: 8px; font-size: 1rem; cursor: pointer; border: none; }
    .btn-primary { background: #e94560; color: #fff; }
    .full { width: 100%; margin-top: 0.5rem; }
    .error { background: #fee; color: #c00; padding: 0.7rem; border-radius: 8px; margin-bottom: 1rem; text-align: center; }
    .switch { text-align: center; margin-top: 1.5rem; }
    .switch a { color: #e94560; text-decoration: none; font-weight: 500; }
  `]
})
export class RegisterComponent {
  username = '';
  email = '';
  password = '';
  loading = false;
  error = '';

  constructor(private auth: AuthService, private router: Router) {}

  onSubmit() {
    this.loading = true;
    this.error = '';
    this.auth.register(this.username, this.email, this.password).subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err) => { this.error = err.error?.error || 'Registration failed'; this.loading = false; }
    });
  }
}
