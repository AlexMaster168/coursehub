import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ProgressService } from '../../services/progress.service';
import { Dashboard, UserStats, Enrollment, StatsDetailed, RecentActivity } from '../../models/interfaces';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="dashboard">
      <div class="container">
        <h1>Dashboard</h1>

        @if (stats) {
          <div class="stats-grid">
            <div class="stat-card">
              <div class="stat-value">{{ stats.totalLessonsCompleted }}</div>
              <div class="stat-label">Lessons Done</div>
            </div>
            <div class="stat-card">
              <div class="stat-value">{{ stats.totalWordsLearned }}</div>
              <div class="stat-label">Words Learned</div>
            </div>
            <div class="stat-card">
              <div class="stat-value">{{ stats.currentStreak }}</div>
              <div class="stat-label">Day Streak</div>
            </div>
            <div class="stat-card">
              <div class="stat-value">{{ stats.totalXP }}</div>
              <div class="stat-label">Total XP</div>
            </div>
          </div>
        }

        @if (dashboard) {
          <div class="actions-row">
            <a routerLink="/flashcards" class="action-card">
              <span class="action-icon">📝</span>
              <span>Review Words</span>
              <span class="badge">{{ dashboard.totalWordsToReview }}</span>
            </a>
            <a routerLink="/courses" class="action-card">
              <span class="action-icon">📚</span>
              <span>Browse Courses</span>
            </a>
          </div>
        }

        @if (enrollments.length > 0) {
          <div class="section">
            <h2>Continue Learning</h2>
            <div class="course-cards">
              @for (e of enrollments; track e.id) {
                <a [routerLink]="['/courses', e.courseId]" class="course-card">
                  <div class="course-card-header">
                    <h3>{{ e.courseTitle }}</h3>
                    @if (isCompleted(e)) {
                      <span class="done-badge">Completed</span>
                    } @else {
                      <span class="in-progress-badge">In Progress</span>
                    }
                  </div>
                  <div class="course-card-body">
                    <div class="course-meta-row">
                      <span class="meta-item">{{ e.completedLessons }} / {{ e.totalLessons }} lessons</span>
                      <span class="meta-score">{{ getProgress(e) | number:'1.0-0' }}%</span>
                    </div>
                    <div class="progress-bar">
                      <div class="progress-fill" [style.width.%]="getProgress(e)"></div>
                    </div>
                  </div>
                  <div class="course-card-footer">
                    <span class="continue-text">Continue →</span>
                  </div>
                </a>
              }
            </div>
          </div>
        } @else {
          <div class="section">
            <h2>Start Learning</h2>
            <div class="empty-courses">
              <p>You haven't enrolled in any courses yet.</p>
              <a routerLink="/courses" class="btn btn-primary">Browse Courses</a>
            </div>
          </div>
        }

        @if (detailedStats && detailedStats.courseStats.length > 0) {
          <div class="section">
            <h2>Course Stats</h2>
            <div class="stats-detail-grid">
              @for (cs of detailedStats.courseStats; track cs.courseId) {
                <div class="detail-card">
                  <div class="detail-header">
                    <h4>{{ cs.courseTitle }}</h4>
                    <span class="avg-score">{{ cs.averageScore | number:'1.0-0' }}% avg</span>
                  </div>
                  <div class="detail-body">
                    <div class="detail-stat">
                      <span class="detail-label">Progress</span>
                      <span class="detail-value">{{ cs.completedLessons }}/{{ cs.totalLessons }}</span>
                    </div>
                    <div class="progress-bar">
                      <div class="progress-fill" [style.width.%]="cs.progressPercent"></div>
                    </div>
                  </div>
                </div>
              }
            </div>
          </div>
        }

        @if (detailedStats && detailedStats.recentActivity.length > 0) {
          <div class="section">
            <h2>Recent Activity</h2>
            <div class="activity-list">
              @for (a of detailedStats.recentActivity; track $index) {
                <div class="activity-item">
                  <span class="activity-type" [attr.data-type]="a.type">{{ a.type }}</span>
                  <span class="activity-title">{{ a.title }}</span>
                  <span class="activity-score">{{ a.score }}%</span>
                  <span class="activity-time">{{ formatDate(a.completedAt) }}</span>
                </div>
              }
            </div>
          </div>
        }

        @if (detailedStats && detailedStats.lessonTypeStats.length > 0) {
          <div class="section">
            <h2>By Lesson Type</h2>
            <div class="type-stats-grid">
              @for (ts of detailedStats.lessonTypeStats; track ts.type) {
                <div class="type-card">
                  <span class="type-icon">{{ getTypeIcon(ts.type) }}</span>
                  <div class="type-info">
                    <span class="type-name">{{ ts.type }}</span>
                    <span class="type-detail">{{ ts.count }} completed · {{ ts.averageScore | number:'1.0-0' }}% avg</span>
                  </div>
                </div>
              }
            </div>
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .dashboard { background: #f5f5f5; min-height: 80vh; padding: 2rem; }
    .container { max-width: 1000px; margin: 0 auto; }
    h1 { color: #1a1a2e; margin-bottom: 2rem; }
    .stats-grid { display: grid; grid-template-columns: repeat(4, 1fr); gap: 1rem; margin-bottom: 2rem; }
    .stat-card {
      background: #fff; padding: 1.5rem; border-radius: 12px; text-align: center;
      box-shadow: 0 2px 10px rgba(0,0,0,0.06);
    }
    .stat-value { font-size: 2rem; font-weight: 700; color: #e94560; }
    .stat-label { color: #666; font-size: 0.9rem; margin-top: 0.3rem; }
    .actions-row { display: flex; gap: 1rem; margin-bottom: 2rem; }
    .action-card {
      flex: 1; display: flex; align-items: center; gap: 0.8rem;
      padding: 1.2rem; background: #fff; border-radius: 12px;
      text-decoration: none; color: #333; box-shadow: 0 2px 10px rgba(0,0,0,0.06);
      transition: transform 0.2s;
    }
    .action-card:hover { transform: translateY(-2px); }
    .action-icon { font-size: 1.5rem; }
    .badge {
      margin-left: auto; background: #e94560; color: #fff;
      padding: 0.2rem 0.7rem; border-radius: 20px; font-size: 0.85rem; font-weight: 600;
    }
    .section { margin-bottom: 2rem; }
    .section h2 { color: #1a1a2e; font-size: 1.3rem; margin-bottom: 1rem; }

    .course-cards { display: grid; grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); gap: 1rem; }
    .course-card {
      display: flex; flex-direction: column; background: #fff; border-radius: 12px;
      text-decoration: none; color: #333; overflow: hidden;
      box-shadow: 0 2px 10px rgba(0,0,0,0.06); transition: transform 0.2s, box-shadow 0.2s;
    }
    .course-card:hover { transform: translateY(-3px); box-shadow: 0 8px 25px rgba(0,0,0,0.1); }
    .course-card-header { padding: 1.2rem 1.2rem 0; display: flex; justify-content: space-between; align-items: flex-start; }
    .course-card-header h3 { margin: 0; font-size: 1rem; color: #1a1a2e; flex: 1; }
    .done-badge {
      background: #e8f5e9; color: #2e7d32; padding: 0.15rem 0.6rem;
      border-radius: 12px; font-size: 0.7rem; font-weight: 600; white-space: nowrap; margin-left: 0.5rem;
    }
    .in-progress-badge {
      background: #fff3e0; color: #e65100; padding: 0.15rem 0.6rem;
      border-radius: 12px; font-size: 0.7rem; font-weight: 600; white-space: nowrap; margin-left: 0.5rem;
    }
    .course-card-body { padding: 0.8rem 1.2rem; }
    .course-meta-row { display: flex; justify-content: space-between; margin-bottom: 0.5rem; }
    .meta-item { color: #666; font-size: 0.85rem; }
    .meta-score { color: #e94560; font-weight: 700; font-size: 0.85rem; }
    .progress-bar { height: 5px; background: #eee; border-radius: 3px; overflow: hidden; }
    .progress-fill { height: 100%; background: #e94560; border-radius: 3px; transition: width 0.3s; }
    .course-card-footer { padding: 0.6rem 1.2rem; border-top: 1px solid #f0f0f0; }
    .continue-text { color: #e94560; font-size: 0.85rem; font-weight: 600; }

    .empty-courses { text-align: center; padding: 3rem; background: #fff; border-radius: 12px; }
    .empty-courses p { color: #666; margin-bottom: 1rem; }
    .btn { display: inline-block; padding: 0.6rem 1.5rem; border-radius: 8px; font-size: 0.95rem; cursor: pointer; border: none; text-decoration: none; }
    .btn-primary { background: #e94560; color: #fff; }

    .stats-detail-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(250px, 1fr)); gap: 1rem; }
    .detail-card { background: #fff; padding: 1.2rem; border-radius: 12px; box-shadow: 0 2px 10px rgba(0,0,0,0.06); }
    .detail-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 0.8rem; }
    .detail-header h4 { margin: 0; font-size: 0.95rem; color: #1a1a2e; }
    .avg-score { color: #28a745; font-weight: 600; font-size: 0.8rem; }
    .detail-body { }
    .detail-stat { display: flex; justify-content: space-between; margin-bottom: 0.4rem; }
    .detail-label { color: #666; font-size: 0.85rem; }
    .detail-value { font-weight: 600; font-size: 0.85rem; }

    .activity-list { display: flex; flex-direction: column; gap: 0.5rem; }
    .activity-item {
      display: flex; align-items: center; gap: 0.8rem; padding: 0.8rem 1rem;
      background: #fff; border-radius: 8px; box-shadow: 0 1px 5px rgba(0,0,0,0.04);
    }
    .activity-type {
      padding: 0.15rem 0.5rem; border-radius: 6px; font-size: 0.7rem;
      font-weight: 600; text-transform: uppercase; white-space: nowrap;
    }
    .activity-type[data-type="Flashcards"] { background: #e8f5e9; color: #2e7d32; }
    .activity-type[data-type="Quiz"] { background: #fff3e0; color: #e65100; }
    .activity-type[data-type="Listening"] { background: #e3f2fd; color: #1565c0; }
    .activity-type[data-type="Matching"] { background: #f3e5f5; color: #7b1fa2; }
    .activity-type[data-type="FillInBlank"] { background: #fbe9e7; color: #bf360c; }
    .activity-type[data-type="Reading"] { background: #e8f5e9; color: #2e7d32; }
    .activity-type[data-type="Grammar"] { background: #e3f2fd; color: #1565c0; }
    .activity-type[data-type="Video"] { background: #f3e5f5; color: #7b1fa2; }
    .activity-title { flex: 1; font-size: 0.9rem; color: #333; }
    .activity-score { font-weight: 600; color: #e94560; font-size: 0.85rem; }
    .activity-time { color: #999; font-size: 0.8rem; white-space: nowrap; }

    .type-stats-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 0.8rem; }
    .type-card {
      display: flex; align-items: center; gap: 0.8rem; padding: 1rem;
      background: #fff; border-radius: 10px; box-shadow: 0 2px 8px rgba(0,0,0,0.05);
    }
    .type-icon { font-size: 1.5rem; }
    .type-info { display: flex; flex-direction: column; }
    .type-name { font-weight: 600; font-size: 0.9rem; color: #1a1a2e; }
    .type-detail { font-size: 0.8rem; color: #666; }

    @media (max-width: 600px) { .stats-grid { grid-template-columns: repeat(2, 1fr); } }
  `]
})
export class DashboardComponent implements OnInit {
  dashboard: Dashboard | null = null;
  stats: UserStats | null = null;
  enrollments: Enrollment[] = [];
  detailedStats: StatsDetailed | null = null;

  constructor(private progress: ProgressService, private cdr: ChangeDetectorRef) {}

  ngOnInit() {
    this.progress.getDashboard().subscribe({ next: d => { this.dashboard = d; this.cdr.detectChanges(); }, error: () => {} });
    this.progress.getStats().subscribe({ next: s => { this.stats = s; this.cdr.detectChanges(); }, error: () => {} });
    this.progress.getEnrollments().subscribe({ next: e => { this.enrollments = e; this.cdr.detectChanges(); }, error: () => {} });
    this.progress.getDetailedStats().subscribe({ next: s => { this.detailedStats = s; this.cdr.detectChanges(); }, error: () => {} });
  }

  getProgress(e: Enrollment): number {
    return e.totalLessons > 0 ? (e.completedLessons / e.totalLessons) * 100 : 0;
  }

  isCompleted(e: Enrollment): boolean {
    return e.totalLessons > 0 && e.completedLessons >= e.totalLessons;
  }

  formatDate(dateStr: string): string {
    const d = new Date(dateStr);
    const now = new Date();
    const diffMs = now.getTime() - d.getTime();
    const diffH = Math.floor(diffMs / 3600000);
    if (diffH < 1) return 'just now';
    if (diffH < 24) return `${diffH}h ago`;
    const diffD = Math.floor(diffH / 24);
    if (diffD === 1) return 'yesterday';
    return `${diffD}d ago`;
  }

  getTypeIcon(type: string): string {
    const icons: Record<string, string> = {
      Flashcards: '🃏', Quiz: '❓', Listening: '🎧', Matching: '🔗',
      FillInBlank: '✏️', Reading: '📖', Grammar: '📐', Video: '🎬'
    };
    return icons[type] || '📚';
  }
}
