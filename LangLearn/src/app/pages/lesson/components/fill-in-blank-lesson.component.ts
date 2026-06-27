import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LessonDetail } from '../../../models/interfaces';

@Component({
  selector: 'app-fill-in-blank-lesson',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="fill-section">
      @if (!fillFinished) {
        <div class="fill-progress">
          <span>Question {{ currentFillIndex + 1 }} of {{ lesson.wordCards.length }}</span>
          <div class="progress-bar">
            <div class="progress-fill" [style.width]="((currentFillIndex + 1) / lesson.wordCards.length * 100) + '%'"></div>
          </div>
          <span class="fill-score-live">Score: {{ fillScore }}</span>
        </div>
        <div class="fill-card">
          <h2 class="fill-sentence">{{ getFillSentence(currentFillIndex) }}</h2>
          @if (fillHint && !fillSubmitted) {
            <p class="fill-hint">Hint: {{ getFillHint(currentFillIndex) }}</p>
          }
          <input class="fill-input" type="text" placeholder="Type the missing word..."
            [(ngModel)]="fillAnswer" (keyup.enter)="submitFill()"
            [disabled]="fillSubmitted" autocomplete="off">
          @if (!fillSubmitted) {
            <div class="fill-actions">
              <button class="btn btn-outline" (click)="showFillHint()">Show Hint</button>
              <button class="btn btn-primary" (click)="submitFill()" [disabled]="!fillAnswer">Check</button>
            </div>
          }
          @if (fillSubmitted) {
            <div class="fill-feedback" [class.correct]="isFillCorrect()" [class.wrong]="!isFillCorrect()">
              @if (isFillCorrect()) {
                <p class="feedback-icon">✓ Correct!</p>
              } @else {
                <p class="feedback-icon">✗ The correct answer is: <strong>{{ lesson.wordCards[currentFillIndex].translation }}</strong></p>
              }
              <p class="fill-explanation">{{ lesson.wordCards[currentFillIndex].exampleTranslation }}</p>
              <button class="btn btn-primary" (click)="nextFill()">
                {{ currentFillIndex < lesson.wordCards.length - 1 ? 'Next Question →' : 'See Results' }}
              </button>
            </div>
          }
        </div>
      } @else {
        <div class="fill-results">
          <div class="results-icon" [class.perfect]="fillScore === lesson.wordCards.length">
            {{ fillScore === lesson.wordCards.length ? '🏆' : fillScore >= lesson.wordCards.length * 0.7 ? '👏' : '📚' }}
          </div>
          <h2>Fill in the Blank Complete!</h2>
          <div class="score-display">
            <span class="score-value">{{ fillScore }}</span>
            <span class="score-sep">/</span>
            <span class="score-total">{{ lesson.wordCards.length }}</span>
          </div>
          <p class="score-percent">{{ getFillPercent() }}% correct</p>
          <div class="results-actions">
            <button class="btn btn-primary" (click)="resetFill()">Try Again</button>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .fill-section { margin-bottom: 2rem; }
    .fill-progress {
      display: flex; align-items: center; gap: 1rem; margin-bottom: 1.5rem;
      font-weight: 600; color: #1a1a2e; font-size: 0.95rem;
    }
    .progress-bar { flex: 1; height: 6px; background: #eee; border-radius: 3px; overflow: hidden; }
    .progress-fill { height: 100%; background: #ff5722; transition: width 0.3s; border-radius: 3px; }
    .fill-score-live { color: #ff5722; }
    .fill-card {
      background: #fff; padding: 2rem; border-radius: 12px;
      box-shadow: 0 2px 10px rgba(0,0,0,0.06);
    }
    .fill-sentence { color: #1a1a2e; font-size: 1.3rem; line-height: 1.8; margin-bottom: 1.5rem; }
    .fill-hint { color: #ff5722; font-style: italic; text-align: center; margin-bottom: 1rem; font-size: 0.95rem; }
    .fill-input {
      width: 100%; padding: 1rem; border: 2px solid #eee; border-radius: 10px;
      font-size: 1.1rem; text-align: center; box-sizing: border-box;
    }
    .fill-input:focus { outline: none; border-color: #ff5722; }
    .fill-input:disabled { background: #f5f5f5; }
    .fill-actions { display: flex; gap: 1rem; justify-content: center; margin-top: 1rem; }
    .fill-feedback { padding: 1.2rem; border-radius: 10px; margin-top: 1rem; text-align: center; }
    .fill-feedback.correct { background: #e8f5e9; color: #2e7d32; }
    .fill-feedback.wrong { background: #ffebee; color: #c62828; }
    .fill-explanation { color: #555; font-style: italic; margin: 0.5rem 0 1rem; }
    .fill-results {
      text-align: center; background: #fff; padding: 3rem 2rem;
      border-radius: 12px; box-shadow: 0 2px 10px rgba(0,0,0,0.06);
    }
    .results-icon { font-size: 3rem; margin-bottom: 1rem; }
    .results-icon.perfect { font-size: 4rem; }
    .score-display { margin: 1.5rem 0 0.5rem; }
    .score-value { font-size: 3rem; font-weight: 700; color: #1a1a2e; }
    .score-sep { font-size: 2rem; color: #ccc; margin: 0 0.3rem; }
    .score-total { font-size: 2rem; color: #888; }
    .score-percent { font-size: 1.1rem; color: #ff5722; font-weight: 600; margin: 0.5rem 0; }
    .results-actions { display: flex; gap: 1rem; justify-content: center; }
    .btn { padding: 0.8rem 2rem; border-radius: 8px; font-size: 1rem; cursor: pointer; border: none; transition: all 0.2s; }
    .btn-primary { background: #e94560; color: #fff; }
    .btn-primary:hover { background: #d63851; }
    .btn-outline { background: #fff; color: #333; border: 1px solid #ddd; }
    .btn-outline:hover { border-color: #e94560; color: #e94560; }
  `]
})
export class FillInBlankLessonComponent {
  @Input() lesson!: LessonDetail;
  @Output() completed = new EventEmitter<number>();

  currentFillIndex = 0;
  fillScore = 0;
  fillAnswer = '';
  fillSubmitted = false;
  fillFinished = false;
  fillHint = false;

  getFillSentence(index: number): string {
    if (!this.lesson) return '';
    const card = this.lesson.wordCards[index];
    const sentence = card.exampleSentence || '';
    return sentence.replace(/_+/g, '______');
  }

  getFillHint(index: number): string {
    if (!this.lesson) return '';
    const word = this.lesson.wordCards[index].translation;
    return word.substring(0, Math.ceil(word.length * 0.3)) + '...';
  }

  showFillHint() { this.fillHint = true; }

  isFillCorrect(): boolean {
    if (!this.lesson) return false;
    const expected = this.lesson.wordCards[this.currentFillIndex].translation.toLowerCase().trim();
    return this.fillAnswer.toLowerCase().trim() === expected;
  }

  submitFill() {
    if (!this.fillAnswer.trim()) return;
    this.fillSubmitted = true;
    if (this.isFillCorrect()) this.fillScore++;
  }

  nextFill() {
    if (!this.lesson) return;
    if (this.currentFillIndex < this.lesson.wordCards.length - 1) {
      this.currentFillIndex++;
      this.fillAnswer = '';
      this.fillSubmitted = false;
      this.fillHint = false;
    } else {
      this.fillFinished = true;
      this.completed.emit(this.getFillPercent());
    }
  }

  getFillPercent(): number {
    if (!this.lesson || this.lesson.wordCards.length === 0) return 0;
    return Math.round((this.fillScore / this.lesson.wordCards.length) * 100);
  }

  resetFill() {
    this.currentFillIndex = 0;
    this.fillScore = 0;
    this.fillAnswer = '';
    this.fillSubmitted = false;
    this.fillFinished = false;
    this.fillHint = false;
  }
}
