/**
 * Camera interop module for Blazor
 * Provides access to device camera for photo capture
 */

window.CameraInterop = {
    takePhoto: async function (videoElementId, canvasElementId) {
        try {
            const videoElement = document.getElementById(videoElementId);
            if (!videoElement) {
                return {
                    success: false,
                    error: `Video element with id '${videoElementId}' not found in DOM`
                };
            }

            const stream = await navigator.mediaDevices.getUserMedia({
                video: { facingMode: 'environment', width: { ideal: 1280 }, height: { ideal: 720 } },
                audio: false
            });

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

    captureFrame: function (videoElementId, canvasElementId) {
        try {
            const videoElement = document.getElementById(videoElementId);
            if (!videoElement) {
                return {
                    success: false,
                    error: `Video element with id '${videoElementId}' not found in DOM`
                };
            }

            const canvasElement = document.getElementById(canvasElementId);
            if (!canvasElement) {
                return {
                    success: false,
                    error: `Canvas element with id '${canvasElementId}' not found in DOM`
                };
            }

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

    stopCamera: function (videoElementId) {
        try {
            const videoElement = document.getElementById(videoElementId);
            if (!videoElement) {
                return { success: true }; // Element already gone, no need to stop
            }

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
