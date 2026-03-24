/**
 * SignaturePad
 * Canvas-based signature drawing module for Blazor
 * Supports mouse (desktop) and touch (mobile) input with DPI-aware rendering
 * 
 * Features:
 * - High-resolution drawing with device pixel ratio scaling
 * - Stateful drawing state management for multiple canvases
 * - Touch and mouse event support
 * - Base64 PNG export for storage and transmission
 * - Drawing state tracking (active drawing, has content)
 */

window.SignaturePad = {
    // Store drawing state per canvas element
    _drawingState: new Map(),

    /**
     * Initializes canvas for drawing with DPI-aware scaling
     * Sets up stroke style, line properties, and drawing state
     * Must be called before any drawing operations
     * @param {HTMLCanvasElement} canvasElement - The canvas element to initialize
     * @example
     * const canvas = document.getElementById('signaturePad');
     * SignaturePad.initializeCanvas(canvas);
     */
    initializeCanvas: function (canvasElement) {
        if (!canvasElement) return;

        const rect = canvasElement.getBoundingClientRect();
        const dpr = window.devicePixelRatio || 1;

        // Set canvas size to match display size with proper DPI scaling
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
     * Begins a drawing stroke at the specified coordinates
     * Marks canvas as having signature content
     * @param {HTMLCanvasElement} canvasElement - The canvas element
     * @param {number} clientX - X coordinate (relative to viewport)
     * @param {number} clientY - Y coordinate (relative to viewport)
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
     * Draws a line from the current position to the specified coordinates
     * Only draws if actively in a drawing stroke (startDrawing called)
     * @param {HTMLCanvasElement} canvasElement - The canvas element
     * @param {number} clientX - X coordinate (relative to viewport)
     * @param {number} clientY - Y coordinate (relative to viewport)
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
     * Ends the current drawing stroke and closes the path
     * @param {HTMLCanvasElement} canvasElement - The canvas element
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
     * Exports the signature as a base64-encoded PNG image
     * @param {HTMLCanvasElement} canvasElement - The canvas element
     * @returns {string} Base64-encoded PNG data URL (data:image/png;base64,...)
     * @example
     * const signatureImage = SignaturePad.getSignatureData(canvas);
     * console.log(signatureImage); // "data:image/png;base64,..."
     */
    getSignatureData: function (canvasElement) {
        if (!canvasElement) return '';
        return canvasElement.toDataURL('image/png');
    },

    /**
     * Clears the canvas drawing surface and resets signature state
     * @param {HTMLCanvasElement} canvasElement - The canvas element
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
     * Checks if the canvas has active signature content
     * @param {HTMLCanvasElement} canvasElement - The canvas element
     * @returns {boolean} True if canvas has signature data, false if empty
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

