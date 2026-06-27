import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProgressService } from '../../services/progress.service';
import { WordToReview } from '../../models/interfaces';

@Component({
  selector: 'app-flashcards',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="flashcards-page">
      <div class="container">
        <h1>Review Flashcards</h1>

        @if (loading) {
          <div class="loading-state">
            <div class="spinner"></div>
            <p>Loading words...</p>
          </div>
        } @else if (error) {
          <div class="empty-state">
            <span class="empty-icon">⚠️</span>
            <h2>Could not load words</h2>
            <p>{{ error }}</p>
          </div>
        } @else if (words.length === 0 && !loading) {
          <div class="empty-state">
            <span class="empty-icon">🎉</span>
            <h2>All caught up!</h2>
            <p>No words to review right now. Come back later!</p>
          </div>
        }

        @if (words.length > 0) {
          <div class="review-progress">
            {{ currentIndex + 1 }} / {{ words.length }}
          </div>

          <div class="card-container">
            <div class="flashcard" [class.answered]="answered" (click)="!answered && reveal()">
              @if (!answered) {
                <div class="card-content">
                  <h2>{{ currentWord?.word }}</h2>
                  @if (currentWord?.exampleSentence) {
                    <p class="example">"{{ currentWord?.exampleSentence }}"</p>
                  }
                  <p class="tap-hint">Tap to reveal</p>
                </div>
              } @else {
                <div class="card-content answer">
                  <h3>{{ currentWord?.word }}</h3>
                  <h2>{{ currentWord?.translation }}</h2>
                  @if (currentWord?.exampleTranslation) {
                    <p class="example">"{{ currentWord?.exampleTranslation }}"</p>
                  }
                </div>
              }
            </div>
          </div>

          @if (answered) {
            <div class="answer-buttons">
              <button class="btn btn-wrong" (click)="review(false)">Again ✗</button>
              <button class="btn btn-correct" (click)="review(true)">Got it ✓</button>
            </div>
          }

          <div class="srs-info">
            <span>SRS Level: {{ currentWord?.srsLevel }}</span>
            <span>Lesson: {{ currentWord?.lessonTitle }}</span>
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .flashcards-page { background: #f5f5f5; min-height: 80vh; padding: 2rem; }
    .container { max-width: 600px; margin: 0 auto; text-align: center; }
    h1 { color: #1a1a2e; margin-bottom: 2rem; }
    .review-progress { color: #666; margin-bottom: 1rem; font-size: 1.1rem; }
    .card-container { perspective: 1000px; margin-bottom: 2rem; }
    .flashcard {
      background: #fff; border-radius: 16px; padding: 3rem 2rem;
      box-shadow: 0 4px 20px rgba(0,0,0,0.08); min-height: 250px;
      display: flex; align-items: center; justify-content: center;
      cursor: pointer; transition: transform 0.2s;
    }
    .flashcard:hover { transform: scale(1.02); }
    .card-content h2 { margin: 0; font-size: 2rem; color: #1a1a2e; }
    .card-content h3 { margin: 0 0 0.5rem; color: #999; font-size: 1rem; }
    .card-content.answer h2 { color: #e94560; }
    .example { color: #888; font-style: italic; margin-top: 1rem; }
    .tap-hint { color: #ccc; margin-top: 1.5rem; font-size: 0.9rem; }
    .answer-buttons { display: flex; gap: 1rem; margin-bottom: 2rem; }
    .btn {
      flex: 1; padding: 1rem; border-radius: 10px; font-size: 1.1rem;
      cursor: pointer; border: none; font-weight: 600; transition: transform 0.2s;
    }
    .btn:hover { transform: scale(1.03); }
    .btn-wrong { background: #fee; color: #c00; border: 2px solid #fcc; }
    .btn-correct { background: #e94560; color: #fff; }
    .srs-info { display: flex; justify-content: space-between; color: #999; font-size: 0.85rem; }
    .empty-state { padding: 4rem 0; }
    .empty-icon { font-size: 4rem; display: block; margin-bottom: 1rem; }
    .empty-state h2 { color: #1a1a2e; }
    .empty-state p { color: #666; }
    .loading-state { padding: 4rem 0; text-align: center; }
    .loading-state p { color: #666; margin-top: 1rem; }
    .spinner { width: 40px; height: 40px; border: 4px solid #eee; border-top-color: #e94560; border-radius: 50%; margin: 0 auto; animation: spin 0.8s linear infinite; }
    @keyframes spin { to { transform: rotate(360deg); } }
  `]
})
export class FlashcardsComponent implements OnInit {
  words: WordToReview[] = [];
  currentIndex = 0;
  loading = true;
  error = '';
  answered = false;

  get currentWord(): WordToReview | undefined {
    return this.words[this.currentIndex];
  }

  constructor(private progress: ProgressService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.progress.getWordsToReview().subscribe({
      next: (res) => { this.words = res.words; this.loading = false; this.cdr.detectChanges(); },
      error: () => { this.error = 'Server is unavailable. Make sure the API is running.'; this.loading = false; this.cdr.detectChanges(); }
    });
  }

  reveal() {
    this.answered = true;
  }

  review(isCorrect: boolean) {
    if (!this.currentWord) return;
    this.progress.reviewWord(this.currentWord.wordCardId, isCorrect).subscribe({
      next: () => {
        this.currentIndex++;
        this.answered = false;
        if (this.currentIndex >= this.words.length) {
          this.words = [];
        }
      }
    });
  }
}
