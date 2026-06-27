import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LessonDetail } from '../../../models/interfaces';

@Component({
  selector: 'app-flashcards-lesson',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="cards-section">
      <h2>Word Cards ({{ lesson.wordCards.length }})</h2>
      <div class="cards-grid">
        @for (card of lesson.wordCards; track card.id) {
          <div class="word-card" [class.flipped]="flippedCards.has(card.id)" (click)="toggleFlip(card.id)">
            <div class="card-front">
              <h3>{{ card.word }}</h3>
              @if (card.phonetic) { <p class="phonetic">/{{ card.phonetic }}/</p> }
              <span class="flip-hint">Tap to reveal</span>
            </div>
            <div class="card-back">
              <h3>{{ card.translation }}</h3>
              @if (card.exampleSentence) {
                <p class="example">"{{ card.exampleSentence }}"</p>
                @if (card.exampleTranslation) {
                  <p class="example-trans">"{{ card.exampleTranslation }}"</p>
                }
              }
            </div>
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .cards-section { margin-bottom: 2rem; }
    .cards-section h2 { margin-bottom: 1.5rem; color: #1a1a2e; }
    .cards-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 1rem; }
    .word-card { perspective: 1000px; height: 200px; cursor: pointer; position: relative; }
    .word-card > div {
      width: 100%; height: 100%; position: absolute; backface-visibility: hidden;
      border-radius: 12px; display: flex; flex-direction: column;
      align-items: center; justify-content: center; padding: 1.5rem;
      transition: transform 0.4s;
    }
    .card-front { background: #fff; box-shadow: 0 2px 10px rgba(0,0,0,0.08); }
    .card-back { background: #1a1a2e; color: #fff; transform: rotateY(180deg); box-shadow: 0 2px 10px rgba(0,0,0,0.15); }
    .word-card.flipped .card-front { transform: rotateY(180deg); }
    .word-card.flipped .card-back { transform: rotateY(360deg); }
    .card-front h3 { margin: 0; font-size: 1.4rem; color: #1a1a2e; }
    .phonetic { color: #888; font-style: italic; margin: 0.3rem 0 0; }
    .flip-hint { color: #ccc; font-size: 0.8rem; margin-top: 1rem; }
    .card-back h3 { margin: 0; font-size: 1.3rem; }
    .example { color: #ccc; font-style: italic; margin: 0.8rem 0 0.2rem; font-size: 0.9rem; text-align: center; }
    .example-trans { color: #999; font-size: 0.85rem; margin: 0; text-align: center; }
  `]
})
export class FlashcardsLessonComponent {
  @Input() lesson!: LessonDetail;
  flippedCards = new Set<number>();

  toggleFlip(id: number) {
    if (this.flippedCards.has(id)) this.flippedCards.delete(id);
    else this.flippedCards.add(id);
  }
}
