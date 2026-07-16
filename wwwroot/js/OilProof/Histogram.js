$(function () {
    const charts = {};
    const chartIds = [
        "tankTempA", "tankTempB", "motionValA", "motionValB", "pumpRevA", "pumpRevB", "returnValA", "returnValB",
        "pumpPresA", "pumpPresB", "mixRise", "tankLiqA", "tankLiqB", "hoseTempA", "hoseTempB",
        "tankRoomA", "tankRoomB", "mixingHead"
    ];

    const lineColor = 'rgba(18, 83, 163, 1)';

    function renderHistogram(canvasId) {
        $.ajax({
            type: "POST",
            url: "/Histogram/" + canvasId,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (histogramData) {
                const labels = histogramData[0];
                const dataPoints = histogramData[1];

                // Filter out zero frequencies
                const filteredLabels = [];
                const filteredData = [];
                for (let i = 0; i < dataPoints.length; i++) {
                    if (dataPoints[i] !== 0) {
                        filteredLabels.push(labels[i]);
                        filteredData.push(dataPoints[i]);
                    }
                }

                const chartData = {
                    labels: filteredLabels,
                    datasets: [{
                        label: "Frequency",
                        backgroundColor: lineColor,
                        borderColor: lineColor,
                        borderWidth: 5,
                        data: filteredData,
                        fill: false
                    }]
                };

                const chartOptions = {
                    responsive: true,
                    animation: { duration: 0 },
                    scales: {
                        x: {
                            ticks: { font: { size: 8 } },
                            barThickness: 10,
                            maxBarThickness: 10
                        },
                        y: {
                            ticks: { font: { size: 8 } },
                            beginAtZero: true
                        }
                    },
                    plugins: {
                        legend: { display: false }
                    }
                };

                if (!charts[canvasId]) {
                    const ctx = document.getElementById(canvasId).getContext('2d');
                    charts[canvasId] = new Chart(ctx, {
                        type: "bar",
                        data: chartData,
                        options: chartOptions
                    });
                } else {
                    charts[canvasId].data.labels = filteredLabels;
                    charts[canvasId].data.datasets[0].data = filteredData;
                    charts[canvasId].update();
                }
            }
        });
    }

    function updateValues() {
        // Make an AJAX call to the API to get the latest data
        fetch('/Dashboard/GetLatestData', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
        })
            .then(response => response.json())
            .then(latestData => {
                // Assuming your fields are ordered in the same way as in the backend
                const fields = [
                    { id: 'tankTempA', value: latestData[0], unit: '°C' },
                    { id: 'tankTempB', value: latestData[1], unit: '°C' },
                    { id: 'motionValA', value: latestData[2] },
                    { id: 'motionValB', value: latestData[3] },
                    { id: 'pumpRevA', value: latestData[4] },
                    { id: 'pumpRevB', value: latestData[5] },
                    { id: 'pumpPresA', value: latestData[6] },
                    { id: 'pumpPresB', value: latestData[7] },
                    { id: 'returnValA', value: latestData[8] },
                    { id: 'returnValB', value: latestData[9] },
                    { id: 'mixRise', value: latestData[10] },
                    { id: 'tankLiqA', value: latestData[11], unit: '°C' },
                    { id: 'tankLiqB', value: latestData[12], unit: '°C' },
                    { id: 'tankRoomA', value: latestData[13], unit: '°C' },
                    { id: 'tankRoomB', value: latestData[14], unit: '°C' },
                    { id: 'hoseTempA', value: latestData[15], unit: '°C' },
                    { id: 'hoseTempB', value: latestData[16], unit: '°C' },
                    { id: 'mixingHead', value: latestData[17], unit: '°C' }
                ];

                // Update each corresponding field in the DOM
                fields.forEach(field => {
                    const element = document.getElementById(field.id).closest('.monitor-card').querySelector('.main-value');
                    if (element) {
                        element.innerHTML = `${field.value} <span class="unit">${field.unit || ''}</span>`;
                    }
                });
            });
    }

    function UpperLimit() {
        // Make an AJAX call to the API to get the latest data
        fetch('/Dashboard/GetControlLimit', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
        })
            .then(response => response.json())
            .then(limitData => {
                // Assuming your fields are ordered in the same way as in the backend
                const fields = [
                    { id: 'tankTempA', value: limitData[0], unit: '°C' },
                    { id: 'tankTempB', value: limitData[2], unit: '°C' },
                    { id: 'motionValA', value: limitData[4] },
                    { id: 'pumpRevA', value: limitData[6] },
                    { id: 'pumpRevB', value: limitData[8] },
                    { id: 'pumpPresA', value: limitData[10] },
                    { id: 'pumpPresB', value: limitData[12] },
                    { id: 'returnValA', value: limitData[14] },
                    { id: 'returnValB', value: limitData[16] },
                    { id: 'mixRise', value: limitData[18] },
                    { id: 'tankLiqA', value: limitData[20], unit: '°C' },
                    { id: 'tankLiqB', value: limitData[22], unit: '°C' },
                    { id: 'tankRoomA', value: limitData[24], unit: '°C' },
                    { id: 'tankRoomB', value: limitData[26], unit: '°C' },
                    { id: 'hoseTempA', value: limitData[28], unit: '°C' },
                    { id: 'hoseTempB', value: limitData[30], unit: '°C' },
                    { id: 'mixingHead', value: limitData[32], unit: '°C' }
                ];

                // Update each corresponding field in the DOM
                fields.forEach(field => {
                    const element = document.getElementById(field.id).closest('.monitor-card').querySelector('.ucl-value');
                    if (element) {
                        element.innerHTML = `UCL: ${field.value} <span class="unit">${field.unit || ''}</span>`;
                    }
                });
            });
    }

    function LowerLimit() {
        // Make an AJAX call to the API to get the latest data
        fetch('/Dashboard/GetControlLimit', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
        })
            .then(response => response.json())
            .then(limitData => {
                // Assuming your fields are ordered in the same way as in the backend
                const fields = [
                    { id: 'tankTempA', value: limitData[1], unit: '°C' },
                    { id: 'tankTempB', value: limitData[3], unit: '°C' },
                    { id: 'motionValA', value: limitData[5] },
                    { id: 'pumpRevA', value: limitData[7] },
                    { id: 'pumpRevB', value: limitData[9] },
                    { id: 'pumpPresA', value: limitData[11] },
                    { id: 'pumpPresB', value: limitData[13] },
                    { id: 'returnValA', value: limitData[15] },
                    { id: 'returnValB', value: limitData[17] },
                    { id: 'mixRise', value: limitData[19] },
                    { id: 'tankLiqA', value: limitData[21], unit: '°C' },
                    { id: 'tankLiqB', value: limitData[23], unit: '°C' },
                    { id: 'tankRoomA', value: limitData[25], unit: '°C' },
                    { id: 'tankRoomB', value: limitData[27], unit: '°C' },
                    { id: 'hoseTempA', value: limitData[29], unit: '°C' },
                    { id: 'hoseTempB', value: limitData[31], unit: '°C' },
                    { id: 'mixingHead', value: limitData[33], unit: '°C' }
                ];

                // Update each corresponding field in the DOM
                fields.forEach(field => {
                    const element = document.getElementById(field.id).closest('.monitor-card').querySelector('.lcl-value');
                    if (element) {
                        element.innerHTML = `UCL: ${field.value} <span class="unit">${field.unit || ''}</span>`;
                    }
                });
            });
    }

    function averageValues() {
        // Make an AJAX call to the API to get the latest data
        fetch('/Dashboard/GetParameterData', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
        })
            .then(response => response.json())
            .then(latestData => {

                let avgTankTempA = latestData[0].reduce((a, b) => a + b, 0) / 60;
                let avgTankTempB = latestData[1].reduce((a, b) => a + b, 0) / 60;
                let avgMotionValA = latestData[2].reduce((a, b) => a + b, 0) / 60;
                let avgMotionValB = latestData[3].reduce((a, b) => a + b, 0) / 60;
                let avgPumpRevA = latestData[4].reduce((a, b) => a + b, 0) / 60;
                let avgPumpRevB = latestData[5].reduce((a, b) => a + b, 0) / 60;
                let avgPumpPresA = latestData[6].reduce((a, b) => a + b, 0) / 60;
                let avgPumpPresB = latestData[7].reduce((a, b) => a + b, 0) / 60;
                let avgReturnValA = latestData[8].reduce((a, b) => a + b, 0) / 60;
                let avgReturnValB = latestData[9].reduce((a, b) => a + b, 0) / 60;
                let avgMixRise = latestData[10].reduce((a, b) => a + b, 0) / 60;
                let avgTankLiqA = latestData[11].reduce((a, b) => a + b, 0) / 60;
                let avgTankLiqB = latestData[12].reduce((a, b) => a + b, 0) / 60;
                let avgTankRoomA = latestData[13].reduce((a, b) => a + b, 0) / 60;
                let avgTankRoomB = latestData[14].reduce((a, b) => a + b, 0) / 60;
                let avgHoseTempA = latestData[15].reduce((a, b) => a + b, 0) / 60;
                let avgHoseTempB = latestData[16].reduce((a, b) => a + b, 0) / 60;
                let avgMixingHead = latestData[17].reduce((a, b) => a + b, 0) / 60;

                const fields = [
                    { id: 'tankTempA', value: avgTankTempA.toFixed(2), unit: '°C' },
                    { id: 'tankTempB', value: avgTankTempB.toFixed(2), unit: '°C' },
                    { id: 'motionValA', value: avgMotionValA.toFixed(2) },
                    { id: 'motionValB', value: avgMotionValB.toFixed(2) },
                    { id: 'pumpRevA', value: avgPumpRevA.toFixed(2) },
                    { id: 'pumpRevB', value: avgPumpRevB.toFixed(2) },
                    { id: 'pumpPresA', value: avgPumpPresA.toFixed(2) },
                    { id: 'pumpPresB', value: avgPumpPresB.toFixed(2) },
                    { id: 'returnValA', value: avgReturnValA.toFixed(2) },
                    { id: 'returnValB', value: avgReturnValB.toFixed(2) },
                    { id: 'mixRise', value: avgMixRise.toFixed(2) },
                    { id: 'tankLiqA', value: avgTankLiqA.toFixed(2), unit: '°C' },
                    { id: 'tankLiqB', value: avgTankLiqB.toFixed(2), unit: '°C' },
                    { id: 'tankRoomA', value: avgTankRoomA.toFixed(2), unit: '°C' },
                    { id: 'tankRoomB', value: avgTankRoomB.toFixed(2), unit: '°C' },
                    { id: 'hoseTempA', value: avgHoseTempA.toFixed(2), unit: '°C' },
                    { id: 'hoseTempB', value: avgHoseTempB.toFixed(2), unit: '°C' },
                    { id: 'mixingHead', value: avgMixingHead.toFixed(2), unit: '°C' }
                ];

                // Update each corresponding field in the DOM
                fields.forEach(field => {
                    const element = document.getElementById(field.id).closest('.monitor-card').querySelector('.avg-value');
                    if (element) {
                        element.innerHTML = `Avg: ${field.value} <span class="unit">${field.unit || ''}</span>`;
                    }
                });
            });
    }


    averageValues()
    UpperLimit();
    LowerLimit();
    chartIds.forEach(renderHistogram);


    function Loader() {

        updateValues();
        averageValues();
    }


    var intervalId;

    // Start dashboard initially
    UpperLimit();
    LowerLimit();
    updateValues();
    chartIds.forEach(renderHistogram);
    Loader();

    // Set up interval for auto-refresh (every 1 seconds)
    var intervalId = setInterval(Loader, 1000);

    // Optional: Clear interval when page is navigated away
    $(window).on('beforeunload', function () {
        clearInterval(intervalId);
    });
});
