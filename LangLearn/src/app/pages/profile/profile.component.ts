import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { User } from '../../models/interfaces';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="profile-page">
      <div class="container">
        <h1>Profile Settings</h1>

        @if (user) {
          <div class="profile-header">
            <div class="cover-photo" [style.backgroundImage]="user.coverUrl ? 'url(' + user.coverUrl + ')' : ''">
              <label class="cover-upload">
                <input type="file" accept="image/*" (change)="uploadCover($event)" hidden>
                <span>Change Cover</span>
              </label>
            </div>
            <div class="avatar-section">
              <div class="avatar" [style.backgroundImage]="user.avatarUrl ? 'url(' + user.avatarUrl + ')' : ''">
                @if (!user.avatarUrl) {
                  <span class="avatar-placeholder">{{ user.username.charAt(0).toUpperCase() }}</span>
                }
                <label class="avatar-upload">
                  <input type="file" accept="image/*" (change)="uploadAvatar($event)" hidden>
                  <span>📷</span>
                </label>
              </div>
            </div>
          </div>

          @if (successMessage) {
            <div class="success">{{ successMessage }}</div>
          }
          @if (errorMessage) {
            <div class="error">{{ errorMessage }}</div>
          }

          <div class="settings-section">
            <h2>Personal Information</h2>
            <form (ngSubmit)="updateProfile()">
              <div class="form-row">
                <div class="form-group">
                  <label>Username</label>
                  <input type="text" [(ngModel)]="username" name="username" required>
                </div>
                <div class="form-group">
                  <label>Email</label>
                  <input type="email" [(ngModel)]="email" name="email" required>
                </div>
              </div>
              <button type="submit" class="btn btn-primary" [disabled]="saving">
                {{ saving ? 'Saving...' : 'Save Changes' }}
              </button>
            </form>
          </div>

          <div class="settings-section">
            <h2>Change Password</h2>
            <form (ngSubmit)="changePassword()">
              <div class="form-group">
                <label>Current Password</label>
                <input type="password" [(ngModel)]="currentPassword" name="currentPassword" required>
              </div>
              <div class="form-group">
                <label>New Password</label>
                <input type="password" [(ngModel)]="newPassword" name="newPassword" required placeholder="Min 6 characters">
              </div>
              <button type="submit" class="btn btn-primary" [disabled]="changingPassword">
                {{ changingPassword ? 'Changing...' : 'Change Password' }}
              </button>
            </form>
          </div>

          <div class="settings-section">
            <h2>Account Info</h2>
            <div class="info-grid">
              <div class="info-item">
                <span class="info-label">Member since</span>
                <span class="info-value">{{ user.createdAt | date:'mediumDate' }}</span>
              </div>
              <div class="info-item">
                <span class="info-label">Role</span>
                <span class="info-value">{{ user.isAdmin ? 'Admin' : 'User' }}</span>
              </div>
            </div>
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .profile-page { background: #f5f5f5; min-height: 80vh; padding: 2rem; }
    .container { max-width: 700px; margin: 0 auto; }
    h1 { color: #1a1a2e; margin-bottom: 2rem; }
    .profile-header { margin-bottom: 2rem; }
    .cover-photo {
      height: 200px; border-radius: 12px; background: linear-gradient(135deg, #1a1a2e, #16213e);
      background-size: cover; background-position: center; position: relative;
      display: flex; align-items: flex-end; justify-content: flex-end; padding: 1rem;
    }
    .cover-upload {
      cursor: pointer; background: rgba(0,0,0,0.5); color: #fff; padding: 0.4rem 0.8rem;
      border-radius: 6px; font-size: 0.85rem; transition: background 0.2s;
    }
    .cover-upload:hover { background: rgba(0,0,0,0.7); }
    .avatar-section { display: flex; justify-content: center; margin-top: -50px; position: relative; z-index: 1; }
    .avatar {
      width: 100px; height: 100px; border-radius: 50%; background: #e94560;
      border: 4px solid #fff; box-shadow: 0 2px 10px rgba(0,0,0,0.15);
      display: flex; align-items: center; justify-content: center;
      background-size: cover; background-position: center; position: relative;
    }
    .avatar-placeholder { font-size: 2.5rem; font-weight: 700; color: #fff; }
    .avatar-upload {
      position: absolute; bottom: 0; right: 0; background: #fff; border-radius: 50%;
      width: 30px; height: 30px; display: flex; align-items: center; justify-content: center;
      cursor: pointer; box-shadow: 0 2px 5px rgba(0,0,0,0.2); font-size: 0.9rem;
    }
    .settings-section {
      background: #fff; padding: 1.5rem 2rem; border-radius: 12px;
      box-shadow: 0 2px 10px rgba(0,0,0,0.06); margin-bottom: 1.5rem;
    }
    .settings-section h2 { margin: 0 0 1.5rem; color: #1a1a2e; font-size: 1.2rem; }
    .form-row { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; }
    .form-group { margin-bottom: 1rem; }
    label { display: block; margin-bottom: 0.4rem; font-weight: 500; color: #333; }
    input {
      width: 100%; padding: 0.75rem; border: 1px solid #ddd; border-radius: 8px;
      font-size: 1rem; box-sizing: border-box;
    }
    input:focus { outline: none; border-color: #e94560; }
    .btn { padding: 0.8rem 2rem; border-radius: 8px; font-size: 1rem; cursor: pointer; border: none; }
    .btn-primary { background: #e94560; color: #fff; }
    .btn-primary:hover { background: #d63851; }
    .success { background: #e8f5e9; color: #2e7d32; padding: 0.7rem; border-radius: 8px; margin-bottom: 1rem; text-align: center; }
    .error { background: #fee; color: #c00; padding: 0.7rem; border-radius: 8px; margin-bottom: 1rem; text-align: center; }
    .info-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; }
    .info-item { display: flex; flex-direction: column; }
    .info-label { color: #666; font-size: 0.85rem; }
    .info-value { color: #1a1a2e; font-weight: 600; }
    @media (max-width: 600px) { .form-row { grid-template-columns: 1fr; } }
  `]
})
export class ProfileComponent implements OnInit {
  user: User | null = null;
  username = '';
  email = '';
  currentPassword = '';
  newPassword = '';
  saving = false;
  changingPassword = false;
  successMessage = '';
  errorMessage = '';

  constructor(private auth: AuthService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.auth.user$.subscribe(user => {
      this.user = user;
      if (user) {
        this.username = user.username;
        this.email = user.email;
      }
      this.cdr.detectChanges();
    });
  }

  updateProfile() {
    this.saving = true;
    this.successMessage = '';
    this.errorMessage = '';
    this.auth.updateProfile({ username: this.username, email: this.email }).subscribe({
      next: () => {
        this.saving = false;
        this.successMessage = 'Profile updated successfully!';
      },
      error: (err) => {
        this.saving = false;
        this.errorMessage = err.error?.error || 'Failed to update profile';
      }
    });
  }

  changePassword() {
    if (this.newPassword.length < 6) {
      this.errorMessage = 'New password must be at least 6 characters';
      return;
    }
    this.changingPassword = true;
    this.successMessage = '';
    this.errorMessage = '';
    this.auth.changePassword(this.currentPassword, this.newPassword).subscribe({
      next: () => {
        this.changingPassword = false;
        this.successMessage = 'Password changed successfully!';
        this.currentPassword = '';
        this.newPassword = '';
      },
      error: (err) => {
        this.changingPassword = false;
        this.errorMessage = err.error?.error || 'Failed to change password';
      }
    });
  }

  uploadAvatar(event: Event) {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;
    const formData = new FormData();
    formData.append('file', input.files[0]);
    this.auth.uploadAvatar(formData).subscribe({
      next: (res) => {
        if (this.user) this.user.avatarUrl = res.avatarUrl;
        this.auth.loadUser();
        this.successMessage = 'Avatar updated!';
      },
      error: () => this.errorMessage = 'Failed to upload avatar'
    });
  }

  uploadCover(event: Event) {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;
    const formData = new FormData();
    formData.append('file', input.files[0]);
    this.auth.uploadCover(formData).subscribe({
      next: (res) => {
        if (this.user) this.user.coverUrl = res.coverUrl;
        this.auth.loadUser();
        this.successMessage = 'Cover photo updated!';
      },
      error: () => this.errorMessage = 'Failed to upload cover'
    });
  }
}
