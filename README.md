# LangLearn

Платформа для изучения иностранных языков с карточками, квизами, аудио-уроками и SRS-системой повторения.

## Стек

- **Frontend:** Angular 22, TypeScript, SCSS
- **Backend:** ASP.NET Core 9, Entity Framework Core, PostgreSQL
- **Авторизация:** JWT (access + refresh tokens)

## Запуск

```bash
# Бэкенд (из LangLearn.Api/)
dotnet run --urls http://localhost:5045

# Фронтенд (из LangLearn/)
npx ng serve
```

Или запустите `start.ps1` / `reset-db.bat` для автоматического запуска.

Тестовые аккаунты:
- **admin:** admin@example.com / admin123
- **user:** alex@example.com / 123456

## Экраны приложения

### Авторизация
![Login](docs/screenshots/01-login.png)

### Дашборд
![Dashboard](docs/screenshots/02-dashboard.png)

### Каталог курсов
![Courses](docs/screenshots/03-courses.png)

### Страница курса
![Course Detail](docs/screenshots/04-course-detail.png)

### Урок — флешкарты
![Lesson Flashcards](docs/screenshots/05-lesson-flashcards.png)

### Повторение слов (SRS)
![Flashcards Review](docs/screenshots/06-flashcards-review.png)

### Админ-панель — статистика
![Admin Stats](docs/screenshots/07-admin-stats.png)

### Админ-панель — управление курсами
![Admin Courses](docs/screenshots/08-admin-courses.png)

### Профиль
![Profile](docs/screenshots/09-profile.png)

## Схема базы данных

![ER Diagram](docs/screenshots/db-schema.png)

## Функционал

- 18 курсов на 5 языках (EN, ES, FR, DE, JA)
- 8 типов уроков: Flashcards, Quiz, Listening, Matching, FillInBlank, Reading, Grammar, Video
- SRS-система повторения слов с интервалами
- Трекинг прогресса по курсам и урокам
- Админ-панель: CRUD для курсов, уроков, слов, пользователей
- Профиль с загрузкой аватара и обложки
- JWT-авторизация с refresh-токенами
