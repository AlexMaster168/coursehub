import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { ProgressService } from '../../services/progress.service';
import { LessonDetail } from '../../models/interfaces';
import { QuizLessonComponent } from './components/quiz-lesson.component';
import { ListeningLessonComponent } from './components/listening-lesson.component';
import { MatchingLessonComponent } from './components/matching-lesson.component';
import { FillInBlankLessonComponent } from './components/fill-in-blank-lesson.component';
import { FlashcardsLessonComponent } from './components/flashcards-lesson.component';
import { ReadingLessonComponent } from './components/reading-lesson.component';
import { VideoLessonComponent } from './components/video-lesson.component';

@Component({
  selector: 'app-lesson',
  standalone: true,
  imports: [
    CommonModule, RouterLink,
    QuizLessonComponent, ListeningLessonComponent, MatchingLessonComponent,
    FillInBlankLessonComponent, FlashcardsLessonComponent, ReadingLessonComponent,
    VideoLessonComponent
  ],
  template: `
    @if (lesson) {
      <div class="lesson-page">
        <div class="container">
          <a [routerLink]="['/courses', courseId]" class="back-link">← Back to Course</a>
          <div class="lesson-header">
            <span class="type-badge" [attr.data-type]="lesson.type">{{ lesson.type }}</span>
            <h1>{{ lesson.title }}</h1>
            @if (lesson.description) { <p>{{ lesson.description }}</p> }
            <span class="duration">{{ lesson.durationMinutes }} min</span>
          </div>

          @switch (lesson.type) {
            @case ('Quiz') {
              <app-quiz-lesson [lesson]="lesson" (completed)="onLessonCompleted($event)" />
            }
            @case ('Listening') {
              <app-listening-lesson [lesson]="lesson" (completed)="onLessonCompleted($event)" />
            }
            @case ('Matching') {
              <app-matching-lesson [lesson]="lesson" (completed)="onLessonCompleted($event)" />
            }
            @case ('FillInBlank') {
              <app-fill-in-blank-lesson [lesson]="lesson" (completed)="onLessonCompleted($event)" />
            }
            @case ('Flashcards') {
              <app-flashcards-lesson [lesson]="lesson" />
            }
            @case ('Reading') {
              <app-reading-lesson [lesson]="lesson" />
            }
            @case ('Grammar') {
              <app-reading-lesson [lesson]="lesson" />
            }
            @case ('Video') {
              <app-video-lesson [lesson]="lesson" />
            }
          }

          <div class="complete-section">
            @if (lessonCompleted) {
              <div class="completed-banner">
                <span class="completed-icon">✓</span>
                <div class="completed-text">
                  <strong>Lesson Completed!</strong>
                  <span>Score: {{ lessonScore }}% · +50 XP</span>
                </div>
                <a [routerLink]="['/courses', courseId]" class="btn btn-outline">Back to Course</a>
              </div>
            } @else {
              <button class="btn btn-primary btn-lg" (click)="completeLesson()">Complete Lesson +50 XP</button>
            }
          </div>
        </div>
      </div>
    }
  `,
  styles: [`
    .lesson-page { background: #f5f5f5; min-height: 80vh; padding: 2rem; }
    .container { max-width: 900px; margin: 0 auto; }
    .back-link { color: #e94560; text-decoration: none; font-weight: 500; display: inline-block; margin-bottom: 1.5rem; }
    .lesson-header { background: #fff; padding: 2rem; border-radius: 12px; margin-bottom: 2rem; box-shadow: 0 2px 10px rgba(0,0,0,0.06); }
    .type-badge {
      display: inline-block; background: #e94560; color: #fff;
      padding: 0.2rem 0.8rem; border-radius: 20px; font-size: 0.8rem; font-weight: 600; margin-bottom: 0.8rem;
      text-transform: uppercase; letter-spacing: 0.5px;
    }
    .type-badge[data-type="Quiz"] { background: #ff9800; }
    .type-badge[data-type="Reading"] { background: #4caf50; }
    .type-badge[data-type="Grammar"] { background: #2196f3; }
    .type-badge[data-type="Video"] { background: #9c27b0; }
    .type-badge[data-type="Listening"] { background: #00bcd4; }
    .type-badge[data-type="Matching"] { background: #9c27b0; }
    .type-badge[data-type="FillInBlank"] { background: #ff5722; }
    .type-badge[data-type="Flashcards"] { background: #e94560; }
    h1 { margin: 0 0 0.5rem; color: #1a1a2e; }
    .lesson-header p { color: #666; margin: 0 0 0.5rem; }
    .duration { color: #999; font-size: 0.9rem; }
    .complete-section { text-align: center; padding: 2rem 0; }
    .completed-banner {
      display: flex; align-items: center; gap: 1rem; justify-content: center;
      background: #f0fdf4; padding: 1.5rem 2rem; border-radius: 12px;
      border: 2px solid #28a745;
    }
    .completed-icon {
      width: 40px; height: 40px; background: #28a745; color: #fff;
      border-radius: 50%; display: flex; align-items: center; justify-content: center;
      font-size: 1.2rem; font-weight: 700; flex-shrink: 0;
    }
    .completed-text { display: flex; flex-direction: column; text-align: left; }
    .completed-text strong { color: #1a1a2e; font-size: 1.1rem; }
    .completed-text span { color: #28a745; font-size: 0.9rem; font-weight: 600; }
    .btn { padding: 0.8rem 2rem; border-radius: 8px; font-size: 1rem; cursor: pointer; border: none; transition: all 0.2s; }
    .btn-primary { background: #e94560; color: #fff; }
    .btn-primary:hover { background: #d63851; }
    .btn-outline { background: #fff; color: #333; border: 1px solid #ddd; }
    .btn-outline:hover { border-color: #e94560; color: #e94560; }
    .btn-lg { padding: 1rem 2.5rem; font-size: 1.1rem; }
  `]
})
export class LessonComponent implements OnInit {
  lesson: LessonDetail | null = null;
  courseId = 0;
  lessonCompleted = false;
  lessonScore = 0;

  constructor(
    private route: ActivatedRoute,
    private api: ApiService,
    private progress: ProgressService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.courseId = +this.route.snapshot.paramMap.get('courseId')!;
    const lessonId = +this.route.snapshot.paramMap.get('lessonId')!;
    this.api.getLesson(this.courseId, lessonId).subscribe({
      next: l => {
        this.lesson = l;
        this.cdr.detectChanges();
      },
      error: () => {}
    });
  }

  onLessonCompleted(score: number) {
    this.saveLessonProgress(score);
  }

  saveLessonProgress(score: number) {
    if (!this.lesson || this.lessonCompleted) return;
    this.progress.completeLesson(this.lesson.id, score).subscribe({
      next: () => {
        this.lessonCompleted = true;
        this.lessonScore = score;
        this.cdr.detectChanges();
      },
      error: () => {}
    });
  }

  completeLesson() {
    if (!this.lesson) return;
    this.saveLessonProgress(100);
  }
}
