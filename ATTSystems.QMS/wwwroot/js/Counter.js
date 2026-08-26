$(document).ready(function () {

    async function loadCounterDisplay() {
        try {
            var response = await fetch('/Display/GetCurrentToken');
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
            var data = await response.json();
            $('#hospitalName').text(data.hospital);
            $('#tokenNumber').text(data.token);
            $('#counterNumber').text('COUNTER ' + data.counter);
            $('#nextToken').text(data.nextToken);
            $('#message').text(data.message);

        } catch (error) {
            console.error('Error loading queue data:', error);
        }
    }
    function updateClock() {
        var now = new Date();
        document.getElementById("currentTime").innerHTML =now.toLocaleTimeString('en-IN', {hour: '2-digit',minute: '2-digit',second: '2-digit',hour12: true});
        document.getElementById("currentDate").innerHTML =now.toLocaleDateString('en-IN', {weekday: 'long',day: '2-digit',month: 'long',year: 'numeric'});
    }

// Run immediately
updateClock();

// Update every second
setInterval(updateClock, 1000 - (Date.now() % 1000));
// Initial load
//updateDateTime();

// Update every second
//setInterval(updateDateTime, 1000);

    // Initial load
    loadCounterDisplay();

    // Refresh every 3 seconds
    setInterval(loadCounterDisplay, 3000);

});