import { Component } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './services/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, CommonModule],
  template: `
    <nav class="navbar">
      <div class="nav-container">
        <a routerLink="/" class="nav-brand">LangLearn</a>
        <div class="nav-links">
          <a routerLink="/courses" routerLinkActive="active">Courses</a>
          @if (auth.isLoggedIn) {
            <a routerLink="/dashboard" routerLinkActive="active">Dashboard</a>
            <a routerLink="/flashcards" routerLinkActive="active">Flashcards</a>
            @if (auth.isAdmin) {
              <a routerLink="/admin" routerLinkActive="active">Admin</a>
            }
            <a routerLink="/profile" routerLinkActive="active">Profile</a>
            <button class="btn btn-outline" (click)="doLogout()">Logout</button>
          } @else {
            <a routerLink="/login" routerLinkActive="active">Login</a>
            <a routerLink="/register" class="btn btn-primary">Sign Up</a>
          }
        </div>
      </div>
    </nav>
    <main>
      <router-outlet />
    </main>
  `,
  styles: [`
    .navbar {
      background: #1a1a2e;
      padding: 0.8rem 0;
      position: sticky;
      top: 0;
      z-index: 100;
      box-shadow: 0 2px 10px rgba(0,0,0,0.3);
    }
    .nav-container {
      max-width: 1200px;
      margin: 0 auto;
      padding: 0 2rem;
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
    .nav-brand {
      font-size: 1.5rem;
      font-weight: 700;
      color: #e94560;
      text-decoration: none;
    }
    .nav-links {
      display: flex;
      align-items: center;
      gap: 1.5rem;
    }
    .nav-links a {
      color: #eee;
      text-decoration: none;
      font-size: 0.95rem;
      transition: color 0.2s;
    }
    .nav-links a:hover, .nav-links a.active {
      color: #e94560;
    }

    .user-name {
      color: #aaa;
      font-size: 0.9rem;
    }
    .btn {
      padding: 0.5rem 1.2rem;
      border-radius: 6px;
      font-size: 0.9rem;
      cursor: pointer;
      border: none;
      text-decoration: none;
    }
    .btn-primary {
      background: #e94560;
      color: #fff;
    }
    .btn-outline {
      background: transparent;
      color: #eee;
      border: 1px solid #e94560;
    }
    main { min-height: calc(100vh - 60px); }
  `]
})
export class AppComponent {
  constructor(public auth: AuthService, private router: Router) {}

  doLogout() {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
