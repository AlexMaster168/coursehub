import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { ProgressService } from '../../services/progress.service';
import { CourseDetail, CourseProgress, LessonProgress } from '../../models/interfaces';

@Component({
  selector: 'app-course-detail',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    @if (loading) {
      <div class="loading-state">
        <div class="spinner"></div>
        <p>Loading course...</p>
      </div>
    } @else if (error) {
      <div class="error-state">
        <h2>Could not load course</h2>
        <p>{{ error }}</p>
        <a routerLink="/courses" class="btn btn-primary">Back to Courses</a>
      </div>
    } @else if (course) {
      <div class="detail-page">
        <div class="course-header">
          <div class="container">
            <span class="level-badge">{{ course.level }}</span>
            <h1>{{ course.title }}</h1>
            <p>{{ course.languageName }} · {{ course.lessons.length }} lessons</p>
            @if (course.description) {
              <p class="desc">{{ course.description }}</p>
            }
            <div class="header-actions">
              @if (!enrolled) {
                <button class="btn btn-primary" (click)="enrollInCourse()">Enroll Now</button>
              } @else {
                <span class="enrolled-badge">Enrolled ✓</span>
              }
            </div>
            @if (enrolled && courseProgress) {
              <div class="progress-section">
                <div class="progress-info">
                  <span>{{ courseProgress.completedLessons }} / {{ courseProgress.totalLessons }} lessons completed</span>
                  <span class="progress-percent">{{ courseProgress.progressPercent }}%</span>
                </div>
                <div class="progress-bar-lg">
                  <div class="progress-fill-lg" [style.width.%]="courseProgress.progressPercent"></div>
                </div>
                @if (courseProgress.completedLessons === courseProgress.totalLessons && courseProgress.totalLessons > 0) {
                  <div class="course-complete-banner">Course Complete! 🎉</div>
                }
              </div>
            }
          </div>
        </div>

        <div class="container lessons-section">
          <h2>Lessons</h2>
          <div class="lesson-list">
            @for (lesson of course.lessons; track lesson.id; let i = $index) {
              <a [routerLink]="['/courses', course.id, 'lessons', lesson.id]" class="lesson-item" [class.completed]="isLessonCompleted(lesson.id)">
                <div class="lesson-number" [class.done]="isLessonCompleted(lesson.id)">
                  @if (isLessonCompleted(lesson.id)) {
                    <span class="check-icon">✓</span>
                  } @else {
                    {{ i + 1 }}
                  }
                </div>
                <div class="lesson-info">
                  <h3>{{ lesson.title }}</h3>
                  <span class="lesson-meta">{{ lesson.type }} · {{ lesson.durationMinutes }} min</span>
                </div>
                @if (isLessonCompleted(lesson.id)) {
                  <span class="score-badge">{{ getLessonScore(lesson.id) }}%</span>
                } @else {
                  <div class="lesson-arrow">→</div>
                }
              </a>
            } @empty {
              <p class="empty">No lessons available yet.</p>
            }
          </div>
        </div>
      </div>
    }
  `,
  styles: [`
    .course-header {
      background: linear-gradient(135deg, #1a1a2e 0%, #16213e 100%);
      padding: 3rem 0; color: #fff;
    }
    .container { max-width: 1000px; margin: 0 auto; padding: 0 2rem; }
    .level-badge {
      display: inline-block; background: rgba(233,69,96,0.15); color: #e94560;
      padding: 0.3rem 1rem; border-radius: 20px; font-weight: 700; font-size: 0.85rem; margin-bottom: 1rem;
    }
    h1 { margin: 0 0 0.5rem; font-size: 2.2rem; }
    .course-header p { margin: 0 0 0.5rem; color: #aaa; }
    .desc { color: #ccc; max-width: 600px; margin-bottom: 1.5rem !important; }
    .header-actions { margin-bottom: 1.5rem; }
    .btn { padding: 0.7rem 2rem; border-radius: 8px; font-size: 1rem; cursor: pointer; border: none; }
    .btn-primary { background: #e94560; color: #fff; }
    .btn-primary:hover { background: #d63851; }
    .enrolled-badge {
      display: inline-block; background: #28a745; color: #fff;
      padding: 0.5rem 1.5rem; border-radius: 8px; font-weight: 600;
    }
    .progress-section { margin-top: 0.5rem; }
    .progress-info {
      display: flex; justify-content: space-between; margin-bottom: 0.5rem;
      font-size: 0.95rem; color: #ccc;
    }
    .progress-percent { font-weight: 700; color: #e94560; }
    .progress-bar-lg {
      height: 8px; background: rgba(255,255,255,0.15); border-radius: 4px; overflow: hidden;
    }
    .progress-fill-lg {
      height: 100%; background: #e94560; border-radius: 4px; transition: width 0.5s;
    }
    .course-complete-banner {
      margin-top: 0.8rem; padding: 0.5rem 1rem; background: rgba(40,167,69,0.2);
      border-radius: 8px; font-weight: 600; color: #28a745; text-align: center;
    }
    .lessons-section { padding: 2rem 0; }
    .lessons-section h2 { margin-bottom: 1.5rem; color: #1a1a2e; }
    .lesson-list { display: flex; flex-direction: column; gap: 0.8rem; }
    .lesson-item {
      display: flex; align-items: center; gap: 1rem;
      padding: 1rem 1.2rem; background: #fff; border-radius: 10px;
      text-decoration: none; color: #333; box-shadow: 0 2px 8px rgba(0,0,0,0.06);
      transition: transform 0.2s, box-shadow 0.2s;
    }
    .lesson-item:hover { transform: translateX(4px); box-shadow: 0 4px 15px rgba(0,0,0,0.1); }
    .lesson-item.completed { background: #f0fdf4; border-left: 3px solid #28a745; }
    .lesson-number {
      width: 36px; height: 36px; background: #e94560; color: #fff;
      border-radius: 50%; display: flex; align-items: center; justify-content: center;
      font-weight: 700; font-size: 0.9rem; flex-shrink: 0;
    }
    .lesson-number.done { background: #28a745; }
    .check-icon { font-size: 1rem; }
    .lesson-info { flex: 1; }
    .lesson-info h3 { margin: 0; font-size: 1rem; }
    .lesson-meta { color: #666; font-size: 0.85rem; }
    .score-badge {
      background: #28a745; color: #fff; padding: 0.2rem 0.6rem;
      border-radius: 12px; font-size: 0.8rem; font-weight: 600;
    }
    .lesson-arrow { color: #ccc; font-size: 1.2rem; }
    .empty { text-align: center; color: #666; padding: 2rem; }
    .loading-state, .error-state { text-align: center; padding: 6rem 2rem; }
    .loading-state p, .error-state p { color: #666; margin: 1rem 0; }
    .error-state h2 { color: #c00; margin-bottom: 0.5rem; }
    .spinner { width: 40px; height: 40px; border: 4px solid #eee; border-top-color: #e94560; border-radius: 50%; margin: 0 auto 1rem; animation: spin 0.8s linear infinite; }
    @keyframes spin { to { transform: rotate(360deg); } }
  `]
})
export class CourseDetailComponent implements OnInit {
  course: CourseDetail | null = null;
  courseProgress: CourseProgress | null = null;
  enrolled = false;
  loading = true;
  error = '';
  private lessonProgressMap = new Map<number, LessonProgress>();

  constructor(
    private route: ActivatedRoute,
    private api: ApiService,
    private progress: ProgressService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    const id = +this.route.snapshot.paramMap.get('id')!;
    this.api.getCourse(id).subscribe({
      next: c => {
        this.course = c;
        this.loading = false;
        this.cdr.detectChanges();
        this.loadProgress(id);
      },
      error: () => {
        this.error = 'Course not found or server is unavailable.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadProgress(courseId: number) {
    this.progress.getCourseProgress(courseId).subscribe({
      next: (p) => {
        this.courseProgress = p;
        this.enrolled = true;
        this.lessonProgressMap.clear();
        p.lessons.forEach(lp => this.lessonProgressMap.set(lp.lessonId, lp));
        this.cdr.detectChanges();
      },
      error: () => {}
    });
  }

  isLessonCompleted(lessonId: number): boolean {
    return this.lessonProgressMap.get(lessonId)?.isCompleted ?? false;
  }

  getLessonScore(lessonId: number): number {
    return this.lessonProgressMap.get(lessonId)?.score ?? 0;
  }

  enrollInCourse() {
    if (!this.course) return;
    this.progress.enroll(this.course.id).subscribe({
      next: () => {
        this.enrolled = true;
        this.loadProgress(this.course!.id);
      },
      error: () => {}
    });
  }
}
