/**
 * Camera interop module for Blazor
 * Provides access to device camera for photo capture
 */

/**
 * CameraInterop
 * JavaScript interop module for camera functionality in Blazor application
 * Handles camera access, frame capture, and file uploads
 */
window.CameraInterop = {
    /**
     * Initializes camera access and sets up video stream
     * @async
     * @param {string} videoElementId - ID of the HTML video element to display the camera stream
     * @param {string} canvasElementId - ID of the HTML canvas element for frame capture
     * @returns {Promise<Object>} Result object with success status and stream object or error message
     * @returns {boolean} result.success - Whether the camera access was successful
     * @returns {MediaStream} [result.stream] - The media stream object if successful
     * @returns {string} [result.error] - Error message if unsuccessful
     * @example
     * const result = await CameraInterop.takePhoto('videoElement', 'canvasElement');
     * if (result.success) {
     *   console.log('Camera ready');
     * }
     */
    takePhoto: async function (videoElementId, canvasElementId) {
        try {
            const stream = await navigator.mediaDevices.getUserMedia({
                video: { facingMode: 'environment', width: { ideal: 1280 }, height: { ideal: 720 } },
                audio: false
            });

            const videoElement = document.getElementById(videoElementId);
            videoElement.srcObject = stream;

            return {
                success: true,
                stream: stream
            };
        } catch (err) {
            console.error('Camera error:', err);
            return {
                success: false,
                error: err.message
            };
        }
    },

    /**
     * Captures a single frame from the video stream and returns it as PNG image data
     * @param {string} videoElementId - ID of the HTML video element displaying the camera stream
     * @param {string} canvasElementId - ID of the HTML canvas element to draw the frame to
     * @returns {Object} Result object with success status and image data or error message
     * @returns {boolean} result.success - Whether the frame capture was successful
     * @returns {string} [result.imageData] - Base64-encoded PNG image data if successful
     * @returns {string} [result.error] - Error message if unsuccessful
     * @example
     * const result = CameraInterop.captureFrame('videoElement', 'canvasElement');
     * if (result.success) {
     *   const imageUrl = result.imageData; // Can be used as src for img element
     * }
     */
    captureFrame: function (videoElementId, canvasElementId) {
        try {
            const videoElement = document.getElementById(videoElementId);
            const canvasElement = document.getElementById(canvasElementId);
            const ctx = canvasElement.getContext('2d');

            canvasElement.width = videoElement.videoWidth;
            canvasElement.height = videoElement.videoHeight;
            ctx.drawImage(videoElement, 0, 0);

            return {
                success: true,
                imageData: canvasElement.toDataURL('image/png')
            };
        } catch (err) {
            console.error('Capture error:', err);
            return {
                success: false,
                error: err.message
            };
        }
    },

    /**
     * Stops the camera stream and releases media resources
     * Stops all active tracks and clears the video element's source object
     * @param {string} videoElementId - ID of the HTML video element with active camera stream
     * @returns {Object} Result object with success status
     * @returns {boolean} result.success - Whether the camera was stopped successfully
     * @returns {string} [result.error] - Error message if unsuccessful
     * @example
     * const result = CameraInterop.stopCamera('videoElement');
     */
    stopCamera: function (videoElementId) {
        try {
            const videoElement = document.getElementById(videoElementId);

            const stream = videoElement.srcObject;
            if (stream) {
                stream.getTracks().forEach(track => track.stop());
                videoElement.srcObject = null;
            }
            return { success: true };
        } catch (err) {
            return { success: false, error: err.message };
        }
    },

    /**
     * Uploads a file to the server using FormData
     * @async
     * @param {File} file - The file object to upload
     * @param {string} endpoint - The server endpoint URL to post the file to
     * @returns {Promise<Object>} Result object with success status and server response or error
     * @returns {boolean} result.success - Whether the upload was successful
     * @returns {*} [result.data] - The parsed JSON response from the server if successful
     * @returns {string} [result.error] - Error message if unsuccessful
     * @example
     * const file = document.getElementById('fileInput').files[0];
     * const result = await CameraInterop.uploadFile(file, '/api/upload');
     */
    uploadFile: async function (file, endpoint) {
        try {
            const formData = new FormData();
            formData.append('file', file, 'photo.jpg');

            const response = await fetch(endpoint, {
                method: 'POST',
                body: formData
            });

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const result = await response.json();
            return {
                success: true,
                data: result
            };
        } catch (err) {
            console.error('Upload error:', err);
            return {
                success: false,
                error: err.message
            };
        }
    }
};
