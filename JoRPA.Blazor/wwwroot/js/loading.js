// Loading Screen Progress Handler
let currentProgress = 0;
let progressInterval = null;

const loadingBar = document.querySelector('.loading-bar-fill');
const loadingPercentage = document.querySelector('.loading-percentage');
const loadingScreen = document.querySelector('.loading-screen');

// Update the progress bar and percentage display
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

// Simulate progress with realistic timing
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

// Hide the loading screen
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

// Start simulation immediately when script loads
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', () => {
        startProgressSimulation();
    });
} else {
    startProgressSimulation();
}

// Expose function globally for direct calls
window.hideLoadingScreen = hideLoadingScreen;

// Fallback: hide after a maximum time (in case Blazor doesn't call it)
setTimeout(() => {
    if (currentProgress < 100 && loadingScreen && loadingScreen.parentElement) {
        hideLoadingScreen();
    }
}, 30000); // 30 seconds timeout
