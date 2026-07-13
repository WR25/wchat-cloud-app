window.voiceRecorder = {
    audioContext: null,
    mediaRecorder: null,
    chunks: [],

    startRecording: function () {
        navigator.mediaDevices.getUserMedia({ audio: true })
            .then(stream => {
                window.voiceRecorder.audioContext = new AudioContext();
                window.voiceRecorder.mediaRecorder = new MediaRecorder(stream);

                window.voiceRecorder.mediaRecorder.ondataavailable = (event) => {
                    if (event.data.size > 0) {
                        window.voiceRecorder.chunks.push(event.data);
                    }
                };

                window.voiceRecorder.mediaRecorder.onstop = () => {
                    const blob = new Blob(window.voiceRecorder.chunks, { type: 'audio/mpeg' });
                    const reader = new FileReader();
                    reader.onloadend = function () {
                        const base64data = reader.result.split(',')[1];
                        DotNet.invokeMethodAsync('YourBlazorApp', 'OnRecordingComplete', base64data);
                    };
                    reader.readAsDataURL(blob);
                };

                window.voiceRecorder.mediaRecorder.start();
            })
            .catch(error => console.error('Error accessing microphone:', error));
    },

    stopRecording: function () {
        if (window.voiceRecorder.mediaRecorder && window.voiceRecorder.mediaRecorder.state === 'recording') {
            window.voiceRecorder.mediaRecorder.stop();
        }
    }
};
