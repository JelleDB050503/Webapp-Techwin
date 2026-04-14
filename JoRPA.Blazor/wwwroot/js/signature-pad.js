/**
 * SignaturePad
 * Canvas-gebaseerde module voor tekenonderteking voor Blazor
 * Ondersteunt muis (bureaublad) en aanraakingsinvoer (mobiel) met DPI-bewuste rendering
 *
 * Functies:
 * - Tekenresolutie met schaling naar apparaatpixelverhouding
 * - Stateful tekenstatusbeheer voor meerdere canvas
 * - Aanraak- en muisgebeurtenisondersteuning
 * - Base64 PNG-export voor opslag en verzending
 * - Tekenstatustracking (actief tekenen, heeft inhoud)
 */

window.SignaturePad = {
    // Sla tekenstatusbeheer op per canvas-element
    _drawingState: new Map(),

    /**
     * Initialiseert canvas voor tekenen met DPI-bewuste schaling
     * Stelt tekengeometrie, lijngeometrie en tekenstatusin
     * Moet vóór tekenoperaties worden aangeroepen
     * @param {HTMLCanvasElement} canvasElement - Het te initialiseren canvas-element
     * @example
     * const canvas = document.getElementById('signaturePad');
     * SignaturePad.initializeCanvas(canvas);
     */
    initializeCanvas: function (canvasElement) {
        if (!canvasElement) return;

        const rect = canvasElement.getBoundingClientRect();
        const dpr = window.devicePixelRatio || 1;

        // Stel canvasgrootte in zodat deze aangeeft dat er DPI-schaling is
        canvasElement.width = rect.width * dpr;
        canvasElement.height = rect.height * dpr;

        const ctx = canvasElement.getContext('2d');
        ctx.scale(dpr, dpr);
        ctx.lineCap = 'round';
        ctx.lineJoin = 'round';
        ctx.lineWidth = 2;
        ctx.strokeStyle = '#1a2438';

        this._drawingState.set(canvasElement, {
            isDrawing: false,
            hasSignature: false
        });
    },

    /**
     * Begint een tekenstreek op de gespecificeerde coördinaten
     * Markeert canvas als ondertekeningsinhoud
     * @param {HTMLCanvasElement} canvasElement - Het canvas-element
     * @param {number} clientX - X-coördinaat (relatief aan viewport)
     * @param {number} clientY - Y-coördinaat (relatief aan viewport)
     * @example
     * SignaturePad.startDrawing(canvas, event.clientX, event.clientY);
     */
    startDrawing: function (canvasElement, clientX, clientY) {
        if (!canvasElement) return;

        const ctx = canvasElement.getContext('2d');
        const rect = canvasElement.getBoundingClientRect();
        const x = clientX - rect.left;
        const y = clientY - rect.top;

        ctx.beginPath();
        ctx.moveTo(x, y);

        const state = this._drawingState.get(canvasElement) || {};
        state.isDrawing = true;
        state.hasSignature = true;
        this._drawingState.set(canvasElement, state);
    },

    /**
     * Tekent een lijn van de huidige positie naar de gespecificeerde coördinaten
     * Tekent alleen als actief in een tekenstreek (startDrawing aangeroepen)
     * @param {HTMLCanvasElement} canvasElement - Het canvas-element
     * @param {number} clientX - X-coördinaat (relatief aan viewport)
     * @param {number} clientY - Y-coördinaat (relatief aan viewport)
     * @example
     * SignaturePad.draw(canvas, event.clientX, event.clientY);
     */
    draw: function (canvasElement, clientX, clientY) {
        if (!canvasElement) return;

        const state = this._drawingState.get(canvasElement);
        if (!state || !state.isDrawing) return;

        const ctx = canvasElement.getContext('2d');
        const rect = canvasElement.getBoundingClientRect();
        const x = clientX - rect.left;
        const y = clientY - rect.top;

        ctx.lineTo(x, y);
        ctx.stroke();
    },

    /**
     * Beëindigt de huidige tekenstreek en sluit het pad
     * @param {HTMLCanvasElement} canvasElement - Het canvas-element
     * @example
     * SignaturePad.endDrawing(canvas);
     */
    endDrawing: function (canvasElement) {
        if (!canvasElement) return;

        const ctx = canvasElement.getContext('2d');
        ctx.closePath();

        const state = this._drawingState.get(canvasElement);
        if (state) {
            state.isDrawing = false;
            this._drawingState.set(canvasElement, state);
        }
    },

    /**
     * Exporteert de ondertekening als een base64-gecodeerde PNG-afbeelding
     * @param {HTMLCanvasElement} canvasElement - Het canvas-element
     * @returns {string} Base64-gecodeerde PNG-gegevens-URL (data:image/png;base64,...)
     * @example
     * const signatureImage = SignaturePad.getSignatureData(canvas);
     * console.log(signatureImage); // "data:image/png;base64,..."
     */
    getSignatureData: function (canvasElement) {
        if (!canvasElement) return '';
        return canvasElement.toDataURL('image/png');
    },

    /**
     * Wist de canvas-tekenoppervlak en stelt ondertekeningsstatus opnieuw in
     * @param {HTMLCanvasElement} canvasElement - Het canvas-element
     * @example
     * SignaturePad.clearCanvas(canvas);
     */
    clearCanvas: function (canvasElement) {
        if (!canvasElement) return;

        const rect = canvasElement.getBoundingClientRect();
        const ctx = canvasElement.getContext('2d');

        ctx.clearRect(0, 0, rect.width, rect.height);

        const state = this._drawingState.get(canvasElement);
        if (state) {
            state.hasSignature = false;
            this._drawingState.set(canvasElement, state);
        }
    },

    /**
     * Controleert of het canvas actieve ondertekeningsinhoud heeft
     * @param {HTMLCanvasElement} canvasElement - Het canvas-element
     * @returns {boolean} Waar als canvas ondertekeningsgegevens heeft, onwaar als leeg
     * @example
     * if (SignaturePad.hasSignature(canvas)) {
     *   const data = SignaturePad.getSignatureData(canvas);
     * }
     */
    hasSignature: function (canvasElement) {
        if (!canvasElement) return false;

        const state = this._drawingState.get(canvasElement);
        return state ? state.hasSignature : false;
    }
};

