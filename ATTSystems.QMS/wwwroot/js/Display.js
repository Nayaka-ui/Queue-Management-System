$(document).ready(function () {
    // ============================================================
    // SETTINGS
    // ============================================================
    var speechEnabled = true;
    var voices = [];
    var announcementQueue = [];
    var isSpeaking = false;
    // ============================================================
    // DEBUG
    // ============================================================  
    window.addEventListener("focus", function () {});
    window.addEventListener("blur", function () {});
    // ============================================================
    // LOAD VOICES
    // ============================================================
    function loadVoices() {
        voices = speechSynthesis.getVoices();
    }
    loadVoices();
    if ('speechSynthesis' in window) {
        speechSynthesis.onvoiceschanged = loadVoices;
    }
    // ============================================================
    // CLOCK
    // ============================================================
    function updateClock() {
        var now = new Date();
        $('#currentTime').text(
            now.toLocaleTimeString('en-US', {
                hour: '2-digit',
                minute: '2-digit',
                second: '2-digit',
                hour12: true
            })
        );
        $('.current-date').text(
            now.toLocaleDateString('en-US', {
                weekday: 'long',
                day: '2-digit',
                month: 'long',
                year: 'numeric'
            })
        );
    }
    updateClock();
    setInterval(updateClock, 1000);
    // ============================================================
    // LOAD DISPLAY DATA
    // ============================================================
    function refreshDisplay() {
        if (isSpeaking)
            return;
        $.ajax({
            url: '/Display/GetDisplayData',
            type: 'GET',
            dataType: 'json',
            success: function (response) {
                if (!response.success)
                    return;
                var data = response.data;
                $('#hospitalName').html((data.hospitalName || 'Hospital') +' <span>QMS</span>');
                $('#departmentName').html('<i class="fas fa-building" style="color:#3b82f6;"></i> ' +(data.currentTokens &&data.currentTokens.length > 0? data.currentTokens[0].departmentName: 'Department'));
                updateTokens(data.currentTokens);
            },
            error: function (xhr) {        
                setTimeout(refreshDisplay, 5000);
            }
        });
    }
    // ============================================================
    // UPDATE TOKENS
    // ============================================================
    function updateTokens(tokens) {
        var container = $('#tokenGrid');
        container.empty();
        announcementQueue = [];
        if (!tokens || tokens.length === 0) {
            container.append('<tr>' +'<td colspan="4" class="text-center">No Active Calls</td>' +'</tr>');
            setTimeout(refreshDisplay, 5000);
            return;
        }
        tokens.forEach(function (token) {
            container.append(
                '<tr>' +
                '<td>' + token.tokenNumber + '</td>' +
                '<td>' + token.queueDate + '</td>' +
                '<td>' + token.status + '</td>' +
                '<td>' + token.counterName + '</td>' +
                '<td>' + token.doctor + '</td>' +
                '</tr>'
            );
            // Skip completed tokens if needed           
            announcementQueue.push({tokenNumber: token.tokenNumber,counterName: token.counterName});            
        });
        if (!isSpeaking) {
            speakNextToken();
        }
    }
    // ============================================================
    // SPEAK NEXT TOKEN
    // ============================================================
    function speakNextToken() {
        if (!speechEnabled)
            return;
        if (announcementQueue.length === 0) {
            isSpeaking = false;          
            setTimeout(function () {refreshDisplay();}, 3000);
            return;
        }
        var token = announcementQueue.shift();
        isSpeaking = true;
        var message ="Token Number " +token.tokenNumber +", please proceed to " +token.counterName+ "Counter";
        var speech = new SpeechSynthesisUtterance(message);
        speech.lang = "en-US";
        speech.rate = 0.9;
        speech.pitch = 1;
        speech.volume = 1;
        if (voices.length > 0) {
            speech.voice =voices.find(v => v.lang === "en-US") ||voices[0];
        }
        speech.onstart = function () {};
        speech.onend = function () {setTimeout(function () {speakNextToken();}, 1000);};
        speech.onerror = function (e) {setTimeout(function () {speakNextToken();}, 1000);};
        speechSynthesis.speak(speech);
    }
    // ============================================================
    // START
    // ============================================================
    refreshDisplay();
});