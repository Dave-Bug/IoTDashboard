$(function () {

    const chartIds = [
        "tankTempA", "tankTempB", "motionValA", "motionValB", "pumpRevA", "pumpRevB", "returnValA", "returnValB", "pumpPresA", "pumpPresB", "mixRise",
        "tankLiqA", "tankLiqB", "hoseTempA", "hoseTempB", "tankRoomA", "tankRoomB", "mixingHead"
    ];

    var canvasId = document.querySelector('canvas[data-canvas-id]').getAttribute('data-canvas-id');

    let newChartId;
    for (let i = 0; i < chartIds.length; i++) {
        if (chartIds[i] === canvasId) {
            newChartId = i;
            break;
        }
    }

    function resizeCanvasToFill(id) {
        const canvas = document.getElementById(id);
        if (!canvas) return;

        const parent = canvas.parentElement;
        const dpr = window.devicePixelRatio || 1;

        // Set the canvas display size
        canvas.style.width = parent.clientWidth + 'px';
        canvas.style.height = parent.clientHeight + 'px';

        // Set the actual canvas size in memory, scaled by device pixel ratio
        canvas.width = parent.clientWidth * dpr;
        canvas.height = parent.clientHeight * dpr;

        // Scale the drawing context so charts are crisp
        const ctx = canvas.getContext('2d');
        ctx.setTransform(1, 0, 0, 1, 0, 0); // Reset transform
        ctx.scale(dpr, dpr);
    }
    

    
    let chartDashboard;
    let chartHistogram;

    const xAxisLabel = Array.from({ length: 60 }, (_, i) => i + 1);
    const lineColor = 'rgba(18, 83, 163, 1)';


    resizeCanvasToFill(canvasId);
    //Dashboard Data
    function ChartDataLoader() {
        $.ajax({
            type: "POST",
            url: "/Dashboard/GetParameterData",
            data: "",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (data) {
                var _data = data;
                var _chartData = _data[newChartId];

                if (!chartDashboard) {
                    var ctx = document.getElementById(canvasId).getContext('2d');
                    chartDashboard = new Chart(ctx, {
                        type: "line",
                        data: {
                            labels: xAxisLabel,
                            datasets: [{
                                label: "Histogram",
                                backgroundColor: lineColor,
                                data: _chartData,
                                borderColor: lineColor,
                                borderWidth: 5,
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
                                    beginAtZero: false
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
                    chartDashboard.data.datasets[0].data = _chartData;
                    chartDashboard.update();
                }
            },
            error: function (err) {
                console.error("Error fetching chart data:", err);
            }
        });
    }


    resizeCanvasToFill("chart_histogram");
    //histogram
    function Histogram() {
        $.ajax({
            type: "POST",
            url: "/Histogram/" + canvasId,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (histogramData) {
                var labels = histogramData[0];
                var dataPoints = histogramData[1];

                // Filter out zero values
                var filteredLabels = [];
                var filteredData = [];
                for (let i = 0; i < dataPoints.length; i++) {
                    if (dataPoints[i] !== 0) {
                        filteredLabels.push(labels[i]);
                        filteredData.push(dataPoints[i]);
                    }
                }

                if (!chartHistogram) {
                    var ctx = document.getElementById("chart_histogram").getContext('2d');
                    chartHistogram = new Chart(ctx, {
                        type: "bar",
                        data: {
                            labels: filteredLabels,
                            datasets: [{
                                label: "Frequency",
                                backgroundColor: lineColor,
                                borderColor: lineColor,
                                borderWidth: 5,
                                data: filteredData,
                                fill: false
                            }]
                        },
                        options: {
                            responsive: true,
                            animation: { duration: 0 },
                            scales: {
                                x: {
                                    ticks: { font: { size: 8 } }
                                },
                                y: {
                                    ticks: { font: { size: 8 } },
                                    beginAtZero: true
                                }
                            },
                            plugins: {
                                legend: { display: false }
                            }
                        }
                    });
                } else {
                    chartHistogram.data.labels = filteredLabels;
                    chartHistogram.data.datasets[0].data = filteredData;
                    chartHistogram.update();
                }
            },
            error: function (err) {
                console.error("Error fetching chart data:", err);
            }
        });
    }

    function averageValues() {
        fetch('/Dashboard/GetParameterData', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
        })
            .then(response => response.json())
            .then(latestData => {

                let avgData = latestData[newChartId].reduce((a, b) => a + b, 0) / 60;
                let unit = "°C";
                if (newChartId >= 2 && newChartId <= 10) {
                    unit = "";
                }
                
                
                const element = document.getElementById('avg-value');
                if (element) {
                    element.innerHTML = `${avgData.toFixed(2)} <span class="unit">${unit}</span>`;
                }
           });
    }

    function latestData() {
        fetch('/Dashboard/GetLatestData', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
        })
            .then(response => response.json())
            .then(latestData => {

                let data = latestData[newChartId];
                let unit = "°C";
                if (newChartId >= 2 && newChartId <= 10) {
                    unit = "";
                }


                const element = document.getElementById('main-value');
                if (element) {
                    element.innerHTML = `${data} <span class="unit">${unit}</span>`;
                }
            });
    }

    function Loader() {
        latestData();
        averageValues();
        ChartDataLoader();
    }

    
    
    Histogram();

    var intervalId = setInterval(Loader, 1000);

    // Optional: Clear interval when page is navigated away
    $(window).on('beforeunload', function () {
        clearInterval(intervalId);
    });

});
