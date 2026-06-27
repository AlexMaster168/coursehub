import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';
import { environment } from '../../../environments/environment';
import { Router } from '@angular/router';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="admin-page">
      <div class="container">
        <h1>Admin Panel</h1>

        @if (!auth.isAdmin) {
          <div class="access-denied">
            <h2>Access Denied</h2>
            <p>You need admin privileges to access this page.</p>
          </div>
        } @else {
          <div class="tabs">
            <button class="tab" [class.active]="activeTab === 'stats'" (click)="activeTab = 'stats'">Stats</button>
            <button class="tab" [class.active]="activeTab === 'courses'" (click)="activeTab = 'courses'">Courses</button>
            <button class="tab" [class.active]="activeTab === 'users'" (click)="activeTab = 'users'">Users</button>
            <button class="tab" [class.active]="activeTab === 'languages'" (click)="activeTab = 'languages'">Languages</button>
          </div>

          @if (activeTab === 'stats' && stats) {
            <div class="stats-grid">
              <div class="stat-card"><div class="stat-value">{{ stats.totalUsers }}</div><div class="stat-label">Users</div></div>
              <div class="stat-card"><div class="stat-value">{{ stats.totalCourses }}</div><div class="stat-label">Courses</div></div>
              <div class="stat-card"><div class="stat-value">{{ stats.totalLessons }}</div><div class="stat-label">Lessons</div></div>
              <div class="stat-card"><div class="stat-value">{{ stats.totalWords }}</div><div class="stat-label">Words</div></div>
              <div class="stat-card"><div class="stat-value">{{ stats.totalEnrollments }}</div><div class="stat-label">Enrollments</div></div>
            </div>
          }

          @if (activeTab === 'courses') {
            <div class="section">
              <div class="section-header">
                <h2>Courses</h2>
                <button class="btn btn-primary" (click)="showCourseForm = !showCourseForm">
                  {{ showCourseForm ? 'Cancel' : '+ New Course' }}
                </button>
              </div>

              @if (showCourseForm) {
                <div class="form-card">
                  <h3>{{ editingCourseId ? 'Edit Course' : 'New Course' }}</h3>
                  <form (ngSubmit)="saveCourse()">
                    <div class="form-row">
                      <div class="form-group">
                        <label>Title</label>
                        <input type="text" [(ngModel)]="courseForm.title" name="title" required>
                      </div>
                      <div class="form-group">
                        <label>Language</label>
                        <select [(ngModel)]="courseForm.languageId" name="languageId" required>
                          @for (lang of languages; track lang.id) {
                            <option [value]="lang.id">{{ lang.name }}</option>
                          }
                        </select>
                      </div>
                    </div>
                    <div class="form-group">
                      <label>Description</label>
                      <textarea [(ngModel)]="courseForm.description" name="description" rows="2"></textarea>
                    </div>
                    <div class="form-row">
                      <div class="form-group">
                        <label>Level</label>
                        <select [(ngModel)]="courseForm.level" name="level" required>
                          @for (level of levels; track level) {
                            <option [value]="level">{{ level }}</option>
                          }
                        </select>
                      </div>
                      <div class="form-group">
                        <label>Order</label>
                        <input type="number" [(ngModel)]="courseForm.orderIndex" name="orderIndex" required>
                      </div>
                    </div>
                    <button type="submit" class="btn btn-primary">{{ editingCourseId ? 'Update' : 'Create' }}</button>
                  </form>
                </div>
              }

              <div class="data-list">
                @for (course of courses; track course.id) {
                  <div class="data-item" [class.selected]="selectedCourseId === course.id" (click)="selectCourse(course.id)" style="cursor:pointer">
                    <div class="data-info">
                      <strong>{{ course.title }}</strong>
                      <span class="data-meta">{{ course.languageName }} · {{ course.level }} · {{ course.lessonCount }} lessons</span>
                    </div>
                    <div class="data-actions" (click)="$event.stopPropagation()">
                      <button class="btn btn-sm btn-primary" (click)="selectCourse(course.id)">Lessons</button>
                      <button class="btn btn-sm btn-outline" (click)="editCourse(course)">Edit</button>
                      <button class="btn btn-sm btn-danger" (click)="deleteCourse(course.id)">Delete</button>
                    </div>
                  </div>
                }
              </div>

              @if (selectedCourseId) {
                <div class="section nested">
                  <div class="section-header">
                    <h3>Lessons for: {{ getCourseTitle(selectedCourseId) }}</h3>
                    <button class="btn btn-primary btn-sm" (click)="showLessonForm = !showLessonForm">
                      {{ showLessonForm ? 'Cancel' : '+ New Lesson' }}
                    </button>
                  </div>

                  @if (showLessonForm) {
                    <div class="form-card">
                      <form (ngSubmit)="saveLesson()">
                        <div class="form-row">
                          <div class="form-group">
                            <label>Title</label>
                            <input type="text" [(ngModel)]="lessonForm.title" name="title" required>
                          </div>
                          <div class="form-group">
                            <label>Type</label>
                            <select [(ngModel)]="lessonForm.type" name="type" required>
                              @for (type of lessonTypes; track type) {
                                <option [value]="type">{{ type }}</option>
                              }
                            </select>
                          </div>
                        </div>
                        <div class="form-group">
                          <label>Description</label>
                          <input type="text" [(ngModel)]="lessonForm.description" name="description">
                        </div>
                        <div class="form-row">
                          <div class="form-group">
                            <label>Duration (min)</label>
                            <input type="number" [(ngModel)]="lessonForm.durationMinutes" name="durationMinutes" required>
                          </div>
                          <div class="form-group">
                            <label>Order</label>
                            <input type="number" [(ngModel)]="lessonForm.orderIndex" name="orderIndex" required>
                          </div>
                        </div>
                        <button type="submit" class="btn btn-primary">{{ editingLessonId ? 'Update' : 'Create' }}</button>
                      </form>
                    </div>
                  }

                  <div class="data-list">
                    @for (lesson of lessons; track lesson.id) {
                      <div class="data-item">
                        <div class="data-info">
                          <strong>{{ lesson.title }}</strong>
                          <span class="data-meta">{{ lesson.type }} · {{ lesson.durationMinutes }}min</span>
                        </div>
                        <div class="data-actions">
                          <button class="btn btn-sm btn-outline" (click)="manageWords(lesson.id)">Words</button>
                          <button class="btn btn-sm btn-outline" (click)="editLesson(lesson)">Edit</button>
                          <button class="btn btn-sm btn-danger" (click)="deleteLesson(lesson.id)">Delete</button>
                        </div>
                      </div>
                    }
                  </div>

                  @if (selectedLessonId) {
                    <div class="section nested">
                      <div class="section-header">
                        <h3>Words for: {{ getLessonTitle(selectedLessonId) }}</h3>
                        <button class="btn btn-primary btn-sm" (click)="showWordForm = !showWordForm">
                          {{ showWordForm ? 'Cancel' : '+ New Word' }}
                        </button>
                      </div>

                      @if (showWordForm) {
                        <div class="form-card">
                          <form (ngSubmit)="saveWord()">
                            <div class="form-row">
                              <div class="form-group">
                                <label>Word</label>
                                <input type="text" [(ngModel)]="wordForm.word" name="word" required>
                              </div>
                              <div class="form-group">
                                <label>Translation</label>
                                <input type="text" [(ngModel)]="wordForm.translation" name="translation" required>
                              </div>
                            </div>
                            <div class="form-group">
                              <label>Example Sentence</label>
                              <input type="text" [(ngModel)]="wordForm.exampleSentence" name="exampleSentence">
                            </div>
                            <div class="form-group">
                              <label>Example Translation</label>
                              <input type="text" [(ngModel)]="wordForm.exampleTranslation" name="exampleTranslation">
                            </div>
                            <div class="form-row">
                              <div class="form-group">
                                <label>Phonetic</label>
                                <input type="text" [(ngModel)]="wordForm.phonetic" name="phonetic">
                              </div>
                              <div class="form-group">
                                <label>Distractors (pipe-separated)</label>
                                <input type="text" [(ngModel)]="wordForm.distractors" name="distractors">
                              </div>
                            </div>
                            <button type="submit" class="btn btn-primary">{{ editingWordId ? 'Update' : 'Create' }}</button>
                          </form>
                        </div>
                      }

                      <div class="data-list">
                        @for (word of words; track word.id) {
                          <div class="data-item">
                            <div class="data-info">
                              <strong>{{ word.word }}</strong>
                              <span class="data-meta">→ {{ word.translation }}</span>
                            </div>
                            <div class="data-actions">
                              <button class="btn btn-sm btn-outline" (click)="editWord(word)">Edit</button>
                              <button class="btn btn-sm btn-danger" (click)="deleteWord(word.id)">Delete</button>
                            </div>
                          </div>
                        }
                      </div>
                    </div>
                  }
                </div>
              }
            </div>
          }

          @if (activeTab === 'users') {
            <div class="section">
              <h2>Users</h2>
              <div class="data-list">
                @for (user of users; track user.id) {
                  <div class="data-item">
                    <div class="data-info">
                      <strong>{{ user.username }}</strong>
                      <span class="data-meta">{{ user.email }} · {{ user.isAdmin ? 'Admin' : 'User' }}</span>
                    </div>
                    <div class="data-actions">
                      <button class="btn btn-sm btn-outline" (click)="toggleAdmin(user.id)">
                        {{ user.isAdmin ? 'Remove Admin' : 'Make Admin' }}
                      </button>
                    </div>
                  </div>
                }
              </div>
            </div>
          }

          @if (activeTab === 'languages') {
            <div class="section">
              <div class="section-header">
                <h2>Languages</h2>
                <button class="btn btn-primary" (click)="showLangForm = !showLangForm">
                  {{ showLangForm ? 'Cancel' : '+ New Language' }}
                </button>
              </div>

              @if (showLangForm) {
                <div class="form-card">
                  <form (ngSubmit)="saveLanguage()">
                    <div class="form-row">
                      <div class="form-group">
                        <label>Name</label>
                        <input type="text" [(ngModel)]="langForm.name" name="name" required>
                      </div>
                      <div class="form-group">
                        <label>Code</label>
                        <input type="text" [(ngModel)]="langForm.code" name="code" required placeholder="en">
                      </div>
                      <div class="form-group">
                        <label>Flag Emoji</label>
                        <input type="text" [(ngModel)]="langForm.flagEmoji" name="flagEmoji" placeholder="🇬🇧">
                      </div>
                    </div>
                    <button type="submit" class="btn btn-primary">Create</button>
                  </form>
                </div>
              }

              <div class="data-list">
                @for (lang of languages; track lang.id) {
                  <div class="data-item">
                    <div class="data-info">
                      <strong>{{ lang.flagEmoji }} {{ lang.name }}</strong>
                      <span class="data-meta">{{ lang.code }}</span>
                    </div>
                  </div>
                }
              </div>
            </div>
          }
        }
      </div>
    </div>
  `,
  styles: [`
    .admin-page { background: #f5f5f5; min-height: 80vh; padding: 2rem; }
    .container { max-width: 1000px; margin: 0 auto; }
    h1 { color: #1a1a2e; margin-bottom: 1.5rem; }
    .access-denied { text-align: center; padding: 4rem; }
    .access-denied h2 { color: #c00; }
    .tabs { display: flex; gap: 0.5rem; margin-bottom: 2rem; border-bottom: 2px solid #eee; padding-bottom: 0.5rem; }
    .tab {
      padding: 0.6rem 1.2rem; border: none; background: none; cursor: pointer;
      font-size: 0.95rem; color: #666; border-radius: 8px 8px 0 0; transition: all 0.2s;
    }
    .tab.active { background: #e94560; color: #fff; }
    .tab:hover:not(.active) { background: #f0f0f0; }
    .stats-grid { display: grid; grid-template-columns: repeat(5, 1fr); gap: 1rem; margin-bottom: 2rem; }
    .stat-card {
      background: #fff; padding: 1.5rem; border-radius: 12px; text-align: center;
      box-shadow: 0 2px 10px rgba(0,0,0,0.06);
    }
    .stat-value { font-size: 2rem; font-weight: 700; color: #e94560; }
    .stat-label { color: #666; font-size: 0.85rem; margin-top: 0.3rem; }
    .section { background: #fff; padding: 1.5rem 2rem; border-radius: 12px; box-shadow: 0 2px 10px rgba(0,0,0,0.06); margin-bottom: 1.5rem; }
    .section.nested { margin-top: 1rem; background: #f9f9f9; }
    .section-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1rem; }
    .section-header h2, .section-header h3 { margin: 0; color: #1a1a2e; }
    .form-card { background: #f9f9f9; padding: 1.5rem; border-radius: 8px; margin-bottom: 1rem; }
    .form-row { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 1rem; }
    .form-group { margin-bottom: 1rem; }
    label { display: block; margin-bottom: 0.3rem; font-weight: 500; color: #333; font-size: 0.9rem; }
    input, select, textarea {
      width: 100%; padding: 0.6rem; border: 1px solid #ddd; border-radius: 6px;
      font-size: 0.95rem; box-sizing: border-box;
    }
    input:focus, select:focus, textarea:focus { outline: none; border-color: #e94560; }
    .data-list { display: flex; flex-direction: column; gap: 0.5rem; }
    .data-item {
      display: flex; justify-content: space-between; align-items: center;
      padding: 0.8rem 1rem; background: #f9f9f9; border-radius: 8px; transition: all 0.2s;
    }
    .data-item.selected { background: #e3f2fd; border-left: 3px solid #2196f3; }
    .data-info { display: flex; flex-direction: column; }
    .data-info strong { color: #1a1a2e; }
    .data-meta { color: #888; font-size: 0.85rem; }
    .data-actions { display: flex; gap: 0.5rem; }
    .btn { padding: 0.5rem 1rem; border-radius: 6px; font-size: 0.9rem; cursor: pointer; border: none; transition: all 0.2s; }
    .btn-primary { background: #e94560; color: #fff; }
    .btn-primary:hover { background: #d63851; }
    .btn-outline { background: #fff; color: #333; border: 1px solid #ddd; }
    .btn-outline:hover { border-color: #e94560; color: #e94560; }
    .btn-danger { background: #f44336; color: #fff; }
    .btn-danger:hover { background: #d32f2f; }
    .btn-sm { padding: 0.3rem 0.7rem; font-size: 0.8rem; }
    @media (max-width: 768px) { .stats-grid { grid-template-columns: repeat(2, 1fr); } }
  `]
})
export class AdminComponent implements OnInit {
  activeTab = 'stats';
  stats: any = null;
  courses: any[] = [];
  lessons: any[] = [];
  words: any[] = [];
  users: any[] = [];
  languages: any[] = [];

  showCourseForm = false;
  showLessonForm = false;
  showWordForm = false;
  showLangForm = false;

  editingCourseId: number | null = null;
  editingLessonId: number | null = null;
  editingWordId: number | null = null;

  selectedCourseId: number | null = null;
  selectedLessonId: number | null = null;

  courseForm = { title: '', description: '', level: 'A1', languageId: 1, orderIndex: 0 };
  lessonForm = { title: '', description: '', type: 'Flashcards', durationMinutes: 10, orderIndex: 1 };
  wordForm = { word: '', translation: '', exampleSentence: '', exampleTranslation: '', phonetic: '', distractors: '' };
  langForm = { name: '', code: '', flagEmoji: '' };

  levels = ['A1', 'A2', 'B1', 'B2', 'C1', 'C2'];
  lessonTypes = ['Flashcards', 'Quiz', 'Reading', 'Grammar', 'Video', 'Listening', 'Matching', 'FillInBlank'];

  constructor(private http: HttpClient, public auth: AuthService, private router: Router) {}

  ngOnInit() {
    if (!this.auth.isAdmin) return;
    this.loadStats();
    this.loadCourses();
    this.loadUsers();
    this.loadLanguages();
  }

  loadStats() {
    this.http.get(`${environment.apiUrl}/admin/stats`).subscribe((s: any) => this.stats = s);
  }

  loadCourses() {
    this.http.get<any[]>(`${environment.apiUrl}/admin/courses`).subscribe(c => this.courses = c);
  }

  loadUsers() {
    this.http.get<any[]>(`${environment.apiUrl}/admin/users`).subscribe(u => this.users = u);
  }

  loadLanguages() {
    this.http.get<any[]>(`${environment.apiUrl}/admin/languages`).subscribe(l => this.languages = l);
  }

  getCourseTitle(id: number): string {
    return this.courses.find(c => c.id === id)?.title || '';
  }

  getLessonTitle(id: number): string {
    return this.lessons.find(l => l.id === id)?.title || '';
  }

  editCourse(course: any) {
    this.editingCourseId = course.id;
    this.courseForm = { title: course.title, description: course.description || '', level: course.level, languageId: course.languageId, orderIndex: course.orderIndex };
    this.showCourseForm = true;
  }

  saveCourse() {
    const url = this.editingCourseId
      ? `${environment.apiUrl}/admin/courses/${this.editingCourseId}`
      : `${environment.apiUrl}/admin/courses`;
    const method = this.editingCourseId ? 'PUT' : 'POST';
    this.http.request(method, url, { body: this.courseForm }).subscribe(() => {
      this.showCourseForm = false;
      this.editingCourseId = null;
      this.courseForm = { title: '', description: '', level: 'A1', languageId: 1, orderIndex: 0 };
      this.loadCourses();
      this.loadStats();
    });
  }

  deleteCourse(id: number) {
    if (!confirm('Delete this course?')) return;
    this.http.delete(`${environment.apiUrl}/admin/courses/${id}`).subscribe(() => {
      this.loadCourses();
      this.loadStats();
    });
  }

  selectCourse(id: number) {
    this.selectedCourseId = id;
    this.selectedLessonId = null;
    this.words = [];
    this.http.get<any[]>(`${environment.apiUrl}/admin/courses/${id}/lessons`).subscribe(l => this.lessons = l);
  }

  editLesson(lesson: any) {
    this.editingLessonId = lesson.id;
    this.lessonForm = { title: lesson.title, description: lesson.description || '', type: lesson.type, durationMinutes: lesson.durationMinutes, orderIndex: lesson.orderIndex };
    this.showLessonForm = true;
  }

  saveLesson() {
    if (!this.selectedCourseId) return;
    const url = this.editingLessonId
      ? `${environment.apiUrl}/admin/lessons/${this.editingLessonId}`
      : `${environment.apiUrl}/admin/courses/${this.selectedCourseId}/lessons`;
    const method = this.editingLessonId ? 'PUT' : 'POST';
    this.http.request(method, url, { body: this.lessonForm }).subscribe(() => {
      this.showLessonForm = false;
      this.editingLessonId = null;
      this.lessonForm = { title: '', description: '', type: 'Flashcards', durationMinutes: 10, orderIndex: 1 };
      this.selectCourse(this.selectedCourseId!);
    });
  }

  deleteLesson(id: number) {
    if (!confirm('Delete this lesson?')) return;
    this.http.delete(`${environment.apiUrl}/admin/lessons/${id}`).subscribe(() => {
      if (this.selectedCourseId) this.selectCourse(this.selectedCourseId);
    });
  }

  manageWords(lessonId: number) {
    this.selectedLessonId = lessonId;
    this.http.get<any[]>(`${environment.apiUrl}/admin/lessons/${lessonId}/words`).subscribe(w => this.words = w);
  }

  editWord(word: any) {
    this.editingWordId = word.id;
    this.wordForm = { word: word.word, translation: word.translation, exampleSentence: word.exampleSentence || '', exampleTranslation: word.exampleTranslation || '', phonetic: word.phonetic || '', distractors: word.distractors || '' };
    this.showWordForm = true;
  }

  saveWord() {
    if (!this.selectedLessonId) return;
    const url = this.editingWordId
      ? `${environment.apiUrl}/admin/words/${this.editingWordId}`
      : `${environment.apiUrl}/admin/lessons/${this.selectedLessonId}/words`;
    const method = this.editingWordId ? 'PUT' : 'POST';
    this.http.request(method, url, { body: this.wordForm }).subscribe(() => {
      this.showWordForm = false;
      this.editingWordId = null;
      this.wordForm = { word: '', translation: '', exampleSentence: '', exampleTranslation: '', phonetic: '', distractors: '' };
      this.manageWords(this.selectedLessonId!);
    });
  }

  deleteWord(id: number) {
    if (!confirm('Delete this word?')) return;
    this.http.delete(`${environment.apiUrl}/admin/words/${id}`).subscribe(() => {
      if (this.selectedLessonId) this.manageWords(this.selectedLessonId);
    });
  }

  toggleAdmin(userId: number) {
    this.http.put(`${environment.apiUrl}/admin/users/${userId}/toggle-admin`, {}).subscribe(() => this.loadUsers());
  }

  saveLanguage() {
    this.http.post(`${environment.apiUrl}/admin/languages`, this.langForm).subscribe(() => {
      this.showLangForm = false;
      this.langForm = { name: '', code: '', flagEmoji: '' };
      this.loadLanguages();
    });
  }
}
