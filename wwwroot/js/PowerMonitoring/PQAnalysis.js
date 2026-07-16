let pqChart = null;       // MAIN POWER
let pqChartU = null;     // U POWER
let pqChartB1 = null;     // B1 POWER
let pqChartB2 = null;     // B2 POWER
let pqChartB3 = null;     // B3 POWER  
let pqChartB3E = null;     // B3E POWER
let pqChartB4TC = null;
let autoRefreshInterval = null;

// ===============================
// Render MAIN PQ Chart (UNCHANGED)
// ===============================
function renderPQChart(type = "current", interval = 1, selectedDate = null) {
    const chartCanvas = document.getElementById("pqChart");
    if (!chartCanvas) return;

    const dateQuery = selectedDate ? `&date=${selectedDate}` : "";

    fetch(`/PowerMonitoring/GetPQAnalysisData?type=${type}&interval=${interval}${dateQuery}&ts=${Date.now()}`)
        .then(res => res.json())
        .then(data => {

            if (!Array.isArray(data) || data.length === 0) return;

            const maxPoints = 60;
            if (data.length > maxPoints) {
                data = data.slice(data.length - maxPoints);
            }

            const ctx = chartCanvas.getContext("2d");

            if (pqChart) pqChart.destroy();

            const labels = data.map(d =>
                new Date(d.time).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })
            );

            let datasets = [];

            if (type === "activepower") {
                datasets.push({
                    label: "Actual Energy",
                    data: data.map(d => d.value),
                    fill: false,
                    tension: 0.1
                });
            } else {
                // Both voltage and current use phase data
                datasets = [
                    { label: "Phase A", data: data.map(d => d.phaseA ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase B", data: data.map(d => d.phaseB ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase C", data: data.map(d => d.phaseC ?? 0), fill: false, tension: 0.1 }
                ];
            }

            // Build options - limit lines ONLY for voltage
            let options = {
                responsive: true,
                animation: false,
                plugins: {
                    title: {
                        display: true,
                        text: "Main Power – Building 4 LVSG-1",
                        font: {
                            size: 20
                        }
                    }
                },
                scales: {
                    y: {
                        position: 'left',   // 👈 Force Y-axis to left
                        grid: {
                            display: true   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: type === "current" ? "Current (6300A)" :
                                type === "voltage" ? "Voltage (200V)" :
                                    type === "activepower" ? "Actual Energy (kWh)" : ""
                        }
                    },
                    x: {
                        grid: {
                            display: false   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: "Time"
                        }
                    }
                }
            };


            // ONLY add voltage limit annotations when type is explicitly "voltage"
            if (type === "voltage") {
                options.plugins.annotation = {
                    annotations: {
                        lowerLimit: {
                            type: 'line',
                            yMin: 180,
                            yMax: 180,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '180V Min',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        },
                        upperLimit: {
                            type: 'line',
                            yMin: 220,
                            yMax: 220,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '220V Max',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        }
                    }
                };
            }

            pqChart = new Chart(ctx, {
                type: "line",
                data: { labels, datasets },
                options: options
            });
        })
        .catch(err => console.error("Main PQ error:", err));
}

// ===============================
// Render U PQ Chart (ADDED ONLY)
// ===============================
function renderPQChartU(type = "current", interval = 1, selectedDate = null) {
    const chartCanvas = document.getElementById("pqChartU");
    if (!chartCanvas) return;

    const dateQuery = selectedDate ? `&date=${selectedDate}` : "";

    fetch(`/PowerMonitoring/GetPQAnalysisDataU?type=${type}&interval=${interval}${dateQuery}&ts=${Date.now()}`)
        .then(res => res.json())
        .then(data => {

            if (!Array.isArray(data) || data.length === 0) return;

            const maxPoints = 60;
            if (data.length > maxPoints) {
                data = data.slice(data.length - maxPoints);
            }

            const ctx = chartCanvas.getContext("2d");

            if (pqChartU) pqChartU.destroy();

            const labels = data.map(d =>
                new Date(d.time).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })
            );

            let datasets = [];

            if (type === "activepower") {
                datasets.push({
                    label: "Actual Energy",
                    data: data.map(d => d.value),
                    fill: false,
                    tension: 0.1
                });
            } else {
                datasets = [
                    { label: "Phase A", data: data.map(d => d.phaseA ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase B", data: data.map(d => d.phaseB ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase C", data: data.map(d => d.phaseC ?? 0), fill: false, tension: 0.1 }
                ];
            }

            // Build options - limit lines ONLY for voltage (360V-440V)
            let options = {
                responsive: true,
                animation: false,
                plugins: {
                    title: {
                        display: true,
                        text: "Main Power – Building 4 LVSG-2",
                        font: {
                            size: 20
                        }
                    }
                },
                scales: {
                         y: {
                             position: 'left',   // 👈 Force Y-axis to left
                             grid: {
                                 display: true   // ✅ Show horizontal grid lines
                             },
                             title: {
                                 display: true,
                                 text: type === "current" ? "Current (4000A)" :
                                     type === "voltage" ? "Voltage (380V)" :
                                         type === "activepower" ? "Actual Energy (kWh)" : ""
                             }
                         },
                         x: {
                             grid: {
                                 display: false   // ✅ Show horizontal grid lines
                             },
                             title: {
                                 display: true,
                                 text: "Time"
                             }
                         }
                     }
                 };

            // ONLY add voltage limit annotations when type is explicitly "voltage"
            if (type === "voltage") {
                options.plugins.annotation = {
                    annotations: {
                        lowerLimit: {
                            type: 'line',
                            yMin: 360,
                            yMax: 360,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '360V Min',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        },
                        upperLimit: {
                            type: 'line',
                            yMin: 440,
                            yMax: 440,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '440V Max',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        }
                    }
                };
            }

            pqChartU = new Chart(ctx, {
                type: "line",
                data: { labels, datasets },
                options: options
            });
        })
        .catch(err => console.error("U PQ error:", err));
}

// ===============================
// Render B1 PQ Chart (ADDED ONLY)
// ===============================
function renderPQChartB1(type = "current", interval = 1, selectedDate = null) {
    const chartCanvas = document.getElementById("pqChartB1");
    if (!chartCanvas) return;

    const dateQuery = selectedDate ? `&date=${selectedDate}` : "";

    fetch(`/PowerMonitoring/GetPQAnalysisDataB1?type=${type}&interval=${interval}${dateQuery}&ts=${Date.now()}`)
        .then(res => res.json())
        .then(data => {

            if (!Array.isArray(data) || data.length === 0) return;

            const maxPoints = 60;
            if (data.length > maxPoints) {
                data = data.slice(data.length - maxPoints);
            }

            const ctx = chartCanvas.getContext("2d");

            if (pqChartB1) pqChartB1.destroy();

            const labels = data.map(d =>
                new Date(d.time).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })
            );

            let datasets = [];

            if (type === "activepower") {
                datasets.push({
                    label: "Actual Energy",
                    data: data.map(d => d.value),
                    fill: false,
                    tension: 0.1
                });
            } else {
                datasets = [
                    { label: "Phase A", data: data.map(d => d.phaseA ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase B", data: data.map(d => d.phaseB ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase C", data: data.map(d => d.phaseC ?? 0), fill: false, tension: 0.1 }
                ];
            }

            // Build options - limit lines ONLY for voltage (360V-440V)
            let options = {
                responsive: true,
                animation: false,
                plugins: {
                    title: {
                        display: true,
                        text: "Main Power – Building 1",
                        font: {
                            size: 20
                        }
                    }
                },
                scales: {
                    y: {
                        position: 'left',   // 👈 Force Y-axis to left
                        grid: {
                            display: true   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: type === "current" ? "Current (6300A)" :
                                type === "voltage" ? "Voltage (230V)" :
                                    type === "activepower" ? "Actual Energy (kWh)" : ""
                        }
                    },
                    x: {
                        grid: {
                            display: false   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: "Time"
                        }
                    }
                }
            };

            // ONLY add voltage limit annotations when type is explicitly "voltage"
            if (type === "voltage") {
                options.plugins.annotation = {
                    annotations: {
                        lowerLimit: {
                            type: 'line',
                            yMin: 200,
                            yMax: 200,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '200V Min',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        },
                        upperLimit: {
                            type: 'line',
                            yMin: 240,
                            yMax: 240,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '240V Max',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        }
                    }
                };
            }

            pqChartB1 = new Chart(ctx, {
                type: "line",
                data: { labels, datasets },
                options: options
            });
        })
        .catch(err => console.error("B1 PQ error:", err));
}

// ===============================
// Render B2 PQ Chart (ADDED ONLY)
// ===============================
function renderPQChartB2(type = "current", interval = 1, selectedDate = null) {
    const chartCanvas = document.getElementById("pqChartB2");
    if (!chartCanvas) return;

    const dateQuery = selectedDate ? `&date=${selectedDate}` : "";

    fetch(`/PowerMonitoring/GetPQAnalysisDataB2?type=${type}&interval=${interval}${dateQuery}&ts=${Date.now()}`)
        .then(res => res.json())
        .then(data => {

            if (!Array.isArray(data) || data.length === 0) return;

            const maxPoints = 60;
            if (data.length > maxPoints) {
                data = data.slice(data.length - maxPoints);
            }

            const ctx = chartCanvas.getContext("2d");

            if (pqChartB2) pqChartB2.destroy();

            const labels = data.map(d =>
                new Date(d.time).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })
            );

            let datasets = [];

            if (type === "activepower") {
                datasets.push({
                    label: "Actual Energy",
                    data: data.map(d => d.value),
                    fill: false,
                    tension: 0.1
                });
            } else {
                datasets = [
                    { label: "Phase A", data: data.map(d => d.phaseA ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase B", data: data.map(d => d.phaseB ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase C", data: data.map(d => d.phaseC ?? 0), fill: false, tension: 0.1 }
                ];
            }

            // Build options - limit lines ONLY for voltage (360V-440V)
            let options = {
                responsive: true,
                animation: false,
                plugins: {
                    title: {
                        display: true,
                        text: "Main Power – Building 2",
                        font: {
                            size: 20
                        }
                    }
                },
                scales: {
                    y: {
                        position: 'left',   // 👈 Force Y-axis to left
                        grid: {
                            display: true   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: type === "current" ? "Current (6300A)" :
                                type === "voltage" ? "Voltage (230V)" :
                                    type === "activepower" ? "Actual Energy (kWh)" : ""
                        }
                    },
                    x: {
                        grid: {
                            display: false   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: "Time"
                        }
                    }
                }
            };



            // ONLY add voltage limit annotations when type is explicitly "voltage"
            if (type === "voltage") {
                options.plugins.annotation = {
                    annotations: {
                        lowerLimit: {
                            type: 'line',
                            yMin: 200,
                            yMax: 200,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '200V Min',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        },
                        upperLimit: {
                            type: 'line',
                            yMin: 240,
                            yMax: 240,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '240V Max',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        }
                    }
                };
            }

            pqChartB2 = new Chart(ctx, {
                type: "line",
                data: { labels, datasets },
                options: options
            });
        })
        .catch(err => console.error("B2 PQ error:", err));
}

// ===============================
// Render B3 PQ Chart (ADDED ONLY)
// ===============================
function renderPQChartB3(type = "current", interval = 1, selectedDate = null) {
    const chartCanvas = document.getElementById("pqChartB3");
    if (!chartCanvas) return;

    const dateQuery = selectedDate ? `&date=${selectedDate}` : "";

    fetch(`/PowerMonitoring/GetPQAnalysisDataB3?type=${type}&interval=${interval}${dateQuery}&ts=${Date.now()}`)
        .then(res => res.json())
        .then(data => {

            if (!Array.isArray(data) || data.length === 0) return;

            const maxPoints = 60;
            if (data.length > maxPoints) {
                data = data.slice(data.length - maxPoints);
            }

            const ctx = chartCanvas.getContext("2d");

            if (pqChartB3) pqChartB3.destroy();

            const labels = data.map(d =>
                new Date(d.time).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })
            );

            let datasets = [];

            if (type === "activepower") {
                datasets.push({
                    label: "Actual Energy",
                    data: data.map(d => d.value),
                    fill: false,
                    tension: 0.1
                });
            } else {
                datasets = [
                    { label: "Phase A", data: data.map(d => d.phaseA ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase B", data: data.map(d => d.phaseB ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase C", data: data.map(d => d.phaseC ?? 0), fill: false, tension: 0.1 }
                ];
            }

            // Build options - limit lines ONLY for voltage (360V-440V)
            let options = {
                responsive: true,
                animation: false,
                plugins: {
                    title: {
                        display: true,
                        text: "Main Power – Building 3 Expansion",
                        font: {
                            size: 20
                        }
                    }
                },
                scales: {
                    y: {
                        position: 'left',   // 👈 Force Y-axis to left
                        grid: {
                            display: true   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: type === "current" ? "Current (6300A)" :
                                type === "voltage" ? "Voltage (230V)" :
                                    type === "activepower" ? "Actual Energy (kWh)" : ""
                        }
                    },
                    x: {
                        grid: {
                            display: false   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: "Time"
                        }
                    }
                }
            };



            // ONLY add voltage limit annotations when type is explicitly "voltage"
            if (type === "voltage") {
                options.plugins.annotation = {
                    annotations: {
                        lowerLimit: {
                            type: 'line',
                            yMin: 200,
                            yMax: 200,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '200V Min',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        },
                        upperLimit: {
                            type: 'line',
                            yMin: 240,
                            yMax: 240,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '240V Max',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        }
                    }
                };
            }

            pqChartB3 = new Chart(ctx, {
                type: "line",
                data: { labels, datasets },
                options: options
            });
        })
        .catch(err => console.error("B3 PQ error:", err));
}

// ===============================
// Render B3E PQ Chart (ADDED ONLY)
// ===============================
function renderPQChartB3E(type = "current", interval = 1, selectedDate = null) {
    const chartCanvas = document.getElementById("pqChartB3E");
    if (!chartCanvas) return;

    const dateQuery = selectedDate ? `&date=${selectedDate}` : "";

    fetch(`/PowerMonitoring/GetPQAnalysisDataB3E?type=${type}&interval=${interval}${dateQuery}&ts=${Date.now()}`)
        .then(res => res.json())
        .then(data => {

            if (!Array.isArray(data) || data.length === 0) return;

            const maxPoints = 60;
            if (data.length > maxPoints) {
                data = data.slice(data.length - maxPoints);
            }

            const ctx = chartCanvas.getContext("2d");

            if (pqChartB3E) pqChartB3E.destroy();

            const labels = data.map(d =>
                new Date(d.time).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })
            );

            let datasets = [];

            if (type === "activepower") {
                datasets.push({
                    label: "Actual Energy",
                    data: data.map(d => d.value),
                    fill: false,
                    tension: 0.1
                });
            } else {
                datasets = [
                    { label: "Phase A", data: data.map(d => d.phaseA ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase B", data: data.map(d => d.phaseB ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase C", data: data.map(d => d.phaseC ?? 0), fill: false, tension: 0.1 }
                ];
            }

            // Build options - limit lines ONLY for voltage (360V-440V)
            let options = {
                responsive: true,
                animation: false,
                plugins: {
                    title: {
                        display: true,
                        text: "Main Power – Building 3 Existing",
                        font: {
                            size: 20
                        }
                    }
                },
                scales: {
                    y: {
                        position: 'left',   // 👈 Force Y-axis to left
                        grid: {
                            display: true   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: type === "current" ? "Current (6300A)" :
                                type === "voltage" ? "Voltage (230V)" :
                                    type === "activepower" ? "Actual Energy (kWh)" : ""
                        }
                    },
                    x: {
                        grid: {
                            display: false   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: "Time"
                        }
                    }
                }
            };



            // ONLY add voltage limit annotations when type is explicitly "voltage"
            if (type === "voltage") {
                options.plugins.annotation = {
                    annotations: {
                        lowerLimit: {
                            type: 'line',
                            yMin: 200,
                            yMax: 200,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '200V Min',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        },
                        upperLimit: {
                            type: 'line',
                            yMin: 240,
                            yMax: 240,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '240V Max',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        }
                    }
                };
            }

            pqChartB3E = new Chart(ctx, {
                type: "line",
                data: { labels, datasets },
                options: options
            });
        })
        .catch(err => console.error("B3E PQ error:", err));
}

// ===============================
// Render PQChartB4TC
// ===============================
function renderPQChartB4TC(type = "current", interval = 1, selectedDate = null) {
    const chartCanvas = document.getElementById("pqChartB4TC");
    if (!chartCanvas) return;

    const dateQuery = selectedDate ? `&date=${selectedDate}` : "";

    fetch(`/PowerMonitoring/GetPQAnalysisDataB4TC?type=${type}&interval=${interval}${dateQuery}&ts=${Date.now()}`)
        .then(res => res.json())
        .then(data => {

            if (!Array.isArray(data) || data.length === 0) return;

            const maxPoints = 60;
            if (data.length > maxPoints) {
                data = data.slice(data.length - maxPoints);
            }

            const ctx = chartCanvas.getContext("2d");

            if (pqChartB4TC) pqChartB4TC.destroy();

            const labels = data.map(d =>
                new Date(d.time).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })
            );

            let datasets = [];

            if (type === "activepower") {
                datasets.push({
                    label: "Actual Energy",
                    data: data.map(d => d.value),
                    fill: false,
                    tension: 0.1
                });
            } else {
                // Both voltage and current use phase data
                datasets = [
                    { label: "Phase A", data: data.map(d => d.phaseA ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase B", data: data.map(d => d.phaseB ?? 0), fill: false, tension: 0.1 },
                    { label: "Phase C", data: data.map(d => d.phaseC ?? 0), fill: false, tension: 0.1 }
                ];
            }

            // Build options - limit lines ONLY for voltage
            let options = {
                responsive: true,
                animation: false,
                plugins: {
                    title: {
                        display: true,
                        text: "Main Power – Technology Center",
                        font: {
                            size: 20
                        }
                    }
                },
                scales: {
                    y: {
                        position: 'left',   // 👈 Force Y-axis to left
                        grid: {
                            display: true   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: type === "current" ? "Current (6300A)" :
                                type === "voltage" ? "Voltage (230V)" :
                                    type === "activepower" ? "Actual Energy (kWh)" : ""
                        }
                    },
                    x: {
                        grid: {
                            display: false   // ✅ Show horizontal grid lines
                        },
                        title: {
                            display: true,
                            text: "Time"
                        }
                    }
                }
            };


            // ONLY add voltage limit annotations when type is explicitly "voltage"
            if (type === "voltage") {
                options.plugins.annotation = {
                    annotations: {
                        lowerLimit: {
                            type: 'line',
                            yMin: 200,
                            yMax: 200,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '200V Min',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        },
                        upperLimit: {
                            type: 'line',
                            yMin: 240,
                            yMax: 240,
                            borderColor: 'red',
                            borderWidth: 2,
                            borderDash: [5, 5],
                            label: {
                                display: true,
                                content: '240V Max',
                                position: 'end',
                                backgroundColor: 'red',
                                color: 'white',
                                font: { size: 10 }
                            }
                        }
                    }
                };
            }

            pqChartB4TC = new Chart(ctx, {
                type: "line",
                data: { labels, datasets },
                options: options
            });
        })
        .catch(err => console.error("TC PQ error:", err));
}
// ===============================
// CSV Export (UNCHANGED)
// ===============================
function exportPQCSV() {
    const selector = document.getElementById("dataSelector");
    const intervalSelector = document.getElementById("timeInterval");
    const type = selector ? selector.value : "current";
    const interval = intervalSelector ? parseInt(intervalSelector.value) : 1;

    window.open(`/PowerMonitoring/ExportPQAnalysisCSV?type=${type}&interval=${interval}`, "_blank");
}

// ===============================
// Auto-refresh (UPDATED to include BOTH)
// ===============================
function startPQAutoRefresh(selectedDate = null) {
    stopPQAutoRefresh();

    const selector = document.getElementById("dataSelector");
    const intervalSelector = document.getElementById("timeInterval");

    const type = selector?.value || "current";
    const interval = parseInt(intervalSelector?.value) || 1;

    autoRefreshInterval = setInterval(() => {
        renderPQChart(type, interval, selectedDate);
        renderPQChartU(type, interval, selectedDate);
        renderPQChartB1(type, interval, selectedDate);
        renderPQChartB2(type, interval, selectedDate);
        renderPQChartB3(type, interval, selectedDate);
        renderPQChartB3E(type, interval, selectedDate);
        renderPQChartB4TC(type, interval, selectedDate);
    }, interval * 3600000);
}

function stopPQAutoRefresh() {
    if (autoRefreshInterval) {
        clearInterval(autoRefreshInterval);
        autoRefreshInterval = null;
    }
}

// ===============================
// Initialize PQAnalysis Tab
// ===============================
function initPQAnalysisTab() {
    const selector = document.getElementById("dataSelector");
    const intervalSelector = document.getElementById("timeInterval");
    const exportBtn = document.getElementById("exportCsvBtn");
    const datePicker = document.getElementById("datePicker");

    function refreshChart() {
        const type = selector?.value || "current";
        const interval = parseInt(intervalSelector?.value) || 1;
        const selectedDate = datePicker?.value || null;

        renderPQChart(type, interval, selectedDate);
        renderPQChartU(type, interval, selectedDate);
        renderPQChartB1(type, interval, selectedDate);
        renderPQChartB2(type, interval, selectedDate);
        renderPQChartB3(type, interval, selectedDate);
        renderPQChartB3E(type, interval, selectedDate);
        renderPQChartB4TC(type, interval, selectedDate);
    }

    if (selector) selector.addEventListener("change", refreshChart);
    if (intervalSelector) intervalSelector.addEventListener("change", refreshChart);
    if (exportBtn) exportBtn.addEventListener("click", exportPQCSV);

    if (datePicker) {
        datePicker.addEventListener("change", () => {
            stopPQAutoRefresh();
            refreshChart();
        });
    }

    refreshChart();
    startPQAutoRefresh();
}

document.addEventListener("DOMContentLoaded", () => {
    initPQAnalysisTab();
});
