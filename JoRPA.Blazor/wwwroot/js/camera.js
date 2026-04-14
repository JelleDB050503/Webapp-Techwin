/**
 * Camera interop-module voor Blazor
 * Biedt toegang tot apparaatcamera voor fotovastlegging
 */

/**
 * CameraInterop
 * JavaScript interop-module voor camerafunctionaliteit in Blazor-toepassing
 * Handelt cameratoegang, frameovername en bestandsuploads af
 */
window.CameraInterop = {
    /**
     * Initialiseert cameratoegang en stelt videostream in
     * @async
     * @param {string} videoElementId - ID van het HTML video-element voor camerastroom
     * @param {string} canvasElementId - ID van het HTML canvas-element voor framevastlegging
     * @returns {Promise<Object>} Resultaatobject met successtatus en streamobject of foutbericht
     * @returns {boolean} result.success - Of cameratoegang geslaagd was
     * @returns {MediaStream} [result.stream] - Het mediastreamobject bij succes
     * @returns {string} [result.error] - Foutbericht bij mislukking
     * @example
     * const result = await CameraInterop.takePhoto('videoElement', 'canvasElement');
     * if (result.success) {
     *   console.log('Camera gereed');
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
            console.error('Camerafout:', err);
            return {
                success: false,
                error: err.message
            };
        }
    },

    /**
     * Legt een enkel frame uit videostream vast en retourneert deze als PNG-afbeelding
     * @param {string} videoElementId - ID van het HTML video-element met camerastroom
     * @param {string} canvasElementId - ID van het HTML canvas-element voor frame
     * @returns {Object} Resultaatobject met successtatus en afbeeldingsgegevens of foutbericht
     * @returns {boolean} result.success - Of frameovername geslaagd was
     * @returns {string} [result.imageData] - Base64-gecodeerde PNG-afbeelding bij succes
     * @returns {string} [result.error] - Foutbericht bij mislukking
     * @example
     * const result = CameraInterop.captureFrame('videoElement', 'canvasElement');
     * if (result.success) {
     *   const imageUrl = result.imageData; // Kan als src voor img-element gebruikt worden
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
            console.error('Vaststelfel:', err);
            return {
                success: false,
                error: err.message
            };
        }
    },

    /**
     * Stopt camerastroom en geeft mediabronnen vrij
     * Stopt alle actieve tracks en wist het videolement
     * @param {string} videoElementId - ID van het HTML video-element met camerastroom
     * @returns {Object} Resultaatobject met successtatus
     * @returns {boolean} result.success - Of camera succesvol gestopt is
     * @returns {string} [result.error] - Foutbericht bij mislukking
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
     * Uploadt bestand naar server met FormData
     * @async
     * @param {File} file - Het bestandsobject om te uploaden
     * @param {string} endpoint - De server-eindpunt-URL om het bestand naar toe te posten
     * @returns {Promise<Object>} Resultaatobject met successtatus en serverantwoord of fout
     * @returns {boolean} result.success - Of upload geslaagd was
     * @returns {*} [result.data] - Het geparste JSON-antwoord van de server bij succes
     * @returns {string} [result.error] - Foutbericht bij mislukking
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
                throw new Error(`HTTP-fout! status: ${response.status}`);
            }

            const result = await response.json();
            return {
                success: true,
                data: result
            };
        } catch (err) {
            console.error('Uploadfout:', err);
            return {
                success: false,
                error: err.message
            };
        }
    }
};
