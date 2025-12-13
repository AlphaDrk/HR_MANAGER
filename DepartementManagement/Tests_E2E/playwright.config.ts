import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: './tests',
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 2 : 0,
  workers: process.env.CI ? 1 : undefined,
  reporter: [
    ['html'],
    ['junit', { outputFile: 'test-results/junit.xml' }]
  ],
  
  use: {
    baseURL: 'http://localhost:5289',
    trace: 'on-first-retry',
    screenshot: 'only-on-failure',
    video: 'retain-on-failure',
  },

  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
    // Firefox disabled - browser not installed
    // {
    //   name: 'firefox',
    //   use: { ...devices['Desktop Firefox'] },
    // },
    // WebKit tests temporarily disabled due to Blazor WASM timeout issue (BUG #144)
    // {
    //   name: 'webkit',
    //   use: { ...devices['Desktop Safari'] },
    // },
  ],

  // WebServer disabled - assumes app is already running on localhost:5000
  // To run tests: 
  // 1. Start backend: cd EmployeeWebbApi/EmployeeWebbApi && dotnet run
  // 2. Start frontend: cd DepartementManagement/Front && dotnet run  
  // 3. Run tests: cd DepartementManagement/Tests_E2E && npx playwright test
  
  // webServer: {
  //   command: 'npm run start',
  //   url: 'http://localhost:5000',
  //   reuseExistingServer: !process.env.CI,
  // },
});
