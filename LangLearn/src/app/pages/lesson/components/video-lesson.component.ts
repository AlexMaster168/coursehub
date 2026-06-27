import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { LessonDetail } from '../../../models/interfaces';

@Component({
  selector: 'app-video-lesson',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="video-section">
      @if (isYouTubeUrl(lesson.videoUrl)) {
        <div class="video-wrapper">
          <iframe [src]="getYouTubeEmbedUrl(lesson.videoUrl)"
            frameborder="0" allowfullscreen allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture">
          </iframe>
        </div>
      } @else if (lesson.videoUrl) {
        <div class="video-wrapper">
          <video [src]="lesson.videoUrl" controls class="video-player"></video>
        </div>
      } @else {
        <div class="video-placeholder">No video available for this lesson.</div>
      }
    </div>
  `,
  styles: [`
    .video-section { margin-bottom: 2rem; }
    .video-wrapper {
      position: relative; padding-bottom: 56.25%; height: 0; overflow: hidden;
      border-radius: 12px; box-shadow: 0 2px 10px rgba(0,0,0,0.1);
    }
    .video-wrapper iframe, .video-wrapper video {
      position: absolute; top: 0; left: 0; width: 100%; height: 100%;
      border-radius: 12px;
    }
    .video-player { object-fit: contain; background: #000; }
    .video-placeholder {
      background: #1a1a2e; color: #aaa; padding: 4rem; text-align: center;
      border-radius: 12px; font-size: 1.1rem;
    }
  `]
})
export class VideoLessonComponent {
  @Input() lesson!: LessonDetail;

  constructor(private sanitizer: DomSanitizer) {}

  isYouTubeUrl(url?: string): boolean {
    if (!url) return false;
    return url.includes('youtube.com') || url.includes('youtu.be');
  }

  getYouTubeEmbedUrl(url?: string): SafeResourceUrl {
    if (!url) return '';
    let videoId = '';
    if (url.includes('youtu.be')) {
      videoId = url.split('youtu.be/')[1]?.split('?')[0] || '';
    } else {
      const match = url.match(/[?&]v=([^&]+)/);
      videoId = match ? match[1] : '';
    }
    return this.sanitizer.bypassSecurityTrustResourceUrl(`https://www.youtube.com/embed/${videoId}`);
  }
}
