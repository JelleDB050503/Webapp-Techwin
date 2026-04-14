/**
 * Handler voor laadschermvoortgang
 * Beheert het laadscherm van de toepassing met geanimeerde voortgangsbalk
 * Realistische voortgangstiming en automatische ontslag
 */

let currentProgress = 0;
let progressInterval = null;

const loadingBar = document.querySelector('.loading-bar-fill');
const loadingPercentage = document.querySelector('.loading-percentage');
const loadingScreen = document.querySelector('.loading-screen');

/**
 * Werkt de voortgangsbalk en percentageweergave bij
 * @param {number} progress - Voortgangswaarde van 0 tot 100
 * @example
 * updateProgress(50); // Stelt voortgangsbalk in op 50%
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
 * Simuleert realistische voortgang met variabele timing
 * - Langzamer aan het begin en einde (0-30%, 95-100%)
 * - Matige snelheid in het midden (30-70%)
 * - Geleidelijke vertraging naar voltooiing (70-95%)
 * Voorkomt bereiken van 100% totdat app volledig is geladen
 */
function startProgressSimulation() {
    progressInterval = setInterval(() => {
        // Langzamere voortgang aan het begin en einde
        if (currentProgress < 30) {
            currentProgress += Math.random() * 8;
        } else if (currentProgress < 70) {
            currentProgress += Math.random() * 5;
        } else if (currentProgress < 95) {
            currentProgress += Math.random() * 2;
        }

        // Overschrijd niet 95% totdat app gereed is
        if (currentProgress > 95) {
            currentProgress = 95;
        }

        updateProgress(currentProgress);
    }, 300);
}

/**
 * Verbergt het laadscherm met vervagingsanimatie
 * - Stopt voortgangsimulatie
 * - Voltooit voortgangsbalk tot 100%
 * - Vervaagt weg met CSS-overgang (500ms)
 * - Verwijdert element uit DOM
 * @async
 * @example
 * await hideLoadingScreen(); // Verbergen en laadscherm verwijderen
 */
function hideLoadingScreen() {
    if (progressInterval) {
        clearInterval(progressInterval);
    }

    // Spring naar 100%
    updateProgress(100);

    // Wacht even en vervag dan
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
 * INITIALISATIE
 * Start simulatie onmiddellijk wanneer script wordt geladen of DOM gereed is
 */
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', () => {
        startProgressSimulation();
    });
} else {
    startProgressSimulation();
}

// Stel hideLoadingScreen globaal beschikbaar voor Blazor interop
window.hideLoadingScreen = hideLoadingScreen;

/**
 * VEILIGHEIDSFALLBACK
 * Verbergt laadscherm automatisch na 30 seconden als veiligheidsmaatregel
 * voor het geval Blazor niet hideLoadingScreen() aanroept
 */
setTimeout(() => {
    if (currentProgress < 100 && loadingScreen && loadingScreen.parentElement) {
        hideLoadingScreen();
    }
}, 30000); // 30 seconden time-out
