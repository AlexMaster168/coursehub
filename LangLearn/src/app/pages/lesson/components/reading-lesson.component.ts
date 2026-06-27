import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LessonDetail } from '../../../models/interfaces';

@Component({
  selector: 'app-reading-lesson',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="reading-section">
      @for (card of lesson.wordCards; track card.id) {
        <div class="reading-block">
          <div class="reading-block-header">
            <h3>{{ card.word }}</h3>
            @if (card.translation) {
              <span class="reading-tag">{{ card.translation }}</span>
            }
          </div>
          @if (card.phonetic) { <p class="reading-phonetic">/{{ card.phonetic }}/</p> }
          <p class="reading-content">{{ card.exampleSentence }}</p>
          @if (card.exampleTranslation) {
            <div class="reading-notes">
              <span class="notes-label">Notes:</span>
              {{ card.exampleTranslation }}
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .reading-section { display: flex; flex-direction: column; gap: 1.5rem; margin-bottom: 2rem; }
    .reading-block {
      background: #fff; padding: 1.5rem 2rem; border-radius: 12px;
      box-shadow: 0 2px 10px rgba(0,0,0,0.06); border-left: 4px solid #4caf50;
    }
    .reading-block-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 0.8rem; }
    .reading-block-header h3 { margin: 0; color: #1a1a2e; }
    .reading-tag {
      background: #e8f5e9; color: #2e7d32; padding: 0.2rem 0.8rem;
      border-radius: 20px; font-size: 0.8rem; font-weight: 500;
    }
    .reading-phonetic { color: #888; font-style: italic; margin: 0 0 0.8rem; font-size: 0.9rem; }
    .reading-content { color: #333; line-height: 1.8; margin: 0 0 0.8rem; font-size: 1.05rem; }
    .reading-notes {
      background: #f8f9fa; padding: 0.8rem 1rem; border-radius: 8px;
      color: #666; font-size: 0.9rem; line-height: 1.5;
    }
    .notes-label { font-weight: 600; color: #4caf50; }
  `]
})
export class ReadingLessonComponent {
  @Input() lesson!: LessonDetail;
}
