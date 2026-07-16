let monthlyChart = null;
let monthlyChart2 = null;

function getCurrentMonthName() {
    const now = new Date();
    return now.toLocaleString('default', { month: 'long' });
}

// ===============================
// LINE CHART (Monthly Consumption)
// ===============================
//function renderMonthlyChart() {
//    const chartCanvas = document.getElementById('monthlyChart');
//    if (!chartCanvas) return;

//    $.ajax({
//        url: '/PowerMonitoring/GetCurrentMonthDailySystemConsumption',
//        method: 'GET',
//        success: function (res) {
//            const ctx = chartCanvas.getContext('2d');
//            if (monthlyChart) monthlyChart.destroy();

//            monthlyChart = new Chart(ctx, {
//                type: 'line',
//                data: {
//                    labels: res.labels,
//                    datasets: [
//                        {
//                            label: 'SAN ACE',
//                            data: res.SANACE_TOTAL,
//                            borderColor: 'rgba(255, 99, 132, 1)',
//                            backgroundColor: 'rgba(255, 99, 132, 0.2)',
//                            fill: false,
//                            tension: 0.1
//                        },
//                        {
//                            label: 'SAN UPS',
//                            data: res.SANUPS_TOTAL,
//                            borderColor: 'rgba(54, 162, 235, 1)',
//                            backgroundColor: 'rgba(54, 162, 235, 0.2)',
//                            fill: false,
//                            tension: 0.1
//                        },
//                        {
//                            label: 'SAN MOTION',
//                            data: res.SANMOTION_TOTAL,
//                            borderColor: 'rgba(255, 206, 86, 1)',
//                            backgroundColor: 'rgba(255, 206, 86, 0.2)',
//                            fill: false,
//                            tension: 0.1
//                        },
//                        {
//                            label: 'MOTION',
//                            data: res.MOTION_TOTAL,
//                            borderColor: 'rgba(75, 192, 192, 1)',
//                            backgroundColor: 'rgba(75, 192, 192, 0.2)',
//                            fill: false,
//                            tension: 0.1
//                        },
//                        {
//                            label: 'TOTAL CONSUMPTION',
//                            data: res.TOTAL_CONSUMPTION,
//                            borderColor: 'rgba(153, 102, 255, 1)',
//                            backgroundColor: 'rgba(153, 102, 255, 0.2)',
//                            fill: false,
//                            tension: 0.1,
//                            hidden: true // HIDDEN BY DEFAULT
//                        }
//                    ]
//                },
//                options: {
//                    responsive: true,
//                    animation: false,
//                    plugins: {
//                        title: {
//                            display: true,
//                            text: 'Monthly Consumption'
//                        },
//                        legend: {
//                            display: true,
//                            position: 'top',
//                            onClick: function (e, legendItem, legend) {
//                                const index = legendItem.datasetIndex;
//                                const ci = legend.chart;
//                                const clickedLabel = legendItem.text;
//                                const alreadyVisible = ci.isDatasetVisible(index);

//                                if (clickedLabel === 'TOTAL CONSUMPTION') {
//                                    if (alreadyVisible) {
//                                        // Hide total → show all others
//                                        ci.hide(index);
//                                        ci.data.datasets.forEach((ds, i) => {
//                                            if (ds.label !== 'TOTAL CONSUMPTION') ci.show(i);
//                                        });
//                                    } else {
//                                        // Show total only
//                                        ci.data.datasets.forEach((ds, i) => {
//                                            if (ds.label === 'TOTAL CONSUMPTION') ci.show(i);
//                                            else ci.hide(i);
//                                        });
//                                    }
//                                } else {
//                                    // Toggle individual dataset
//                                    if (alreadyVisible) ci.hide(index);
//                                    else ci.show(index);

//                                    // Always keep total hidden unless clicked directly
//                                    ci.data.datasets.forEach((ds, i) => {
//                                        if (ds.label === 'TOTAL CONSUMPTION') ci.hide(i);
//                                    });
//                                }

//                                ci.update();
//                            }
//                        }
//                    },
//                    scales: {
//                        x: {
//                            title: { display: true, text: getCurrentMonthName() }
//                        },
//                        y: {
//                            title: { display: true, text: 'Consumption (kWh)' },
//                            beginAtZero: true
//                        }
//                    }
//                }
//            });
//        },
//        error: function (err) {
//            console.error('Failed to load monthly chart data', err);
//        }
//    });
//}
function renderMonthlyChart() {
    const chartCanvas = document.getElementById('monthlyChart');
    if (!chartCanvas) return;

    $.ajax({
        url: '/PowerMonitoring/GetCurrentMonthDailySystemConsumption',
        method: 'GET',
        success: function (res) {
            const ctx = chartCanvas.getContext('2d');
            if (monthlyChart) monthlyChart.destroy();

            monthlyChart = new Chart(ctx, {
                type: 'line',
                data: {
                    labels: res.labels,
                    datasets: [
                        {
                            label: 'BUILDING 1',
                            data: res.PQ_ANALYSIS_B1,
                            borderColor: 'rgba(75, 192, 192, 1)',
                            backgroundColor: 'rgba(75, 192, 192, 0.2)',
                            fill: false,
                            tension: 0.1
                        },
                        //{
                        //    label: 'BUILDING 2',
                        //    data: res.PQ_ANALYSIS_B2,
                        //    borderColor: 'rgba(255, 159, 64, 1)',
                        //    backgroundColor: 'rgba(255, 159, 64, 0.2)',
                        //    fill: false,
                        //    tension: 0.1
                        //},
                        {
                            label: 'BUILDING 4 (PROD)',
                            data: res.PQ_ANALYSIS,
                            borderColor: 'rgba(54, 162, 235, 1)',
                            backgroundColor: 'rgba(54, 162, 235, 0.2)',
                            fill: false,
                            tension: 0.1
                        },
                        {
                            label: 'BUILDING 4 (UTIL)',
                            data: res.PQ_ANALYSIS_U,
                            borderColor: 'rgba(255, 99, 132, 1)',
                            backgroundColor: 'rgba(255, 99, 132, 0.2)',
                            fill: false,
                            tension: 0.1
                        },
                        
                    ]
                },
                options: {
                    responsive: true,
                    animation: false,
                    plugins: {
                        title: {
                            display: true,
                            text: 'BUILDING 1-4 Monthly Total Consumption'
                        },
                        legend: {
                            display: true,  // Changed to true to show building labels
                            position: 'top'
                        }
                    },
                    scales: {
                        x: {
                            grid: {
                                display: false   // ✅ Show horizontal grid lines
                            },
                            title: {
                                display: true,
                                text: getCurrentMonthName()
                            }
                        },
                        y: {
                            grid: {
                                display: true   // ✅ Show horizontal grid lines
                            },
                            title: {
                                display: true,
                                text: 'Consumption (kWh)'
                            },
                            beginAtZero: true
                        }
                    }
                }
            });
        },
        error: function (xhr, status, error) {
            console.error('Error fetching chart data:', error);
        }
    });
}

// ===============================
// BAR CHART (Daily Consumption)
// ===============================
//function renderMonthlyChart2() {
//    const chartCanvas = document.getElementById('monthlyChart2');
//    if (!chartCanvas) return;

//    $.ajax({
//        url: '/PowerMonitoring/GetCurrentMonthDailySystemConsumption2',
//        method: 'GET',
//        success: function (res) {
//            const ctx = chartCanvas.getContext('2d');
//            if (monthlyChart2) monthlyChart2.destroy();

//            monthlyChart2 = new Chart(ctx, {
//                type: 'bar',
//                data: {
//                    labels: res.labels,
//                    datasets: [
//                        {
//                            label: 'SAN ACE',
//                            data: res.SANACE_TOTAL,
//                            backgroundColor: 'rgba(255, 99, 132, 0.7)',
//                            borderColor: 'rgba(255, 99, 132, 1)',
//                            borderWidth: 1
//                        },
//                        {
//                            label: 'SAN UPS',
//                            data: res.SANUPS_TOTAL,
//                            backgroundColor: 'rgba(54, 162, 235, 0.7)',
//                            borderColor: 'rgba(54, 162, 235, 1)',
//                            borderWidth: 1
//                        },
//                        {
//                            label: 'SAN MOTION',
//                            data: res.SANMOTION_TOTAL,
//                            backgroundColor: 'rgba(255, 206, 86, 0.7)',
//                            borderColor: 'rgba(255, 206, 86, 1)',
//                            borderWidth: 1
//                        },
//                        {
//                            label: 'MOTION',
//                            data: res.MOTION_TOTAL,
//                            backgroundColor: 'rgba(75, 192, 192, 0.7)',
//                            borderColor: 'rgba(75, 192, 192, 1)',
//                            borderWidth: 1
//                        },
//                        {
//                            label: 'TOTAL CONSUMPTION',
//                            data: res.TOTAL_CONSUMPTION,
//                            backgroundColor: 'rgba(153, 102, 255, 0.7)',
//                            borderColor: 'rgba(153, 102, 255, 1)',
//                            borderWidth: 1,
//                            hidden: true // HIDDEN BY DEFAULT
//                        }
//                    ]
//                },
//                options: {
//                    responsive: true,
//                    animation: false,
//                    plugins: {
//                        title: {
//                            display: true,
//                            text: 'Daily Consumption'
//                        },
//                        legend: {
//                            display: true,
//                            position: 'top',
//                            onClick: function (e, legendItem, legend) {
//                                const index = legendItem.datasetIndex;
//                                const ci = legend.chart;
//                                const clickedLabel = legendItem.text;
//                                const alreadyVisible = ci.isDatasetVisible(index);

//                                if (clickedLabel === 'TOTAL CONSUMPTION') {
//                                    if (alreadyVisible) {
//                                        ci.hide(index);
//                                        ci.data.datasets.forEach((ds, i) => {
//                                            if (ds.label !== 'TOTAL CONSUMPTION') ci.show(i);
//                                        });
//                                    } else {
//                                        ci.data.datasets.forEach((ds, i) => {
//                                            if (ds.label === 'TOTAL CONSUMPTION') ci.show(i);
//                                            else ci.hide(i);
//                                        });
//                                    }
//                                } else {
//                                    if (alreadyVisible) ci.hide(index);
//                                    else ci.show(index);

//                                    ci.data.datasets.forEach((ds, i) => {
//                                        if (ds.label === 'TOTAL CONSUMPTION') ci.hide(i);
//                                    });
//                                }

//                                ci.update();
//                            }
//                        }
//                    },
//                    scales: {
//                        x: {
//                            title: { display: true, text: getCurrentMonthName() }
//                        },
//                        y: {
//                            title: { display: true, text: 'Consumption (kWh)' },
//                            beginAtZero: true
//                        }
//                    }
//                }
//            });
//        },
//        error: function (err) {
//            console.error('Failed to load monthly chart data', err);
//        }
//    });
//}

// ===============================
// BAR CHART (Daily Consumption)
// ===============================
function renderMonthlyChart2() {
    const chartCanvas = document.getElementById('monthlyChart2');
    if (!chartCanvas) return;

    $.ajax({
        url: '/PowerMonitoring/GetCurrentMonthDailySystemConsumption2',
        method: 'GET',
        success: function (res) {
            const ctx = chartCanvas.getContext('2d');
            if (monthlyChart2) monthlyChart2.destroy();

            monthlyChart2 = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: res.labels,
                    datasets: [
                        {
                            label: 'BUILDING 1',
                            data: res.PQ_ANALYSIS_B1,
                            backgroundColor: 'rgba(75, 192, 192, 0.7)',
                            borderColor: 'rgba(75, 192, 192, 1)',
                            fill: false,
                            tension: 0.1
                        },
                        //{
                        //    label: 'BUILDING 2',
                        //    data: res.PQ_ANALYSIS_B2,
                        //    backgroundColor: 'rgba(255, 159, 64, 0.7)',
                        //    borderColor: 'rgba(255, 159, 64, 1)',
                        //    fill: false,
                        //    tension: 0.1
                        //},
                        {
                            label: 'BUILDING 4 (PROD)',
                            data: res.PQ_ANALYSIS,
                            backgroundColor: 'rgba(54, 162, 235, 0.7)',
                            borderColor: 'rgba(54, 162, 235, 1)',
                            borderWidth: 1
                        },
                        {
                            label: 'BUILDING 4 (UTIL)',
                            data: res.PQ_ANALYSIS_U,
                            backgroundColor: 'rgba(255, 99, 132, 0.7)',
                            borderColor: 'rgba(255, 99, 132, 1)',
                            borderWidth: 1
                        },
                    ]
                },
                options: {
                    responsive: true,
                    animation: false,
                    plugins: {
                        title: {
                            display: true,
                            text: 'Daily Consumption by Building'
                        },
                        legend: {
                            display: true,
                            position: 'top'
                        }
                    },
                    scales: {
                        x: {
                            grid: {
                                display: false   // ✅ Show horizontal grid lines
                            },
                            title: {
                                display: true,
                                text: getCurrentMonthName()
                            },
                            stacked: false // Set to true if you want stacked bars
                        },
                        y: {
                            grid: {
                                display: true   // ✅ Show horizontal grid lines
                            },
                            title: {
                                display: true,
                                text: 'Daily Consumption (kWh)'
                            },
                            beginAtZero: true
                        }
                    }
                }
            });
        },
        error: function (xhr, status, error) {
            console.error('Error fetching daily consumption data:', error);
        }
    });
}

document.addEventListener('DOMContentLoaded', function () {
    renderMonthlyChart();
    renderMonthlyChart2();
});


