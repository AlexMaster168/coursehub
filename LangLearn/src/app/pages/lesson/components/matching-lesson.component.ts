import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LessonDetail, WordCard } from '../../../models/interfaces';

@Component({
  selector: 'app-matching-lesson',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="matching-section">
      @if (!matchingFinished) {
        <div class="matching-progress">
          <span>Pairs matched: {{ matchedPairs.size }} / {{ lesson.wordCards.length }}</span>
          <div class="progress-bar">
            <div class="progress-fill" [style.width]="(matchedPairs.size / lesson.wordCards.length * 100) + '%'"></div>
          </div>
        </div>
        <p class="matching-instruction">Match each word with its translation. Click a word, then click its match.</p>
        <div class="matching-grid">
          <div class="matching-column">
            <h3>Words</h3>
            @for (card of matchingLeftCards; track card.id) {
              <button class="match-card" [class.selected]="matchingSelectedLeft === card.id" [class.matched]="matchedPairs.has(card.id)"
                (click)="selectMatchingLeft(card.id)" [disabled]="matchedPairs.has(card.id)">
                {{ card.word }}
              </button>
            }
          </div>
          <div class="matching-column">
            <h3>Translations</h3>
            @for (card of matchingRightCards; track card.id) {
              <button class="match-card match-right" [class.selected]="matchingSelectedRight === card.id" [class.matched]="isRightMatched(card.id)"
                [class.wrong-match]="wrongMatchId === card.id"
                (click)="selectMatchingRight(card.id)" [disabled]="isRightMatched(card.id)">
                {{ card.translation }}
              </button>
            }
          </div>
        </div>
      } @else {
        <div class="matching-results">
          <div class="results-icon" [class.perfect]="matchingMistakes === 0">
            {{ matchingMistakes === 0 ? '🏆' : '👏' }}
          </div>
          <h2>Matching Complete!</h2>
          <p>You matched all {{ lesson.wordCards.length }} pairs with {{ matchingMistakes }} mistakes.</p>
          <div class="results-actions">
            <button class="btn btn-primary" (click)="resetMatching()">Try Again</button>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .matching-section { margin-bottom: 2rem; }
    .matching-progress {
      display: flex; align-items: center; gap: 1rem; margin-bottom: 1rem;
      font-weight: 600; color: #1a1a2e; font-size: 0.95rem;
    }
    .progress-bar { flex: 1; height: 6px; background: #eee; border-radius: 3px; overflow: hidden; }
    .progress-fill { height: 100%; background: #9c27b0; transition: width 0.3s; border-radius: 3px; }
    .matching-instruction { color: #666; margin-bottom: 1.5rem; text-align: center; }
    .matching-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 2rem; }
    .matching-column h3 { margin-bottom: 1rem; color: #1a1a2e; text-align: center; }
    .match-card {
      display: block; width: 100%; padding: 1rem; margin-bottom: 0.8rem;
      border: 2px solid #eee; border-radius: 10px; background: #fff;
      cursor: pointer; text-align: center; font-size: 1rem; font-weight: 500;
      transition: all 0.2s; color: #333;
    }
    .match-card:hover:not(:disabled) { border-color: #9c27b0; background: #f3e5f5; }
    .match-card.selected { border-color: #9c27b0; background: #f3e5f5; }
    .match-card.matched { border-color: #4caf50; background: #e8f5e9; color: #2e7d32; cursor: default; }
    .match-card.wrong-match { border-color: #f44336; background: #ffebee; animation: shake 0.4s; }
    @keyframes shake { 0%,100% { transform: translateX(0); } 25% { transform: translateX(-5px); } 75% { transform: translateX(5px); } }
    .matching-results {
      text-align: center; background: #fff; padding: 3rem 2rem;
      border-radius: 12px; box-shadow: 0 2px 10px rgba(0,0,0,0.06);
    }
    .results-icon { font-size: 3rem; margin-bottom: 1rem; }
    .results-icon.perfect { font-size: 4rem; }
    .results-actions { display: flex; gap: 1rem; justify-content: center; margin-top: 1.5rem; }
    .btn { padding: 0.8rem 2rem; border-radius: 8px; font-size: 1rem; cursor: pointer; border: none; transition: all 0.2s; }
    .btn-primary { background: #e94560; color: #fff; }
    .btn-primary:hover { background: #d63851; }
  `]
})
export class MatchingLessonComponent {
  @Input() lesson!: LessonDetail;
  @Output() completed = new EventEmitter<number>();

  matchingLeftCards: WordCard[] = [];
  matchingRightCards: WordCard[] = [];
  matchedPairs = new Set<number>();
  matchingSelectedLeft = 0;
  matchingSelectedRight = 0;
  matchingMistakes = 0;
  matchingFinished = false;
  wrongMatchId = 0;

  ngOnInit() {
    this.initMatching();
  }

  initMatching() {
    if (!this.lesson) return;
    this.matchingLeftCards = [...this.lesson.wordCards];
    this.matchingRightCards = [...this.lesson.wordCards].sort(() => Math.random() - 0.5);
  }

  selectMatchingLeft(id: number) {
    if (this.matchedPairs.has(id)) return;
    this.matchingSelectedLeft = id;
    if (this.matchingSelectedRight) this.checkMatch();
  }

  selectMatchingRight(id: number) {
    if (this.isRightMatched(id)) return;
    this.matchingSelectedRight = id;
    if (this.matchingSelectedLeft) this.checkMatch();
  }

  checkMatch() {
    if (this.matchingSelectedLeft === this.matchingSelectedRight) {
      this.matchedPairs.add(this.matchingSelectedLeft);
      this.matchingSelectedLeft = 0;
      this.matchingSelectedRight = 0;
      if (this.matchedPairs.size === this.lesson.wordCards.length) {
        this.matchingFinished = true;
        const total = this.lesson.wordCards.length;
        const score = this.matchingMistakes === 0 ? 100 : Math.max(0, Math.round((1 - this.matchingMistakes / total) * 100));
        this.completed.emit(score);
      }
    } else {
      this.matchingMistakes++;
      this.wrongMatchId = this.matchingSelectedRight;
      setTimeout(() => {
        this.wrongMatchId = 0;
        this.matchingSelectedLeft = 0;
        this.matchingSelectedRight = 0;
      }, 600);
    }
  }

  isRightMatched(id: number): boolean {
    for (const leftId of this.matchedPairs) {
      const leftCard = this.matchingLeftCards.find(c => c.id === leftId);
      const rightCard = this.matchingRightCards.find(c => c.id === id);
      if (leftCard && rightCard && leftCard.translation === rightCard.translation) return true;
    }
    return false;
  }

  resetMatching() {
    this.matchedPairs.clear();
    this.matchingSelectedLeft = 0;
    this.matchingSelectedRight = 0;
    this.matchingMistakes = 0;
    this.matchingFinished = false;
    this.wrongMatchId = 0;
    this.initMatching();
  }
}
