import { test as base, Page } from '@playwright/test';
import { LoginPage } from '../pages/LoginPage';
import { MenstrualTrackingPage } from '../pages/MenstrualTrackingPage';
import { HomePage } from '../pages/HomePage';

type TestFixtures = {
  loginPage: LoginPage;
  menstrualTrackingPage: MenstrualTrackingPage;
  homePage: HomePage;
};

export const test = base.extend<TestFixtures>({
  loginPage: async ({ page }, use) => {
    await use(new LoginPage(page));
  },
  menstrualTrackingPage: async ({ page }, use) => {
    await use(new MenstrualTrackingPage(page));
  },
  homePage: async ({ page }, use) => {
    await use(new HomePage(page));
  },
});

export { expect } from '@playwright/test';
