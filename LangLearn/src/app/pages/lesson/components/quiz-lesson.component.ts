import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LessonDetail, WordCard } from '../../../models/interfaces';

@Component({
  selector: 'app-quiz-lesson',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="quiz-section">
      @if (!quizFinished) {
        <div class="quiz-progress">
          <span>Question {{ currentQuestionIndex + 1 }} of {{ lesson.wordCards.length }}</span>
          <div class="progress-bar">
            <div class="progress-fill" [style.width]="((currentQuestionIndex + 1) / lesson.wordCards.length * 100) + '%'"></div>
          </div>
          <span class="quiz-score-live">Score: {{ quizScore }}</span>
        </div>
        <div class="quiz-card">
          <h2>{{ lesson.wordCards[currentQuestionIndex].word }}</h2>
          <div class="quiz-options">
            @for (option of getQuizOptions(currentQuestionIndex); track option) {
              <button
                class="quiz-option"
                [class.correct]="answerSubmitted && option === lesson.wordCards[currentQuestionIndex].translation"
                [class.wrong]="answerSubmitted && selectedAnswer === option && option !== lesson.wordCards[currentQuestionIndex].translation"
                [class.selected]="selectedAnswer === option"
                (click)="selectAnswer(option)"
                [disabled]="answerSubmitted">
                {{ option }}
              </button>
            }
          </div>
          @if (!answerSubmitted && selectedAnswer) {
            <button class="btn btn-primary" (click)="submitAnswer()">Check Answer</button>
          }
          @if (answerSubmitted) {
            <div class="quiz-feedback" [class.correct]="selectedAnswer === lesson.wordCards[currentQuestionIndex].translation" [class.wrong]="selectedAnswer !== lesson.wordCards[currentQuestionIndex].translation">
              @if (selectedAnswer === lesson.wordCards[currentQuestionIndex].translation) {
                <p class="feedback-icon">✓ Correct!</p>
              } @else {
                <p class="feedback-icon">✗ Wrong! Answer: <strong>{{ lesson.wordCards[currentQuestionIndex].translation }}</strong></p>
              }
              @if (lesson.wordCards[currentQuestionIndex].exampleTranslation) {
                <p class="quiz-explanation">{{ lesson.wordCards[currentQuestionIndex].exampleTranslation }}</p>
              }
              <button class="btn btn-primary" (click)="nextQuestion()">
                {{ currentQuestionIndex < lesson.wordCards.length - 1 ? 'Next Question →' : 'See Results' }}
              </button>
            </div>
          }
        </div>
      } @else {
        <div class="quiz-results">
          <div class="results-icon" [class.perfect]="quizScore === lesson.wordCards.length">
            {{ quizScore === lesson.wordCards.length ? '🏆' : quizScore >= lesson.wordCards.length * 0.7 ? '👏' : '📚' }}
          </div>
          <h2>Quiz Complete!</h2>
          <div class="score-display">
            <span class="score-value">{{ quizScore }}</span>
            <span class="score-sep">/</span>
            <span class="score-total">{{ lesson.wordCards.length }}</span>
          </div>
          <p class="score-percent">{{ getQuizPercent() }}% correct</p>
          <p class="score-text">
            @if (quizScore === lesson.wordCards.length) {
              Perfect score! You're amazing!
            } @else if (quizScore >= lesson.wordCards.length * 0.7) {
              Great job! Keep practicing!
            } @else {
              Don't give up! Review the cards and try again.
            }
          </p>
          <div class="results-actions">
            <button class="btn btn-primary" (click)="resetQuiz()">Try Again</button>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .quiz-section { margin-bottom: 2rem; }
    .quiz-progress {
      display: flex; align-items: center; gap: 1rem; margin-bottom: 1.5rem;
      font-weight: 600; color: #1a1a2e; font-size: 0.95rem;
    }
    .progress-bar { flex: 1; height: 6px; background: #eee; border-radius: 3px; overflow: hidden; }
    .progress-fill { height: 100%; background: #ff9800; transition: width 0.3s; border-radius: 3px; }
    .quiz-score-live { color: #ff9800; }
    .quiz-card {
      background: #fff; padding: 2rem; border-radius: 12px;
      box-shadow: 0 2px 10px rgba(0,0,0,0.06);
    }
    .quiz-card h2 { color: #1a1a2e; margin-bottom: 1.5rem; font-size: 1.3rem; line-height: 1.5; }
    .quiz-options { display: flex; flex-direction: column; gap: 0.8rem; margin-bottom: 1.5rem; }
    .quiz-option {
      padding: 1rem 1.2rem; border: 2px solid #eee; border-radius: 10px;
      background: #fff; cursor: pointer; text-align: left; font-size: 1rem;
      transition: all 0.2s; color: #333;
    }
    .quiz-option:hover:not(:disabled) { border-color: #ff9800; background: #fff8f0; }
    .quiz-option.selected { border-color: #ff9800; background: #fff8f0; }
    .quiz-option.correct { border-color: #4caf50; background: #e8f5e9; color: #2e7d32; }
    .quiz-option.wrong { border-color: #f44336; background: #ffebee; color: #c62828; }
    .quiz-option:disabled { cursor: default; opacity: 0.9; }
    .quiz-feedback { padding: 1.2rem; border-radius: 10px; margin-top: 1rem; }
    .quiz-feedback.correct { background: #e8f5e9; color: #2e7d32; }
    .quiz-feedback.wrong { background: #ffebee; color: #c62828; }
    .feedback-icon { font-weight: 600; margin: 0 0 0.5rem; }
    .quiz-explanation { color: #555; font-style: italic; margin: 0.5rem 0 1rem; font-size: 0.95rem; }
    .quiz-results {
      text-align: center; background: #fff; padding: 3rem 2rem;
      border-radius: 12px; box-shadow: 0 2px 10px rgba(0,0,0,0.06);
    }
    .results-icon { font-size: 3rem; margin-bottom: 1rem; }
    .results-icon.perfect { font-size: 4rem; }
    .score-display { margin: 1.5rem 0 0.5rem; }
    .score-value { font-size: 3rem; font-weight: 700; color: #1a1a2e; }
    .score-sep { font-size: 2rem; color: #ccc; margin: 0 0.3rem; }
    .score-total { font-size: 2rem; color: #888; }
    .score-percent { font-size: 1.1rem; color: #ff9800; font-weight: 600; margin: 0.5rem 0; }
    .score-text { font-size: 1rem; color: #666; margin-bottom: 2rem; }
    .results-actions { display: flex; gap: 1rem; justify-content: center; }
    .btn { padding: 0.8rem 2rem; border-radius: 8px; font-size: 1rem; cursor: pointer; border: none; transition: all 0.2s; }
    .btn-primary { background: #e94560; color: #fff; }
    .btn-primary:hover { background: #d63851; }
  `]
})
export class QuizLessonComponent {
  @Input() lesson!: LessonDetail;
  @Output() completed = new EventEmitter<number>();

  currentQuestionIndex = 0;
  quizScore = 0;
  selectedAnswer = '';
  answerSubmitted = false;
  quizFinished = false;
  private shuffledOptions = new Map<number, string[]>();

  getQuizOptions(questionIndex: number): string[] {
    if (!this.shuffledOptions.has(questionIndex) && this.lesson) {
      const card = this.lesson.wordCards[questionIndex];
      const distractors = card.distractors ? card.distractors.split('|') : [];
      const options = [card.translation, ...distractors].filter(o => o && o.trim());
      for (let i = options.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [options[i], options[j]] = [options[j], options[i]];
      }
      this.shuffledOptions.set(questionIndex, options);
    }
    return this.shuffledOptions.get(questionIndex) || [];
  }

  selectAnswer(answer: string) {
    if (this.answerSubmitted) return;
    this.selectedAnswer = answer;
  }

  submitAnswer() {
    if (!this.selectedAnswer || !this.lesson) return;
    this.answerSubmitted = true;
    if (this.selectedAnswer === this.lesson.wordCards[this.currentQuestionIndex].translation) {
      this.quizScore++;
    }
  }

  nextQuestion() {
    if (!this.lesson) return;
    if (this.currentQuestionIndex < this.lesson.wordCards.length - 1) {
      this.currentQuestionIndex++;
      this.selectedAnswer = '';
      this.answerSubmitted = false;
    } else {
      this.quizFinished = true;
      this.completed.emit(this.getQuizPercent());
    }
  }

  getQuizPercent(): number {
    if (!this.lesson || this.lesson.wordCards.length === 0) return 0;
    return Math.round((this.quizScore / this.lesson.wordCards.length) * 100);
  }

  resetQuiz() {
    this.currentQuestionIndex = 0;
    this.quizScore = 0;
    this.selectedAnswer = '';
    this.answerSubmitted = false;
    this.quizFinished = false;
    this.shuffledOptions.clear();
  }
}
