export interface User {
  id: number;
  username: string;
  email: string;
  avatarUrl?: string;
  coverUrl?: string;
  isAdmin?: boolean;
  createdAt: string;
}

export interface AuthResponse {
  userId: number;
  accessToken: string;
  refreshToken: string;
  username: string;
  email: string;
  isAdmin: boolean;
}

export interface Language {
  id: number;
  name: string;
  code: string;
  flagEmoji?: string;
}

export interface Course {
  id: number;
  title: string;
  description?: string;
  imageUrl?: string;
  level: string;
  languageId: number;
  languageName: string;
  orderIndex: number;
  lessonCount: number;
}

export interface CourseDetail extends Course {
  lessons: LessonSummary[];
}

export interface LessonSummary {
  id: number;
  title: string;
  type: string;
  durationMinutes: number;
  orderIndex: number;
}

export interface LessonDetail {
  id: number;
  title: string;
  description?: string;
  type: string;
  videoUrl?: string;
  contentUrl?: string;
  durationMinutes: number;
  orderIndex: number;
  wordCards: WordCard[];
}

export interface WordCard {
  id: number;
  word: string;
  translation: string;
  exampleSentence?: string;
  exampleTranslation?: string;
  imageUrl?: string;
  audioUrl?: string;
  phonetic?: string;
  distractors?: string;
}

export interface Enrollment {
  id: number;
  courseId: number;
  courseTitle: string;
  enrolledAt: string;
  isCompleted: boolean;
  completedLessons: number;
  totalLessons: number;
}

export interface Dashboard {
  totalCoursesEnrolled: number;
  totalLessonsCompleted: number;
  totalWordsLearned: number;
  totalWordsToReview: number;
  recentEnrollments: Enrollment[];
}

export interface UserStats {
  totalLessonsCompleted: number;
  totalWordsLearned: number;
  currentStreak: number;
  totalXP: number;
}

export interface WordsToReviewResponse {
  words: WordToReview[];
  count: number;
}

export interface WordToReview {
  wordCardId: number;
  word: string;
  translation: string;
  exampleSentence?: string;
  exampleTranslation?: string;
  srsLevel: number;
  lessonId: number;
  lessonTitle: string;
}

export interface WordReviewResult {
  wordCardId: number;
  word: string;
  srsLevel: number;
  nextReviewAt?: string;
}

export interface LessonProgress {
  lessonId: number;
  lessonTitle: string;
  lessonType: string;
  isCompleted: boolean;
  score: number;
  completedAt?: string;
}

export interface CourseProgress {
  courseId: number;
  courseTitle: string;
  totalLessons: number;
  completedLessons: number;
  progressPercent: number;
  lessons: LessonProgress[];
}

export interface StatsDetailed {
  totalLessonsCompleted: number;
  totalWordsLearned: number;
  totalWordsReviewed: number;
  currentStreak: number;
  totalXP: number;
  totalCoursesCompleted: number;
  courseStats: CourseStat[];
  activityByDay: ActivityDay[];
  lessonTypeStats: LessonTypeStat[];
  recentActivity: RecentActivity[];
}

export interface CourseStat {
  courseId: number;
  courseTitle: string;
  totalLessons: number;
  completedLessons: number;
  progressPercent: number;
  averageScore: number;
}

export interface ActivityDay {
  date: string;
  lessonsCompleted: number;
  wordsReviewed: number;
  xp: number;
}

export interface LessonTypeStat {
  type: string;
  count: number;
  averageScore: number;
}

export interface RecentActivity {
  type: string;
  title: string;
  score: number;
  completedAt: string;
}
