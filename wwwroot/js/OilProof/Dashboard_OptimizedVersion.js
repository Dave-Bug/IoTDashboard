$(function () {
    var chartHistogram;

    // Store chart instances by their canvas IDs
    var charts = {};

    const chartIds = [
        "tankTempA", "tankTempB", "motionValA", "motionValB", "pumpRevA", "pumpRevB", "returnValA", "returnValB", "pumpPresA", "pumpPresB", "mixRise",
        "tankLiqA", "tankLiqB", "hoseTempA", "hoseTempB", "tankRoomA", "tankRoomB", "mixingHead"
    ];

    const chartLabels = [
        "Tank Temp. A", "Tank Temp. B", "Motion Val. A", "Motion Val. B", "Pump Rev. A", "Pump Rev. B", "Return Val. A", "Return Val. B", "Pump Pres. A", "Pump Pres. B", "Mix Rise",
        "Tank Liquid A", "Tank Liquid B", "Hose Temp. A", "Hose Temp. B", "Tank Room A", "Tank Room B", "Mixing Head"
    ];

    const xAxisLabel = Array.from({ length: 60 }, (_, i) => i + 1);
    const lineColor = 'rgba(18, 83, 163, 1)';

    function ChartLoader(chartID, chartLabel, chartDataKey, _isBeginAtZero) {
        $.ajax({
            type: "POST",
            url: "/Dashboard/GetParameterData",
            data: "",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {
                var _data = data;
                var _chartData = _data[chartDataKey];

                if (!charts[chartID]) {
                    var ctx = document.getElementById(chartID).getContext('2d');
                    charts[chartID] = new Chart(ctx, {
                        type: "line",
                        data: {
                            labels: xAxisLabel,
                            datasets: [{
                                label: chartLabel,
                                backgroundColor: lineColor,
                                data: _chartData,
                                borderColor: lineColor,
                                borderWidth: 3,
                                pointRadius: 0,
                                fill: false
                            }]
                        },
                        options: {
                            responsive: true,
                            animation: {
                                duration: 0
                            },
                            scales: {
                                x: {
                                    ticks: {
                                        font: {
                                            size: 8
                                        }
                                    }
                                },
                                y: {
                                    ticks: {
                                        font: {
                                            size: 8
                                        }
                                    },
                                    beginAtZero: _isBeginAtZero
                                }
                            },
                            plugins: {
                                legend: {
                                    display: false
                                }
                            }
                        }
                    });
                }
                else {
                    //charts[chartID].data.labels = _chartLabels;
                    charts[chartID].data.datasets[0].data = _chartData;
                    charts[chartID].update();
                }
            },
            error: function (err) {
                console.error("Error fetching chart data:", err);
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
                    { id: 'returnValA', value: latestData[6] },
                    { id: 'returnValB', value: latestData[7] },
                    { id: 'pumpPresA', value: latestData[8] },
                    { id: 'pumpPresB', value: latestData[9] },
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
                let avgReturnValA = latestData[6].reduce((a, b) => a + b, 0) / 60;
                let avgReturnValB = latestData[7].reduce((a, b) => a + b, 0) / 60;
                let avgPumpPresA = latestData[8].reduce((a, b) => a + b, 0) / 60;
                let avgPumpPresB = latestData[9].reduce((a, b) => a + b, 0) / 60;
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
                    { id: 'returnValA', value: avgReturnValA.toFixed(2) },
                    { id: 'returnValB', value: avgReturnValB.toFixed(2) },
                    { id: 'pumpPresA', value: avgPumpPresA.toFixed(2) },
                    { id: 'pumpPresB', value: avgPumpPresB.toFixed(2) },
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


    function Loader() {
        for (let i = 0; i < chartIds.length; i++) {
            let isPressure = false;
            if (i >= 2 && i <= 10) {
                isPressure = true;
            }

            ChartLoader(chartIds[i], chartLabels[i], i, isPressure);
            updateValues();
            averageValues();
        }
    }


    var intervalId;

    // Start dashboard initially
    UpperLimit();
    LowerLimit();
    Loader();

    // Set up interval for auto-refresh (every 1 seconds)
    var intervalId = setInterval(Loader, 1000);

    // Optional: Clear interval when page is navigated away
    $(window).on('beforeunload', function () {
        clearInterval(intervalId);
    });


    // Python Script
    window.addEventListener("beforeunload", function () {
        navigator.sendBeacon('/Dashboard/StopPython');
    });


});
