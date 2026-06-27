import { chromium } from 'playwright';
import { mkdir } from 'fs/promises';
import { join } from 'path';

const BASE = 'http://localhost:4201';
const OUT = join(process.cwd(), 'docs', 'image');
await mkdir(OUT, { recursive: true });

const browser = await chromium.launch();
const ctx = await browser.newContext({ viewport: { width: 1280, height: 900 } });
const page = await ctx.newPage();

page.on('console', msg => {
  if (msg.type() === 'error' && !msg.text().includes('favicon')) {
    console.log('  [ERR]', msg.text().substring(0, 120));
  }
});

let shot = 0;
async function snap(name) {
  shot++;
  const file = join(OUT, `${String(shot).padStart(2, '0')}_${name}.png`);
  await page.screenshot({ path: file, fullPage: true });
  console.log(`  [${shot}] ${name}`);
}

async function forceCD() {
  await page.evaluate(() => {
    if (!window.ng) return;
    document.querySelectorAll('*').forEach(el => {
      try { window.ng.applyChanges(el); } catch {}
    });
    try {
      const root = document.querySelector('app-root');
      const appRef = window.ng.getInjector(root).get(window.ng.core?.ApplicationRef);
      if (appRef) appRef.tick();
    } catch {}
  });
  await page.waitForTimeout(500);
}

// 1. Login
await page.goto(`${BASE}/login`);
await page.waitForLoadState('networkidle');
await page.waitForTimeout(3000);
await forceCD();
await forceCD();
await snap('login');

await page.locator('input[name="email"]').fill('admin@example.com');
await page.locator('input[name="password"]').fill('admin123');
await snap('login_filled');

// 2. Submit login
await page.locator('button[type="submit"]').click();
await page.waitForURL('**/dashboard', { timeout: 5000 }).catch(() => {});
await page.waitForLoadState('networkidle');
await page.waitForTimeout(5000);
await forceCD();
await forceCD();
await forceCD();
await snap('dashboard');

// 3. Navigate via Angular router clicks
async function navTo(text) {
  await page.locator('a, button').filter({ hasText: text }).first().click();
  await page.waitForLoadState('networkidle');
  await page.waitForTimeout(5000);
  for (let i = 0; i < 5; i++) await forceCD();
}

await navTo('Courses');
await snap('courses');

// Course detail
const firstCourse = page.locator('a[href^="/courses/"]').first();
if (await firstCourse.count()) {
  await firstCourse.click();
  await page.waitForLoadState('networkidle');
  await page.waitForTimeout(5000);
  for (let i = 0; i < 5; i++) await forceCD();
  await snap('course_detail');
}

await navTo('Flashcards');
await snap('flashcards');

await navTo('Dashboard');
await snap('dashboard_2');

await navTo('Admin');
await snap('admin');

const coursesTab = page.locator('button').filter({ hasText: /Courses/ });
if (await coursesTab.count()) {
  await coursesTab.click();
  await page.waitForTimeout(2000);
  await forceCD();
  await snap('admin_courses');
}

const usersTab = page.locator('button').filter({ hasText: /Users/ });
if (await usersTab.count()) {
  await usersTab.click();
  await page.waitForTimeout(2000);
  await forceCD();
  await snap('admin_users');
}

const langsTab = page.locator('button').filter({ hasText: /Languages/ });
if (await langsTab.count()) {
  await langsTab.click();
  await page.waitForTimeout(2000);
  await forceCD();
  await snap('admin_languages');
}

await navTo('Logout');
await navTo('Sign Up');
await snap('register');

await browser.close();
console.log(`\nDone: ${shot} screenshots → ${OUT}`);
