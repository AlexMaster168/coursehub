import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Dashboard, Enrollment, UserStats, WordsToReviewResponse, WordReviewResult, CourseProgress, StatsDetailed } from '../models/interfaces';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ProgressService {
  constructor(private http: HttpClient) {}

  getDashboard(): Observable<Dashboard> {
    return this.http.get<Dashboard>(`${environment.apiUrl}/progress/dashboard`);
  }

  getStats(): Observable<UserStats> {
    return this.http.get<UserStats>(`${environment.apiUrl}/progress/stats`);
  }

  getDetailedStats(): Observable<StatsDetailed> {
    return this.http.get<StatsDetailed>(`${environment.apiUrl}/progress/stats-detailed`);
  }

  enroll(courseId: number): Observable<any> {
    return this.http.post(`${environment.apiUrl}/progress/enroll`, { courseId });
  }

  getEnrollments(): Observable<Enrollment[]> {
    return this.http.get<Enrollment[]>(`${environment.apiUrl}/progress/enrollments`);
  }

  getCourseProgress(courseId: number): Observable<CourseProgress> {
    return this.http.get<CourseProgress>(`${environment.apiUrl}/progress/course/${courseId}`);
  }

  completeLesson(lessonId: number, score: number): Observable<any> {
    return this.http.post(`${environment.apiUrl}/progress/complete-lesson`, { lessonId, score });
  }

  reviewWord(wordCardId: number, isCorrect: boolean): Observable<WordReviewResult> {
    return this.http.post<WordReviewResult>(`${environment.apiUrl}/progress/review-word`, { wordCardId, isCorrect });
  }

  getWordsToReview(): Observable<WordsToReviewResponse> {
    return this.http.get<WordsToReviewResponse>(`${environment.apiUrl}/progress/words-to-review`);
  }
}
