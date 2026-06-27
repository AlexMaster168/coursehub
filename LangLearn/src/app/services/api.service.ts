import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Course, CourseDetail, Language, LessonDetail } from '../models/interfaces';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private http: HttpClient) {}

  getLanguages(): Observable<Language[]> {
    return this.http.get<Language[]>(`${environment.apiUrl}/languages`);
  }

  getCourses(languageId?: number, level?: string): Observable<Course[]> {
    let url = `${environment.apiUrl}/courses`;
    const params: string[] = [];
    if (languageId) params.push(`languageId=${languageId}`);
    if (level) params.push(`level=${level}`);
    if (params.length) url += '?' + params.join('&');
    return this.http.get<Course[]>(url);
  }

  getCourse(id: number): Observable<CourseDetail> {
    return this.http.get<CourseDetail>(`${environment.apiUrl}/courses/${id}`);
  }

  getLesson(courseId: number, lessonId: number): Observable<LessonDetail> {
    return this.http.get<LessonDetail>(`${environment.apiUrl}/courses/${courseId}/lessons/${lessonId}`);
  }
}
