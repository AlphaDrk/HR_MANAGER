import { test, expect, Page } from '@playwright/test';

/**
 * ==================================================================================
 * TESTS SYSTÈME (E2E) - WORKFLOW EMPLOYÉ COMPLET
 * ==================================================================================
 * 
 * CONFORMITÉ: Guideline Projet Test et Qualité Logiciel
 * 
 * NIVEAU DE TEST:
 * - Système (S): Tests end-to-end avec vraie interface utilisateur
 * 
 * TECHNIQUE:
 * - Boîte Noire - Scénario (BN-SC): Parcours utilisateur complet
 * 
 * EXIGENCES COUVERTES:
 * - REQ-002: Connexion utilisateur
 * - REQ-007: Création employé
 * - REQ-015: Demande de congé
 * - REQ-016: Approbation congé par manager
 * 
 * OUTILS:
 * - Playwright (framework E2E multi-navigateurs)
 * - Page Object Model (POM) pattern
 * - Screenshots automatiques à chaque étape
 * 
 * SCÉNARIO GLOBAL TC-050:
 * 1. Admin se connecte
 * 2. Admin crée un nouvel employé
 * 3. Employé active son compte (simulation email)
 * 4. Employé se connecte
 * 5. Employé demande un congé
 * 6. Manager se connecte
 * 7. Manager approuve le congé
 * 8. Employé vérifie l'approbation
 * 
 * CRITÈRES DE SUCCÈS:
 * - Toutes les étapes s'exécutent sans erreur
 * - Screenshots capturés à chaque transition
 * - Workflow complet vérifié (création → approbation)
 * 
 * DÉCLARATION IA:
 * - Structure Playwright suggérée par GitHub Copilot
 * - Patterns Page Object Model proposés par IA
 * - Sélecteurs CSS et assertions générés avec assistance IA
 * - Scénarios validés manuellement par équipe test
 * 
 * TEMPS D'EXÉCUTION CIBLE: < 2 minutes
 * PRIORITÉ: Critique
 * 
 * ==================================================================================
 */

/**
 * TC-050: Scénario complet - Workflow Employé
 * Niveau: Système (E2E)
 * Technique: Boîte noire - Scénario utilisateur (BN-SC)
 * Priorité: 🔴 Critique
 */

test.describe('Complete Employee Workflow', () => {
  let page: Page;

  test.beforeEach(async ({ browser }) => {
    page = await browser.newPage();
    await page.goto('/');
  });

  test.afterEach(async () => {
    await page.close();
  });

  test('TC-050: Admin creates employee, employee activates and logs in, requests leave, manager approves', async () => {
    // Step 1: Admin login
    await test.step('Admin logs in', async () => {
      await page.fill('#email', 'admin@hr.com');
      await page.fill('#password', 'Admin123!');
      await page.click('button[type="submit"]');
      
      await expect(page).toHaveURL(/.*dashboard/);
      await page.screenshot({ path: 'screenshots/01_admin_logged_in.png' });
    });

    // Step 2: Admin creates employee
    const newEmployeeEmail = `test.employee.${Date.now()}@company.com`;
    
    await test.step('Admin creates new employee', async () => {
      await page.click('a[href="/employees"]');
      await expect(page).toHaveURL(/.*employees/);
      
      await page.click('#btn-add-employee');
      await page.fill('#firstName', 'Test');
      await page.fill('#lastName', 'Employee');
      await page.fill('#email', newEmployeeEmail);
      await page.fill('#jobTitle', 'QA Engineer');
      await page.selectOption('#departmentId', '1');
      
      await page.click('button[type="submit"]');
      
      await expect(page.locator('.success-message')).toContainText('created successfully');
      await page.screenshot({ path: 'screenshots/02_employee_created.png' });
    });

    // Step 3: Simulate account activation (would normally be via email link)
    await test.step('Employee activates account', async () => {
      // In real scenario, would get activation token from email
      // For testing, we directly activate in database or use test endpoint
      const activationToken = 'test-activation-token'; // Mock
      
      await page.goto(`/activate?token=${activationToken}`);
      await expect(page.locator('.success-message')).toContainText('activated successfully');
      await page.screenshot({ path: 'screenshots/03_account_activated.png' });
    });

    // Step 4: Logout admin
    await test.step('Admin logs out', async () => {
      await page.click('#user-menu');
      await page.click('#logout-button');
      await expect(page).toHaveURL(/.*login/);
    });

    // Step 5: Employee logs in
    await test.step('Employee logs in', async () => {
      await page.fill('#email', newEmployeeEmail);
      await page.fill('#password', 'TempPassword123!');
      await page.click('button[type="submit"]');
      
      await expect(page).toHaveURL(/.*dashboard/);
      await page.screenshot({ path: 'screenshots/04_employee_logged_in.png' });
    });

    // Step 6: Employee requests leave
    await test.step('Employee requests leave', async () => {
      await page.click('a[href="/leaves"]');
      await page.click('#btn-request-leave');
      
      // Calculate dates (10 days from now, 5 days duration)
      const startDate = new Date();
      startDate.setDate(startDate.getDate() + 10);
      const endDate = new Date(startDate);
      endDate.setDate(endDate.getDate() + 4);
      
      await page.fill('#startDate', startDate.toISOString().split('T')[0]);
      await page.fill('#endDate', endDate.toISOString().split('T')[0]);
      await page.selectOption('#leaveType', 'Annual');
      await page.fill('#reason', 'Family vacation');
      
      await page.click('button[type="submit"]');
      
      await expect(page.locator('.success-message')).toContainText('Leave request submitted');
      await expect(page.locator('.leave-status')).toContainText('Pending');
      await page.screenshot({ path: 'screenshots/05_leave_requested.png' });
    });

    // Step 7: Employee logs out
    await test.step('Employee logs out', async () => {
      await page.click('#user-menu');
      await page.click('#logout-button');
    });

    // Step 8: Manager logs in
    await test.step('Manager logs in', async () => {
      await page.fill('#email', 'manager@hr.com');
      await page.fill('#password', 'Manager123!');
      await page.click('button[type="submit"]');
      
      await expect(page).toHaveURL(/.*dashboard/);
      await page.screenshot({ path: 'screenshots/06_manager_logged_in.png' });
    });

    // Step 9: Manager approves leave
    await test.step('Manager approves leave request', async () => {
      await page.click('a[href="/leaves"]');
      await page.selectOption('#filter-status', 'Pending');
      
      // Find the leave request
      const leaveRow = page.locator(`tr:has-text("${newEmployeeEmail}")`).first();
      await leaveRow.click();
      
      await page.click('#btn-approve');
      await page.fill('#approval-comments', 'Approved for vacation');
      await page.click('#btn-confirm-approve');
      
      await expect(page.locator('.success-message')).toContainText('Leave approved');
      await page.screenshot({ path: 'screenshots/07_leave_approved.png' });
    });

    // Step 10: Manager logs out
    await test.step('Manager logs out', async () => {
      await page.click('#user-menu');
      await page.click('#logout-button');
    });

    // Step 11: Employee logs back in to verify
    await test.step('Employee verifies approved leave', async () => {
      await page.fill('#email', newEmployeeEmail);
      await page.fill('#password', 'TempPassword123!');
      await page.click('button[type="submit"]');
      
      await page.click('a[href="/leaves"]');
      
      const approvedLeave = page.locator('.leave-item').first();
      await expect(approvedLeave.locator('.leave-status')).toContainText('Approved');
      await page.screenshot({ path: 'screenshots/08_employee_sees_approved_leave.png' });
    });

    // SUCCESS - All steps completed!
  });

  /**
   * TC-004: Login avec credentials valides
   */
  test('TC-004: Login with valid credentials returns JWT', async () => {
    await page.fill('#email', 'admin@hr.com');
    await page.fill('#password', 'Admin123!');
    await page.click('button[type="submit"]');
    
    // Should redirect to dashboard
    await expect(page).toHaveURL(/.*dashboard/);
    
    // Should have token in localStorage
    const token = await page.evaluate(() => localStorage.getItem('authToken'));
    expect(token).toBeTruthy();
    expect(token).toMatch(/^[\w-]*\.[\w-]*\.[\w-]*$/); // JWT format
  });

  /**
   * TC-005: Login avec mot de passe incorrect
   */
  test('TC-005: Login with incorrect password returns error', async () => {
    await page.fill('#email', 'admin@hr.com');
    await page.fill('#password', 'WrongPassword123!');
    await page.click('button[type="submit"]');
    
    // Should show error message
    await expect(page.locator('.error-message')).toContainText('Invalid credentials');
    
    // Should NOT redirect
    await expect(page).toHaveURL(/.*login/);
  });
});
