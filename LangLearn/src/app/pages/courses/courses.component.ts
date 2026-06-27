import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { ProgressService } from '../../services/progress.service';
import { AuthService } from '../../services/auth.service';
import { Language, Course, Enrollment } from '../../models/interfaces';

@Component({
  selector: 'app-courses',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="courses-page">
      <div class="container">
        <h1>Courses</h1>

        <div class="filters">
          <button class="filter-btn" [class.active]="!selectedLanguage" (click)="filterByLanguage(null)">All Languages</button>
          @for (lang of languages; track lang.id) {
            <button class="filter-btn" [class.active]="selectedLanguage === lang.id" (click)="filterByLanguage(lang.id)">
              {{ lang.flagEmoji }} {{ lang.name }}
            </button>
          }
        </div>

        <div class="level-filters">
          @for (level of levels; track level) {
            <button class="level-btn" [class.active]="selectedLevel === level" (click)="filterByLevel(level)">{{ level }}</button>
          }
          <button class="level-btn" [class.active]="!selectedLevel" (click)="filterByLevel(null)">All</button>
        </div>

        <div class="course-grid">
          @for (course of filteredCourses; track course.id) {
            <a [routerLink]="['/courses', course.id]" class="course-card" [class.enrolled]="isEnrolled(course.id)">
              <div class="course-image">
                <span class="level-badge">{{ course.level }}</span>
                @if (isEnrolled(course.id)) {
                  <span class="enrolled-tag">In Progress</span>
                }
              </div>
              <div class="course-body">
                <h3>{{ course.title }}</h3>
                <p class="course-meta">{{ course.languageName }} · {{ course.lessonCount }} lessons</p>
                @if (course.description) {
                  <p class="course-desc">{{ course.description }}</p>
                }
                @if (isEnrolled(course.id)) {
                  <div class="card-progress">
                    <div class="card-progress-bar">
                      <div class="card-progress-fill" [style.width.%]="getCourseProgressPercent(course.id)"></div>
                    </div>
                    <span class="card-progress-text">{{ getEnrolledInfo(course.id)?.completedLessons }} / {{ course.lessonCount }} lessons</span>
                  </div>
                }
              </div>
            </a>
          } @empty {
            <p class="empty">No courses found.</p>
          }
        </div>
      </div>
    </div>
  `,
  styles: [`
    .courses-page { background: #f5f5f5; min-height: 80vh; padding: 2rem; }
    .container { max-width: 1200px; margin: 0 auto; }
    h1 { color: #1a1a2e; margin-bottom: 1.5rem; }
    .filters { display: flex; flex-wrap: wrap; gap: 0.5rem; margin-bottom: 1rem; }
    .filter-btn {
      padding: 0.5rem 1rem; border: 1px solid #ddd; border-radius: 20px;
      background: #fff; cursor: pointer; font-size: 0.9rem; transition: all 0.2s;
    }
    .filter-btn.active { background: #e94560; color: #fff; border-color: #e94560; }
    .level-filters { display: flex; gap: 0.5rem; margin-bottom: 2rem; }
    .level-btn {
      padding: 0.4rem 1rem; border: 1px solid #ddd; border-radius: 20px;
      background: #fff; cursor: pointer; font-size: 0.85rem; font-weight: 600; transition: all 0.2s;
    }
    .level-btn.active { background: #1a1a2e; color: #fff; border-color: #1a1a2e; }
    .course-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 1.5rem; }
    .course-card {
      background: #fff; border-radius: 12px; overflow: hidden;
      text-decoration: none; color: #333;
      transition: transform 0.2s, box-shadow 0.2s;
      box-shadow: 0 2px 10px rgba(0,0,0,0.08);
    }
    .course-card:hover { transform: translateY(-4px); box-shadow: 0 12px 30px rgba(0,0,0,0.15); }
    .course-card.enrolled { border: 2px solid #28a745; }
    .course-image {
      height: 140px; background: linear-gradient(135deg, #e94560, #1a1a2e);
      display: flex; align-items: flex-start; justify-content: flex-end; padding: 1rem; position: relative;
    }
    .level-badge {
      background: rgba(255,255,255,0.95); color: #e94560; padding: 0.3rem 0.8rem;
      border-radius: 20px; font-weight: 700; font-size: 0.85rem;
    }
    .enrolled-tag {
      position: absolute; top: 1rem; left: 1rem;
      background: #28a745; color: #fff; padding: 0.2rem 0.6rem;
      border-radius: 12px; font-size: 0.75rem; font-weight: 600;
    }
    .course-body { padding: 1.2rem; }
    .course-body h3 { margin: 0 0 0.5rem; font-size: 1.1rem; }
    .course-meta { margin: 0 0 0.5rem; color: #666; font-size: 0.85rem; }
    .course-desc { margin: 0; color: #888; font-size: 0.85rem; display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; overflow: hidden; }
    .card-progress { margin-top: 0.8rem; }
    .card-progress-bar { height: 4px; background: #eee; border-radius: 2px; overflow: hidden; }
    .card-progress-fill { height: 100%; background: #28a745; border-radius: 2px; transition: width 0.3s; }
    .card-progress-text { display: block; margin-top: 0.3rem; font-size: 0.8rem; color: #28a745; font-weight: 600; }
    .empty { text-align: center; color: #666; padding: 3rem; grid-column: 1/-1; }
  `]
})
export class CoursesComponent implements OnInit {
  languages: Language[] = [];
  courses: Course[] = [];
  filteredCourses: Course[] = [];
  selectedLanguage: number | null = null;
  selectedLevel: string | null = null;
  levels = ['A1', 'A2', 'B1', 'B2', 'C1'];
  enrollments: Enrollment[] = [];
  private enrollmentMap = new Map<number, Enrollment>();

  constructor(private api: ApiService, private route: ActivatedRoute, private progress: ProgressService, private auth: AuthService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.route.queryParams.subscribe(params => {
      if (params['languageId']) this.selectedLanguage = +params['languageId'];
    });

    this.api.getLanguages().subscribe({ next: l => { this.languages = l; this.cdr.detectChanges(); }, error: () => {} });
    this.api.getCourses().subscribe({ next: c => { this.courses = c; this.applyFilters(); this.cdr.detectChanges(); }, error: () => {} });
    if (this.auth.isLoggedIn) {
      this.progress.getEnrollments().subscribe({ next: e => { this.enrollments = e; e.forEach(en => this.enrollmentMap.set(en.courseId, en)); this.cdr.detectChanges(); }, error: () => {} });
    }
  }

  isEnrolled(courseId: number): boolean {
    return this.enrollmentMap.has(courseId);
  }

  getEnrolledInfo(courseId: number): Enrollment | undefined {
    return this.enrollmentMap.get(courseId);
  }

  getCourseProgressPercent(courseId: number): number {
    const e = this.enrollmentMap.get(courseId);
    if (!e || e.totalLessons === 0) return 0;
    return (e.completedLessons / e.totalLessons) * 100;
  }

  filterByLanguage(id: number | null) {
    this.selectedLanguage = id;
    this.applyFilters();
  }

  filterByLevel(level: string | null) {
    this.selectedLevel = level;
    this.applyFilters();
  }

  private applyFilters() {
    this.filteredCourses = this.courses.filter(c => {
      if (this.selectedLanguage && c.languageId !== this.selectedLanguage) return false;
      if (this.selectedLevel && c.level !== this.selectedLevel) return false;
      return true;
    });
  }
}
