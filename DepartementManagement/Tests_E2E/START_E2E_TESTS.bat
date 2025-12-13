@echo off
REM ============================================================================
REM START_E2E_TESTS.bat - Run Playwright E2E Tests
REM ============================================================================

echo.
echo ============================================================================
echo  Running E2E Tests (Playwright)
echo ============================================================================
echo.

cd /d C:\Users\Farhat\source\repos\DepartementManagement\Tests_E2E

echo [1] Checking npm modules...
if not exist node_modules (
    echo Installing dependencies...
    call npm install
)

echo.
echo [2] Running E2E Tests in UI Mode (RECOMMENDED)
echo    Choose option:
echo    - Press A for UI Mode (see tests visually)
echo    - Press B for CLI Mode (headless)
echo    - Press D for Debug Mode (step-by-step)
echo.

set /p choice="Enter choice (A/B/D): "

if /i "%choice%"=="A" (
    echo Running in UI Mode...
    call npx playwright test --ui
) else if /i "%choice%"=="B" (
    echo Running in CLI Mode...
    call npx playwright test
) else if /i "%choice%"=="D" (
    echo Running in Debug Mode...
    call npx playwright test --debug
) else (
    echo Invalid choice. Running in UI Mode by default...
    call npx playwright test --ui
)

echo.
echo [3] Opening test report...
call npx playwright show-report

pause
