const { chromium } = require('playwright');
const fs = require('fs');

const dir = 'C:/Projects/c#-coursehub/docs/image';
const dirs = [
  'page_dashboard', 'page_admin', 'page_flashcards',
  'page_lesson_flashcards', 'page_lesson_quiz', 'page_lesson_reading',
  'page_admin_courses', 'page_admin_languages', 'page_admin_users',
  'page_course_editor', 'page_swagger'
];
dirs.forEach(d => fs.mkdirSync(dir + '/' + d, { recursive: true }));

(async () => {
  const browser = await chromium.launch();
  const ctx = await browser.newContext({ viewport: { width: 1280, height: 900 } });
  const page = await ctx.newPage();
  page.on('console', msg => { if (msg.type() === 'error') console.log('CONSOLE:', msg.text()); });

  async function waitForAngular() {
    await page.waitForTimeout(4000);
    try { await page.waitForSelector('app-root', { timeout: 10000 }); } catch(e) {}
    await page.waitForTimeout(1500);
  }

  // Login as admin
  await page.goto('http://localhost:4200/login');
  await waitForAngular();

  const emailEl = await page.$('input[type="email"]');
  if (!emailEl) {
    // Try by placeholder or position
    const inputs = await page.$$('input');
    console.log('Found inputs:', inputs.length);
    if (inputs.length >= 2) {
      await inputs[0].fill('admin@example.com');
      await inputs[1].fill('admin123');
    }
  } else {
    await emailEl.fill('admin@example.com');
    await page.$eval('input[type="password"]', el => el.value = '');
    await page.fill('input[type="password"]', 'admin123');
  }

  // Click login button
  const btn = await page.$('button[type="submit"]');
  if (btn) await btn.click();
  else {
    const buttons = await page.$$('button');
    if (buttons.length > 0) await buttons[buttons.length - 1].click();
  }
  await page.waitForTimeout(3000);

  // Screenshot login page first
  await page.goto('http://localhost:4200/login');
  await waitForAngular();
  await page.screenshot({ path: dir + '/page_login/1.png' });
  console.log('Login page OK');

  // Dashboard
  await page.goto('http://localhost:4200/dashboard');
  await waitForAngular();
  await page.screenshot({ path: dir + '/page_dashboard/1.png', fullPage: true });
  console.log('Dashboard OK');

  // Admin overview
  await page.goto('http://localhost:4200/admin');
  await waitForAngular();
  await page.screenshot({ path: dir + '/page_admin/1.png', fullPage: true });
  console.log('Admin OK');

  // Admin courses tab
  const coursesBtn = await page.$('button:has-text("Courses")');
  if (coursesBtn) { await coursesBtn.click(); await page.waitForTimeout(1500); }
  await page.screenshot({ path: dir + '/page_admin_courses/1.png', fullPage: true });
  console.log('Admin Courses OK');

  // Admin languages tab
  const langsBtn = await page.$('button:has-text("Languages")');
  if (langsBtn) { await langsBtn.click(); await page.waitForTimeout(1500); }
  await page.screenshot({ path: dir + '/page_admin_languages/1.png', fullPage: true });
  console.log('Admin Languages OK');

  // Admin users tab
  const usersBtn = await page.$('button:has-text("Users")');
  if (usersBtn) { await usersBtn.click(); await page.waitForTimeout(1500); }
  await page.screenshot({ path: dir + '/page_admin_users/1.png', fullPage: true });
  console.log('Admin Users OK');

  // Flashcards
  await page.goto('http://localhost:4200/flashcards');
  await waitForAngular();
  await page.screenshot({ path: dir + '/page_flashcards/1.png', fullPage: true });
  console.log('Flashcards OK');

  // Lesson - Flashcards type
  await page.goto('http://localhost:4200/courses/1/lessons/1');
  await waitForAngular();
  await page.screenshot({ path: dir + '/page_lesson_flashcards/1.png', fullPage: true });
  console.log('Lesson Flashcards OK');

  // Lesson - Quiz type
  await page.goto('http://localhost:4200/courses/1/lessons/6');
  await waitForAngular();
  await page.screenshot({ path: dir + '/page_lesson_quiz/1.png', fullPage: true });
  console.log('Lesson Quiz OK');

  // Lesson - Reading type
  await page.goto('http://localhost:4200/courses/1/lessons/7');
  await waitForAngular();
  await page.screenshot({ path: dir + '/page_lesson_reading/1.png', fullPage: true });
  console.log('Lesson Reading OK');

  // Course Editor
  await page.goto('http://localhost:4200/admin/courses/1');
  await waitForAngular();
  await page.screenshot({ path: dir + '/page_course_editor/1.png', fullPage: true });
  console.log('Course Editor OK');

  // Swagger
  await page.goto('http://localhost:5045/swagger');
  await page.waitForTimeout(4000);
  await page.screenshot({ path: dir + '/page_swagger/1.png', fullPage: true });
  console.log('Swagger OK');

  await browser.close();
  console.log('\nALL DONE');
})();
