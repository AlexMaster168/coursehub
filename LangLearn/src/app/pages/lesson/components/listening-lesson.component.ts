import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LessonDetail } from '../../../models/interfaces';

@Component({
  selector: 'app-listening-lesson',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="listening-section">
      @if (!listeningFinished) {
        <div class="listening-progress">
          <span>Audio {{ currentListeningIndex + 1 }} of {{ lesson.wordCards.length }}</span>
          <div class="progress-bar">
            <div class="progress-fill" [style.width]="((currentListeningIndex + 1) / lesson.wordCards.length * 100) + '%'"></div>
          </div>
          <span class="listening-score-live">Score: {{ listeningScore }}</span>
        </div>
        <div class="listening-card">
          <div class="audio-placeholder" (click)="playAudio()">
            <span class="audio-icon">🔊</span>
            <p>Listen and type what you hear</p>
          </div>
          <div class="listening-word">{{ lesson.wordCards[currentListeningIndex].word }}</div>
          @if (listeningHint) {
            <p class="listening-hint">Hint: {{ getListeningHint(currentListeningIndex) }}</p>
          }
          <input class="listening-input" type="text" placeholder="Type what you hear..."
            [(ngModel)]="listeningAnswer" (keyup.enter)="submitListening()"
            [disabled]="listeningSubmitted" autocomplete="off">
          @if (!listeningSubmitted) {
            <div class="listening-actions">
              <button class="btn btn-outline" (click)="showListeningHint()">Show Hint</button>
              <button class="btn btn-primary" (click)="submitListening()" [disabled]="!listeningAnswer">Check</button>
            </div>
          }
          @if (listeningSubmitted) {
            <div class="listening-feedback" [class.correct]="isListeningCorrect()" [class.wrong]="!isListeningCorrect()">
              @if (isListeningCorrect()) {
                <p class="feedback-icon">✓ Correct!</p>
              } @else {
                <p class="feedback-icon">✗ The answer was: <strong>{{ lesson.wordCards[currentListeningIndex].translation }}</strong></p>
              }
              <p class="listening-explanation">{{ lesson.wordCards[currentListeningIndex].exampleTranslation }}</p>
              <button class="btn btn-primary" (click)="nextListening()">
                {{ currentListeningIndex < lesson.wordCards.length - 1 ? 'Next Audio →' : 'See Results' }}
              </button>
            </div>
          }
        </div>
      } @else {
        <div class="listening-results">
          <div class="results-icon" [class.perfect]="listeningScore === lesson.wordCards.length">
            {{ listeningScore === lesson.wordCards.length ? '🏆' : listeningScore >= lesson.wordCards.length * 0.7 ? '🎧' : '📚' }}
          </div>
          <h2>Listening Complete!</h2>
          <div class="score-display">
            <span class="score-value">{{ listeningScore }}</span>
            <span class="score-sep">/</span>
            <span class="score-total">{{ lesson.wordCards.length }}</span>
          </div>
          <p class="score-percent">{{ getListeningPercent() }}% correct</p>
          <div class="results-actions">
            <button class="btn btn-primary" (click)="resetListening()">Try Again</button>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .listening-section { margin-bottom: 2rem; }
    .listening-progress {
      display: flex; align-items: center; gap: 1rem; margin-bottom: 1.5rem;
      font-weight: 600; color: #1a1a2e; font-size: 0.95rem;
    }
    .progress-bar { flex: 1; height: 6px; background: #eee; border-radius: 3px; overflow: hidden; }
    .progress-fill { height: 100%; background: #00bcd4; transition: width 0.3s; border-radius: 3px; }
    .listening-score-live { color: #00bcd4; }
    .listening-card {
      background: #fff; padding: 2rem; border-radius: 12px;
      box-shadow: 0 2px 10px rgba(0,0,0,0.06);
    }
    .audio-placeholder {
      background: linear-gradient(135deg, #00bcd4, #0097a7); color: #fff;
      padding: 2rem; border-radius: 12px; text-align: center;
      cursor: pointer; margin-bottom: 1.5rem; transition: transform 0.2s;
    }
    .audio-placeholder:hover { transform: scale(1.02); }
    .audio-icon { font-size: 3rem; display: block; margin-bottom: 0.5rem; }
    .listening-word { font-size: 1.5rem; font-weight: 600; color: #1a1a2e; text-align: center; margin-bottom: 1rem; }
    .listening-hint { color: #00bcd4; font-style: italic; text-align: center; margin-bottom: 1rem; font-size: 0.95rem; }
    .listening-input {
      width: 100%; padding: 1rem; border: 2px solid #eee; border-radius: 10px;
      font-size: 1.1rem; text-align: center; box-sizing: border-box;
    }
    .listening-input:focus { outline: none; border-color: #00bcd4; }
    .listening-input:disabled { background: #f5f5f5; }
    .listening-actions { display: flex; gap: 1rem; justify-content: center; margin-top: 1rem; }
    .listening-feedback { padding: 1.2rem; border-radius: 10px; margin-top: 1rem; text-align: center; }
    .listening-feedback.correct { background: #e8f5e9; color: #2e7d32; }
    .listening-feedback.wrong { background: #ffebee; color: #c62828; }
    .listening-explanation { color: #555; font-style: italic; margin: 0.5rem 0 1rem; }
    .listening-results {
      text-align: center; background: #fff; padding: 3rem 2rem;
      border-radius: 12px; box-shadow: 0 2px 10px rgba(0,0,0,0.06);
    }
    .results-icon { font-size: 3rem; margin-bottom: 1rem; }
    .results-icon.perfect { font-size: 4rem; }
    .score-display { margin: 1.5rem 0 0.5rem; }
    .score-value { font-size: 3rem; font-weight: 700; color: #1a1a2e; }
    .score-sep { font-size: 2rem; color: #ccc; margin: 0 0.3rem; }
    .score-total { font-size: 2rem; color: #888; }
    .score-percent { font-size: 1.1rem; color: #00bcd4; font-weight: 600; margin: 0.5rem 0; }
    .results-actions { display: flex; gap: 1rem; justify-content: center; }
    .btn { padding: 0.8rem 2rem; border-radius: 8px; font-size: 1rem; cursor: pointer; border: none; transition: all 0.2s; }
    .btn-primary { background: #e94560; color: #fff; }
    .btn-primary:hover { background: #d63851; }
    .btn-outline { background: #fff; color: #333; border: 1px solid #ddd; }
    .btn-outline:hover { border-color: #e94560; color: #e94560; }
  `]
})
export class ListeningLessonComponent {
  @Input() lesson!: LessonDetail;
  @Output() completed = new EventEmitter<number>();

  currentListeningIndex = 0;
  listeningScore = 0;
  listeningAnswer = '';
  listeningSubmitted = false;
  listeningFinished = false;
  listeningHint = false;

  playAudio() {
    if (!this.lesson) return;
    const card = this.lesson.wordCards[this.currentListeningIndex];
    const utterance = new SpeechSynthesisUtterance(card.word);
    utterance.lang = this.getLangCode();
    utterance.rate = 0.8;
    speechSynthesis.speak(utterance);
  }

  getLangCode(): string {
    const title = this.lesson?.title.toLowerCase() || '';
    if (title.includes('spanish') || title.includes('español')) return 'es-ES';
    if (title.includes('french') || title.includes('français')) return 'fr-FR';
    if (title.includes('german') || title.includes('deutsch')) return 'de-DE';
    if (title.includes('japanese') || title.includes('日本語')) return 'ja-JP';
    return 'en-US';
  }

  getListeningHint(index: number): string {
    if (!this.lesson) return '';
    const word = this.lesson.wordCards[index].translation;
    return word.substring(0, Math.ceil(word.length * 0.4)) + '...';
  }

  showListeningHint() { this.listeningHint = true; }

  isListeningCorrect(): boolean {
    if (!this.lesson) return false;
    const expected = this.lesson.wordCards[this.currentListeningIndex].translation.toLowerCase().trim();
    return this.listeningAnswer.toLowerCase().trim() === expected;
  }

  submitListening() {
    if (!this.listeningAnswer.trim()) return;
    this.listeningSubmitted = true;
    if (this.isListeningCorrect()) this.listeningScore++;
  }

  nextListening() {
    if (!this.lesson) return;
    if (this.currentListeningIndex < this.lesson.wordCards.length - 1) {
      this.currentListeningIndex++;
      this.listeningAnswer = '';
      this.listeningSubmitted = false;
      this.listeningHint = false;
    } else {
      this.listeningFinished = true;
      this.completed.emit(this.getListeningPercent());
    }
  }

  getListeningPercent(): number {
    if (!this.lesson || this.lesson.wordCards.length === 0) return 0;
    return Math.round((this.listeningScore / this.lesson.wordCards.length) * 100);
  }

  resetListening() {
    this.currentListeningIndex = 0;
    this.listeningScore = 0;
    this.listeningAnswer = '';
    this.listeningSubmitted = false;
    this.listeningFinished = false;
    this.listeningHint = false;
  }
}
