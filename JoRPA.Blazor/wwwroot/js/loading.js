/**
 * Loading Screen Progress Handler
 * Manages the application loading screen with animated progress bar
 * Features realistic progress timing and auto-dismissal
 */

let currentProgress = 0;
let progressInterval = null;

const loadingBar = document.querySelector('.loading-bar-fill');
const loadingPercentage = document.querySelector('.loading-percentage');
const loadingScreen = document.querySelector('.loading-screen');

/**
 * Updates the progress bar and percentage display
 * @param {number} progress - Progress value from 0 to 100
 * @example
 * updateProgress(50); // Sets progress bar to 50%
 */
function updateProgress(progress) {
    currentProgress = Math.min(progress, 100);
    const percentage = Math.round(currentProgress);
    
    if (loadingBar) {
        loadingBar.style.width = percentage + '%';
    }
    
    if (loadingPercentage) {
        loadingPercentage.textContent = percentage + '%';
    }
}

/**
 * Simulates realistic progress with variable timing
 * - Slower at beginning and end (0-30%, 95-100%)
 * - Medium speed in middle (30-70%)
 * - Gradual slowdown toward completion (70-95%)
 * Prevents reaching 100% until app is fully loaded
 */
function startProgressSimulation() {
    progressInterval = setInterval(() => {
        // Slower progress at the beginning and end
        if (currentProgress < 30) {
            currentProgress += Math.random() * 8;
        } else if (currentProgress < 70) {
            currentProgress += Math.random() * 5;
        } else if (currentProgress < 95) {
            currentProgress += Math.random() * 2;
        }

        // Don't exceed 95% until app is ready
        if (currentProgress > 95) {
            currentProgress = 95;
        }

        updateProgress(currentProgress);
    }, 300);
}

/**
 * Hides the loading screen with fade-out animation
 * - Stops progress simulation
 * - Completes progress bar to 100%
 * - Fades out with CSS transition (500ms)
 * - Removes element from DOM
 * @async
 * @example
 * await hideLoadingScreen(); // Hide and remove loading screen
 */
export function hideLoadingScreen() {
    if (progressInterval) {
        clearInterval(progressInterval);
    }

    // Jump to 100%
    updateProgress(100);

    // Wait a moment then fade out
    setTimeout(() => {
        if (loadingScreen) {
            loadingScreen.classList.add('fade-out');
            setTimeout(() => {
                if (loadingScreen && loadingScreen.parentElement) {
                    loadingScreen.remove();
                }
            }, 500);
        }
    }, 300);
}

/**
 * INITIALIZATION
 * Starts simulation immediately when script loads or DOM is ready
 */
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', () => {
        startProgressSimulation();
    });
} else {
    startProgressSimulation();
}

// Expose hideLoadingScreen globally for Blazor interop
window.hideLoadingScreen = hideLoadingScreen;

/**
 * SAFETY FALLBACK
 * Auto-hides loading screen after 30 seconds as a safety net
 * in case Blazor fails to call hideLoadingScreen()
 */
setTimeout(() => {
    if (currentProgress < 100 && loadingScreen && loadingScreen.parentElement) {
        hideLoadingScreen();
    }
}, 30000); // 30 seconds timeout
