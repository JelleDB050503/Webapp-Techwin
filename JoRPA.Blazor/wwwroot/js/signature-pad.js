/**
 * Signature Pad - Canvas-based signature drawing
 * Supports both mouse and touch input for desktop and mobile
 */

window.SignaturePad = {
    // Store drawing state
    _drawingState: new Map(),

    /**
     * Initialize canvas for drawing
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
     * Start drawing at point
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
     * Draw line to point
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
     * End drawing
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
     * Get signature data as base64 PNG
     */
    getSignatureData: function (canvasElement) {
        if (!canvasElement) return '';
        return canvasElement.toDataURL('image/png');
    },

    /**
     * Clear the canvas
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
     * Check if canvas has signature data
     */
    hasSignature: function (canvasElement) {
        if (!canvasElement) return false;

        const state = this._drawingState.get(canvasElement);
        return state ? state.hasSignature : false;
    }
};

