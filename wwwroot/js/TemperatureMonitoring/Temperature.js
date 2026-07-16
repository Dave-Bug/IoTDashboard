let devicesData = {}, acuData = {}, acuCurrentData = {}, acuTempHumData = {};
let devicesTempChart = null, devicesHumChart = null;
let acuCompressorChart = null, acuFanChart = null;
let modalCompressorChart = null, modalFanChart = null;
let modalTempChart = null, modalHumChart = null;

let currentSelectedDevice = null;
let currentSelectedAcu = null;
let currentOpenModalAcu = null;
const acuThresholds = {};  // ← add this line near the top
Chart.defaults.color = '#64748b';
Chart.defaults.borderColor = 'rgba(226,232,240,0.8)';
Chart.defaults.font = { family: "'Inter', sans-serif", size: 10 };

// ========================================
// SHARED CHART BUILDERS
// ========================================
function buildCompressorChart(canvasId, labels, unitData) {
    return new Chart(document.getElementById(canvasId).getContext('2d'), {
        type: 'line',
        data: {
            labels: labels || [],
            datasets: [
                { label: 'CMPR 1', data: unitData.compressor1 || [], borderColor: '#dc2626', backgroundColor: 'rgba(220,38,38,0.1)', borderWidth: 2, fill: false, tension: 0.4, pointRadius: 2 },
                { label: 'CMPR 2', data: unitData.compressor2 || [], borderColor: '#2563eb', backgroundColor: 'rgba(37,99,235,0.1)', borderWidth: 2, fill: false, tension: 0.4, pointRadius: 2 },
                { label: 'CMPR 3', data: unitData.compressor3 || [], borderColor: '#16a34a', backgroundColor: 'rgba(22,163,74,0.1)', borderWidth: 2, fill: false, tension: 0.4, pointRadius: 2 }
            ]
        },
        options: {
            responsive: true, maintainAspectRatio: false,
            plugins: { legend: { display: true, labels: { boxWidth: 12, font: { size: 10 } } } },
            scales: {
                x: { grid: { display: false }, ticks: { maxTicksLimit: 6, font: { size: 9 } } },
                y: { min: 0, max: 30, ticks: { stepSize: 5, font: { size: 9 } }, title: { display: true, text: 'Amps' } }
            }
        }
    });
}

function buildFanChart(canvasId, labels, unitData) {
    return new Chart(document.getElementById(canvasId).getContext('2d'), {
        type: 'line',
        data: {
            labels: labels || [],
            datasets: [
                { label: 'Indoor',    data: unitData.indoorFan   || [], borderColor: '#f59e0b', backgroundColor: 'rgba(245,158,11,0.1)', borderWidth: 2, fill: false, tension: 0.4, pointRadius: 2 },
                { label: 'Outdoor 1', data: unitData.outdoorFan1 || [], borderColor: '#8b5cf6', backgroundColor: 'rgba(139,92,246,0.1)', borderWidth: 2, fill: false, tension: 0.4, pointRadius: 2 },
                { label: 'Outdoor 2', data: unitData.outdoorFan2 || [], borderColor: '#06b6d4', backgroundColor: 'rgba(6,182,212,0.1)',  borderWidth: 2, fill: false, tension: 0.4, pointRadius: 2 }
            ]
        },
        options: {
            responsive: true, maintainAspectRatio: false,
            plugins: { legend: { display: true, labels: { boxWidth: 12, font: { size: 10 } } } },
            scales: {
                x: { grid: { display: false }, ticks: { maxTicksLimit: 6, font: { size: 9 } } },
                y: { min: 0, max: 10, ticks: { stepSize: 2, font: { size: 9 } }, title: { display: true, text: 'Amps' } }
            }
        }
    });
}

function createChart(canvasId, label, data, labels, borderColor, bgColor, max, step) {
    return new Chart(document.getElementById(canvasId).getContext('2d'), {
        type: 'line',
        data: {
            labels: labels || [],
            datasets: [{ label, data: data || [], borderColor, backgroundColor: bgColor, borderWidth: 2, fill: true, tension: 0.4, pointRadius: 2, pointHoverRadius: 5 }]
        },
        options: {
            responsive: true, maintainAspectRatio: false,
            plugins: { legend: { display: false } },
            scales: {
                x: { grid: { display: false }, ticks: { maxTicksLimit: 6, font: { size: 9 } } },
                y: { min: 0, max, grid: { color: bgColor }, ticks: { stepSize: step, font: { size: 9 }, color: borderColor } }
            }
        }
    });
}

// ========================================
// GLOBAL EVENTS
// ========================================
window.onclick = (e) => { if (e.target == document.getElementById('acuModal')) closeAcuModal(); };
document.addEventListener('keydown', (e) => { if (e.key === 'Escape') closeAcuModal(); });
document.querySelector(".factory-svg")?.addEventListener("click", function(e) {
    const pt = this.createSVGPoint();
    pt.x = e.clientX; pt.y = e.clientY;
    const svgP = pt.matrixTransform(this.getScreenCTM().inverse());
    console.log("X:", Math.round(svgP.x), "Y:", Math.round(svgP.y));
});

// ========================================
// NAVIGATION & TABS
// ========================================
function switchTab(tabName, targetAcu = null) {
    document.querySelectorAll('.tab-btn').forEach(btn => btn.classList.remove('active'));
    document.getElementById(tabName + 'Tab').classList.add('active');
    document.querySelectorAll('.tab-panel').forEach(panel => panel.classList.remove('active'));
    document.getElementById(tabName + 'Panel').classList.add('active');

    if (tabName === 'acu') {
        setTimeout(() => {
            const acuToSelect = targetAcu
                || document.querySelector('#acuPanel tr.selected')?.getAttribute('data-device')
                || document.querySelector('#acuPanel tr[data-device]')?.getAttribute('data-device');
            if (acuToSelect) {
                if (acuCompressorChart) { acuCompressorChart.destroy(); acuCompressorChart = null; }
                if (acuFanChart)        { acuFanChart.destroy();        acuFanChart = null; }
                selectAcuRow(acuToSelect);
            }
        }, 50);
    }

    if (tabName === 'schedule') {
    setTimeout(() => {
        const firstRow = document.querySelector('#schedulePanel tr[data-device]');
        if (firstRow) selectScheduleRow(firstRow.getAttribute('data-device'));
    }, 50);

    // ✅ Auto-fetch latest schedule datetimes from DB
    fetch('/TemperatureandHumidityMonitoring/GetLatestSchedule')
        .then(r => r.json())
        .then(data => {
            if (data?.startTime) {
                document.getElementById('scheduleStartTime').value = data.startTime;
            }
            if (data?.endTime) {
                document.getElementById('scheduleEndTime').value = data.endTime;
            }
        })
        .catch(err => console.error('Schedule fetch error:', err));
}
}
// Add these with the other chart variable declarations at the top
let scheduleCompressorChart = null, scheduleFanChart = null;

function selectScheduleRow(acuName) {
    document.querySelectorAll('#schedulePanel .devices-table tr').forEach(r => r.classList.remove('selected'));
    document.querySelector(`#schedulePanel tr[data-device="${acuName}"]`)?.classList.add('selected');
    document.getElementById('scheduleChartTitle').textContent = acuName;

    const unitData = acuCurrentData[acuName];
    if (!unitData) return;

    if (scheduleCompressorChart) { scheduleCompressorChart.destroy(); scheduleCompressorChart = null; }
    if (scheduleFanChart)        { scheduleFanChart.destroy();        scheduleFanChart = null; }

    scheduleCompressorChart = buildCompressorChart('scheduleCompressorChart', unitData.labels, unitData);
    scheduleFanChart        = buildFanChart('scheduleFanChart', unitData.labels, unitData);
}

function toggleAcuMode(btn) {
    const table = document.getElementById('acuTable');
    if (!table) return;

    const currentMode = table.getAttribute('data-mode') || 'monitoring';
    const nextMode = currentMode === 'monitoring' ? 'scheduling' : 'monitoring';

    switchAcuTableMode(nextMode);

    // Update button label & active state
    const icon = btn.querySelector('i');
    const label = btn.querySelector('span');
    if (nextMode === 'scheduling') {
        btn.classList.add('active');
        if (icon)  icon.className = 'fas fa-microchip';
        if (label) label.textContent = 'Monitoring';
    } else {
        btn.classList.remove('active');
        if (icon)  icon.className = 'fas fa-calendar-alt';
        if (label) label.textContent = 'Schedule';
    }
}
function selectFromMap(deviceName) {
    switchTab('devices');
    selectDevice(deviceName, 'devices');
    document.querySelector(`#devicesPanel tr[data-device="${deviceName}"]`)
        ?.scrollIntoView({ behavior: 'smooth', block: 'center' });
}

// ========================================
// DEVICE & ACU SELECTION
// ========================================
function selectDevice(deviceName, type) {
    currentSelectedDevice = deviceName;
    document.querySelectorAll(`#${type}Panel .devices-table tr`).forEach(r => r.classList.remove('selected'));
    document.querySelector(`#${type}Panel tr[data-device="${deviceName}"]`)?.classList.add('selected');
    document.getElementById('devicesChartTitle').textContent = deviceName;

    const data = devicesData[deviceName];
    if (!data) return;
    if (devicesTempChart) devicesTempChart.destroy();
    if (devicesHumChart)  devicesHumChart.destroy();
    devicesTempChart = createChart('devicesTempChart', 'Temperature', data.temp, data.labels, '#dc2626', 'rgba(220,38,38,0.15)', 50, 10);
    devicesHumChart  = createChart('devicesHumChart',  'Humidity',    data.hum,  data.labels, '#2563eb', 'rgba(37,99,235,0.15)', 100, 20);
}

function selectAcuRow(acuName) {
    currentSelectedAcu = acuName;
    document.querySelectorAll('#acuPanel .devices-table tr').forEach(r => r.classList.remove('selected'));
    document.querySelector(`#acuPanel tr[data-device="${acuName}"]`)?.classList.add('selected');
    document.getElementById('acuChartTitle').textContent = acuName;

    const unitData = acuCurrentData[acuName];
    if (!unitData) { console.warn('No data for', acuName); return; }

    if (acuCompressorChart) { acuCompressorChart.destroy(); acuCompressorChart = null; }
    if (acuFanChart)        { acuFanChart.destroy();        acuFanChart = null; }

    acuCompressorChart = buildCompressorChart('acuCompressorChart', unitData.labels, unitData);
    acuFanChart        = buildFanChart('acuFanChart', unitData.labels, unitData);
}

// ========================================
// MODAL CHARTS
// ========================================
function loadModalCurrentCharts(acuName) {
    fetch(`/TemperatureandHumidityMonitoring/GetAcuCurrentData?acuPrefixes=${encodeURIComponent(acuPrefixes.join(','))}`)
        .then(r => r.json())
        .then(freshData => {
            const d = freshData[acuName];
            if (!d) return;

            const t = acuThresholds[acuName] || {
                cmpr1Min: 0.5, cmpr1Max: 30, cmpr2Min: 0.5, cmpr2Max: 30, cmpr3Min: 0.5, cmpr3Max: 30,
                indoorFanMin: 0.5, indoorFanMax: 10, outdoorFan1Min: 0.5, outdoorFan1Max: 10, outdoorFan2Min: 0.5, outdoorFan2Max: 10
            };

            // ✅ Color code elements sequentially matching key mappings
            applyCurrentColor('valComp1', d.compressor1?.slice(-1)[0] ?? 0, 'cmpr1Min', 'cmpr1Max', t);
            applyCurrentColor('valComp2', d.compressor2?.slice(-1)[0] ?? 0, 'cmpr2Min', 'cmpr2Max', t);
            applyCurrentColor('valComp3', d.compressor3?.slice(-1)[0] ?? 0, 'cmpr3Min', 'cmpr3Max', t);
            
            applyCurrentColor('valIndoor',   d.indoorFan?.slice(-1)[0] ?? 0,   'indoorFanMin', 'indoorFanMax', t);
            applyCurrentColor('valOutdoor1', d.outdoorFan1?.slice(-1)[0] ?? 0, 'outdoorFan1Min', 'outdoorFan1Max', t);
            applyCurrentColor('valOutdoor2', d.outdoorFan2?.slice(-1)[0] ?? 0, 'outdoorFan2Min', 'outdoorFan2Max', t);

            if (modalCompressorChart) { modalCompressorChart.destroy(); }
            if (modalFanChart)        { modalFanChart.destroy(); }
            modalCompressorChart = buildCompressorChart('modalCompressorChart', d.labels, d);
            modalFanChart        = buildFanChart('modalFanChart', d.labels, d);
        })
        .catch(err => console.error('Error loading current data:', err));
}

function loadModalTempHumCharts(acuName) {
    fetch(`/TemperatureandHumidityMonitoring/GetAcuData?acuPrefixes=${encodeURIComponent(acuPrefixes.join(','))}`)
        .then(r => r.json())
        .then(data => {
            const acu = data[acuName];
            if (!acu) return;
            if (modalTempChart) modalTempChart.destroy();
            if (modalHumChart)  modalHumChart.destroy();
            modalTempChart = createChart('modalTempChart', 'Temperature (°C)', acu.temp, acu.labels, '#dc2626', 'rgba(220,38,38,0.1)', 50, 10);
            modalHumChart  = createChart('modalHumChart',  'Humidity (%)',      acu.hum,  acu.labels, '#2563eb', 'rgba(37,99,235,0.1)', 100, 20);
        })
        .catch(err => console.error('Temp/Hum modal error:', err));
}

// ========================================
// POLLING ENGINE
// ========================================
function updateDevicesLiveData() {
    fetch('/TemperatureandHumidityMonitoring/GetLatestDeviceData')
        .then(r => r.json()) // 👈 Directly parse JSON instead of treating it like text strings
        .then(data => {
            if (!data) return;
            Object.entries(data).forEach(([device, d]) => {
                const row = document.querySelector(`#devicesPanel tr[data-device="${device}"]`);
                if (row) {
                    const tc = row.querySelector('.temp-cell');
                    const hc = row.querySelector('.hum-cell');
                    const sp = row.querySelector('.status-pill');
                    const tm = row.querySelector('.time-cell');
                    if (tc) tc.innerHTML = `${parseFloat(d.fldTemperature).toFixed(1)}<span class="unit">°C</span>`;
                    if (hc) hc.innerHTML = `${parseFloat(d.fldHumidity).toFixed(1)}<span class="unit">%</span>`;
                    if (sp && sp.textContent !== d.fldStatus) {
                        sp.textContent = d.fldStatus;
                        sp.className = `status-pill status-${d.fldStatus?.toLowerCase() || 'critical'}`;
                    }
                    if (tm) tm.textContent = d.time;
                }
                const circle = document.querySelector(`.device[onclick*="${device}"]`);
                if (circle) {
                    const temp = parseFloat(d.fldTemperature);
                    circle.className = `device ${temp > 28 ? 'warning' : temp < 26 ? 'below' : 'normal'}`;
                }
            });
        })
        .catch(err => console.error('Device update error:', err));
}

function updateAcuLiveData() {
    Promise.all([
        fetch(`/TemperatureandHumidityMonitoring/GetAcuLatestData?acuPrefixes=${encodeURIComponent(acuPrefixes.join(','))}`).then(r => r.json()),
        fetch(`/TemperatureandHumidityMonitoring/GetAcuCurrentData?acuPrefixes=${encodeURIComponent(acuPrefixes.join(','))}`).then(r => r.json()),
        fetch(`/TemperatureandHumidityMonitoring/GetAcuData?acuPrefixes=${encodeURIComponent(acuPrefixes.join(','))}`).then(r => r.json())
    ])
    .then(([latestData, currentData, tempHumData]) => {
        if (!latestData) return;

        // 1. UPDATE MAIN ACU OVERVIEW TABLE
        document.querySelectorAll('#acuPanel tbody tr').forEach(row => {
            const device = row.getAttribute('data-device');
            const latest = latestData[device];
            const current = currentData[device];
            if (!latest || !current) return;

            const tc = row.querySelector('.temp-cell');
            const hc = row.querySelector('.hum-cell');
            if (tc) tc.innerHTML = `${parseFloat(latest.fldTemperature).toFixed(1)}<span class="unit">°C</span>`;
            if (hc) hc.innerHTML = `${parseFloat(latest.fldHumidity).toFixed(1)}<span class="unit">%</span>`;

            const last = arr => arr?.length ? parseFloat(arr.at(-1)) : 0;
            const cells = row.querySelectorAll('.current-cell');

            // ✅ 100% DYNAMIC: Grab values straight from database threshold cache
            const t = acuThresholds[device];

            // ✅ Only validate if the threshold profile has loaded into the memory matrix
            if (t) {
                updateCell(cells[0], last(current.compressor1), 'cmpr1Min', 'cmpr1Max', t);
                updateCell(cells[1], last(current.compressor2), 'cmpr2Min', 'cmpr2Max', t);
                updateCell(cells[2], last(current.compressor3), 'cmpr3Min', 'cmpr3Max', t);
                updateCell(cells[3], last(current.indoorFan),   'indoorFanMin', 'indoorFanMax', t);
                updateCell(cells[4], last(current.outdoorFan1), 'outdoorFan1Min', 'outdoorFan1Max', t);
                updateCell(cells[5], last(current.outdoorFan2), 'outdoorFan2Min', 'outdoorFan2Max', t);
            } else {
                // Fallback text hydration when database properties are pending fetch resolution
                cells[0].innerHTML = `${last(current.compressor1).toFixed(1)}<span class="unit">A</span>`;
                cells[1].innerHTML = `${last(current.compressor2).toFixed(1)}<span class="unit">A</span>`;
                cells[2].innerHTML = `${last(current.compressor3).toFixed(1)}<span class="unit">A</span>`;
                cells[3].innerHTML = `${last(current.indoorFan).toFixed(1)}<span class="unit">A</span>`;
                cells[4].innerHTML = `${last(current.outdoorFan1).toFixed(1)}<span class="unit">A</span>`;
                cells[5].innerHTML = `${last(current.outdoorFan2).toFixed(1)}<span class="unit">A</span>`;
            }

            const [fanBtn, coolBtn] = row.querySelectorAll('.table-toggle');
            if (fanBtn) { 
                fanBtn.classList.toggle('active', latest.fldFan == 1);
                fanBtn.disabled = latest.fldOn != 1;
            }
            if (coolBtn) { 
                coolBtn.classList.toggle('active', latest.fldCool == 1);
                coolBtn.disabled = latest.fldOn != 1 || latest.fldFan != 1; 
            }
            const rect = document.querySelector(`.acu-unit[data-acu="${device}"]`);
            if (rect) {
                const state = getAcuRectState(latest, current, device);
                rect.classList.remove('fan-on', 'fan-off', 'power-off', 'alert');
                rect.classList.add(state);
            }
        });

        // 2. UPDATE SCHEDULE TABLE TOGGLES IN REAL-TIME
        document.querySelectorAll('#scheduleTable tbody tr[data-device]').forEach(row => {
            const device = row.getAttribute('data-device');
            const latest = latestData[device];
            if (!latest) return;

            const fanBtn  = row.querySelector('.fan-toggle');
            const coolBtn = row.querySelector('.cool-toggle');

            if (fanBtn) {
                fanBtn.classList.toggle('active', latest.fldFan == 1);
                fanBtn.disabled = latest.fldOn != 1;
            }

            if (coolBtn) {
                coolBtn.classList.toggle('active', latest.fldCool == 1);
                coolBtn.disabled = (latest.fldOn != 1 || latest.fldFan != 1);
            }
        });

        acuCurrentData = currentData;
        acuTempHumData = tempHumData;

        // 3. SAFE LIVE MODAL HYDRATION
        try {
            const modal = document.getElementById('acuModal');
            if (modal?.style.display === 'flex' && currentOpenModalAcu) {
                const latest  = latestData[currentOpenModalAcu];
                const current = currentData[currentOpenModalAcu];

                if (latest) {
                    document.getElementById('modalTemp').textContent = `${parseFloat(latest.fldTemperature).toFixed(1)}°C`;
                    document.getElementById('modalHum').textContent  = `${parseFloat(latest.fldHumidity).toFixed(1)}%`;

                    const statusEl = document.getElementById('modalSystemStatus');
                    if (statusEl) {
                        statusEl.innerHTML  = latest.fldOn == 1 ? '🟢 RUNNING' : '🔴 OFF';
                        statusEl.className  = `value ${latest.fldOn == 1 ? 'status-on' : 'status-off'}`;
                    }

                    const rect = document.querySelector(`.acu-unit[data-acu="${currentOpenModalAcu}"]`);
                    if (rect) {
                        const state = getAcuRectState(latest, current, currentOpenModalAcu);
                        rect.classList.remove('fan-on', 'fan-off', 'power-off', 'alert');
                        rect.classList.add(state);
                    }

                    const [mFan, mCool] = ['modalFanToggle','modalCoolToggle'].map(id => document.getElementById(id));
                    if (mFan)  mFan.classList.toggle('active', latest.fldFan == 1);
                    if (mCool) { mCool.classList.toggle('active', latest.fldCool == 1); mCool.disabled = latest.fldFan != 1; }
                    updateModalAlertBanner(latest, current);
                }

                if (current) {
                    const lastVal = arr => arr?.length ? parseFloat(arr.at(-1)) : 0;
                    
                    // ✅ 100% DYNAMIC: Pull from threshold dictionary array cache context directly
                    const t = acuThresholds[currentOpenModalAcu];

                    if (t) {
                        // Pass exact metric property pointers down to components
                        applyCurrentColor('valComp1', lastVal(current.compressor1), 'cmpr1Min', 'cmpr1Max', t);
                        applyCurrentColor('valComp2', lastVal(current.compressor2), 'cmpr2Min', 'cmpr2Max', t);
                        applyCurrentColor('valComp3', lastVal(current.compressor3), 'cmpr3Min', 'cmpr3Max', t);
                        
                        applyCurrentColor('valIndoor',   lastVal(current.indoorFan),   'indoorFanMin', 'indoorFanMax', t);
                        applyCurrentColor('valOutdoor1', lastVal(current.outdoorFan1), 'outdoorFan1Min', 'outdoorFan1Max', t);
                        applyCurrentColor('valOutdoor2', lastVal(current.outdoorFan2), 'outdoorFan2Min', 'outdoorFan2Max', t);
                    } else {
                        // Raw metric output representation text fallback handling
                        document.getElementById('valComp1').textContent   = lastVal(current.compressor1).toFixed(1) + ' A';
                        document.getElementById('valComp2').textContent   = lastVal(current.compressor2).toFixed(1) + ' A';
                        document.getElementById('valComp3').textContent   = lastVal(current.compressor3).toFixed(1) + ' A';
                        document.getElementById('valIndoor').textContent  = lastVal(current.indoorFan).toFixed(1) + ' A';
                        document.getElementById('valOutdoor1').textContent = lastVal(current.outdoorFan1).toFixed(1) + ' A';
                        document.getElementById('valOutdoor2').textContent = lastVal(current.outdoorFan2).toFixed(1) + ' A';
                    }
                }
            }
        } catch (modalErr) {
            console.error('Handled isolated error within modal loop rendering:', modalErr);
        }

        refreshStatusBarFromTable();
    })
    .catch(err => console.error('ACU live update error context tracking:', err));
}


function refreshActiveTrendCharts() {
    if (currentSelectedDevice) {
        fetch(`/TemperatureandHumidityMonitoring/GetDeviceChartData?device=${encodeURIComponent(currentSelectedDevice)}`)
            .then(r => r.json())
            .then(chartData => {
                devicesData[currentSelectedDevice] = chartData;
                if (devicesTempChart && devicesHumChart) {
                    devicesTempChart.data.labels = devicesHumChart.data.labels = chartData.labels || [];
                    devicesTempChart.data.datasets[0].data = chartData.temp || [];
                    devicesHumChart.data.datasets[0].data  = chartData.hum  || [];
                    devicesTempChart.update('none');
                    devicesHumChart.update('none');
                }
            });
    }
    if (currentSelectedAcu && acuCompressorChart && acuFanChart) selectAcuRow(currentSelectedAcu);

    const modal = document.getElementById('acuModal');
    if (modal?.style.display === 'flex' && currentOpenModalAcu) {
        loadModalCurrentCharts(currentOpenModalAcu);
        loadModalTempHumCharts(currentOpenModalAcu);
    }
}

// ========================================
// HARDWARE CONTROLS
// ========================================
function toggleTableMode(deviceName, mode, btn, event = null) {
    if (event) event.stopPropagation();
    btn.classList.add('loading');

    const row = document.querySelector(`#acuPanel tr[data-device="${deviceName}"]`);
    if (!row) { btn.classList.remove('loading'); return; }

    const [fanBtn, coolBtn] = row.querySelectorAll('.table-toggle');
    let newFan  = fanBtn.classList.contains('active') ? 1 : 0;
    let newCool = coolBtn.classList.contains('active') ? 1 : 0;

    // ✅ Read current power state from button disabled status
    // fanBtn is disabled when power is off, so if it's not disabled, power is on
    let newOn = fanBtn.disabled ? 0 : 1;

    if (mode === 'fan')  { newFan = newFan ? 0 : 1; if (!newFan) newCool = 0; }
    if (mode === 'cool') {
        if (!newFan) { showTableToast('Turn on FAN first', 'error'); btn.classList.remove('loading'); return; }
        newCool = newCool ? 0 : 1;
    }

    fetch('/TemperatureandHumidityMonitoring/SetAcuMode', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ device: deviceName, fldOn: newOn, fldFan: newFan, fldCool: newCool })
    })
    .then(r => r.json())
    .then(data => {
        if (!data.success) { showTableToast('Failed: ' + (data.error || 'Unknown'), 'error'); return; }

        fanBtn.classList.toggle('active', newFan === 1);
        coolBtn.classList.toggle('active', newCool === 1);
        coolBtn.disabled = !newFan || !newOn;

        const mFan  = document.getElementById('modalFanToggle');
        const mCool = document.getElementById('modalCoolToggle');
        if (mFan)  mFan.classList.toggle('active', newFan === 1);
        if (mCool) { mCool.classList.toggle('active', newCool === 1); mCool.disabled = !newFan; }

        const rect = document.querySelector(`.acu-unit[data-acu="${deviceName}"]`);
        if (rect) { rect.classList.remove('fan-on','fan-off'); rect.classList.add(newFan ? 'fan-on' : 'fan-off'); }

         // ✅ Log the action
    if (mode === 'fan')  logDeviceAction(deviceName, newFan  === 1 ? 'Fan turned ON'   : 'Fan turned OFF');
    if (mode === 'cool') logDeviceAction(deviceName, newCool === 1 ? 'Cool turned ON'  : 'Cool turned OFF');

    refreshStatusBarFromTable();
        showTableToast(`${deviceName}: ${mode.toUpperCase()} ${mode === 'fan' ? (newFan ? 'ON':'OFF') : (newCool ? 'ON':'OFF')}`, 'success');
    })
    .catch(err => { console.error('Toggle error:', err); showTableToast('Network error', 'error'); })
    .finally(() => btn.classList.remove('loading'));
}


function onScheduleTargetChange(selectElement) {
    const table = document.getElementById('scheduleTable');
    if (!table) return;

    if (selectElement.value === 'specific') {
        // Show checkboxes, uncheck all
        table.classList.add('show-checkboxes');
        const masterCheck = document.getElementById('scheduleCheckAll');
        if (masterCheck) masterCheck.checked = false;
        document.querySelectorAll('.schedule-check').forEach(cb => cb.checked = false);

    } else {
        // Hide checkboxes, check all (all = selected implicitly)
        table.classList.remove('show-checkboxes');
        const masterCheck = document.getElementById('scheduleCheckAll');
        if (masterCheck) masterCheck.checked = true;
        document.querySelectorAll('.schedule-check').forEach(cb => cb.checked = true);
    }
}
function toggleAllScheduleChecks(masterCb) {
    document.querySelectorAll('.schedule-check').forEach(cb => cb.checked = masterCb.checked);
}
function saveAcuSchedule() {
    const startTimeInput = document.getElementById('scheduleStartTime');
    const endTimeInput = document.getElementById('scheduleEndTime');
    const targetSelect = document.getElementById('scheduleTarget');
    const statusMsg = document.getElementById('scheduleStatusMessage');

    if (!startTimeInput || !endTimeInput || !targetSelect || !statusMsg) return;

    const startTimeVal = startTimeInput.value; // Format: "yyyy-MM-ddTHH:mm"
    const endTimeVal = endTimeInput.value;

    // 1. Check if both fields are filled out
    if (!startTimeVal || !endTimeVal) {
        statusMsg.style.display = 'block';
        statusMsg.style.background = '#fef2f2';
        statusMsg.style.color = '#dc2525';
        statusMsg.innerText = '⚠️ Please select both Start and End Date & Time.';
        return;
    }

    // 3. Collect targeted devices
    let targetDevices = [];
    if (targetSelect.value === 'all') {
        document.querySelectorAll('.schedule-check').forEach(cb => {
            targetDevices.push(cb.value);
        });
    } else {
        document.querySelectorAll('.schedule-check:checked').forEach(cb => {
            targetDevices.push(cb.value);
        });
    }

    if (targetDevices.length === 0) {
        statusMsg.style.display = 'block';
        statusMsg.style.background = '#fef2f2';
        statusMsg.style.color = '#dc2525';
        statusMsg.innerText = '⚠️ No specific ACU units selected.';
        return;
    }

    // Show saving state
    statusMsg.style.display = 'block';
    statusMsg.style.background = '#f0fdf4'; 
    statusMsg.style.color = '#15803d';
    statusMsg.innerText = 'Saving schedule configuration...';

    // 4. Fetch POST request to save schedule data
    fetch('/TemperatureandHumidityMonitoring/SaveAcuSchedule', { 
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
            startTime: startTimeVal,
            endTime: endTimeVal,
            devices: targetDevices
        })
    })
    .then(r => r.json())
    .then(data => {
        if (data.success) {
            statusMsg.style.background = '#f0fdf4';
            statusMsg.style.color = '#15803d';
            statusMsg.innerText = '✅ Schedule saved successfully!';

            // 🎯 AUTO FETCH: Convert input value ("2026-06-09T14:30") to matching column template format ("MM-dd HH:mm")
            const formatDateTimeString = (rawDateTime) => {
                if (!rawDateTime) return "--";
                const d = new Date(rawDateTime);
                if (isNaN(d.getTime())) return "--";
                
                const month = String(d.getMonth() + 1).padStart(2, '0');
                const day = String(d.getDate()).padStart(2, '0');
                const hours = String(d.getHours()).padStart(2, '0');
                const minutes = String(d.getMinutes()).padStart(2, '0');
                
                return `${month}-${day} ${hours}:${minutes}`;
            };

            const displayStart = formatDateTimeString(startTimeVal);
            const displayEnd = formatDateTimeString(endTimeVal);

            // 🔄 Loop through saved devices to instantly rewrite HTML cells and update lookup models
            targetDevices.forEach(device => {
                const cleanDev = device.trim();

                // A. Force-update table row strings instantly
                const row = document.querySelector(`tr[data-device="${cleanDev}"]`);
                if (row) {
                    const timeCells = row.querySelectorAll('.time-cell');
                    if (timeCells.length >= 2) {
                        timeCells[0].innerText = displayStart; // Start Col
                        timeCells[1].innerText = displayEnd;   // End Col
                    }
                }

                // B. Keep local inline data cache updated for window navigation/tab switching
                if (typeof acuSchedules !== 'undefined') {
                    if (!acuSchedules[cleanDev]) {
                        acuSchedules[cleanDev] = {};
                    }
                    // Updating internal dictionary properties matching view structures
                    acuSchedules[cleanDev].fldStartTime = startTimeVal;
                    acuSchedules[cleanDev].fldEndTime = endTimeVal;
                }

                logDeviceAction(
                device.trim(),
                `Schedule set: Start ${displayStart} → End ${displayEnd}`
            );
            });

            setTimeout(() => { statusMsg.style.display = 'none'; }, 3000);
        } else {
            statusMsg.style.background = '#fef2f2';
            statusMsg.style.color = '#dc2525';
            statusMsg.innerText = `❌ Error: ${data.error || 'Failed to save configuration'}`;
        }
    })
    .catch(err => {
        console.error(err);
        statusMsg.style.background = '#fef2f2';
        statusMsg.style.color = '#dc2525';
        statusMsg.innerText = '❌ Network error encountered while saving.';
    });
}

function toggleModalMode(mode, btn, event = null) {
    if (event) event.stopPropagation();
    const acuName = document.getElementById('modalAcuName').textContent;
    if (!acuName || acuName === '--') return;

    btn.classList.toggle('active');

    const powerBtn = document.getElementById('modalPowerToggle');
    const fanBtn   = document.getElementById('modalFanToggle');
    const coolBtn  = document.getElementById('modalCoolToggle');

    let fldOn   = powerBtn?.classList.contains('active') ? 1 : 0;
    let fldFan  = fanBtn?.classList.contains('active')   ? 1 : 0;
    let fldCool = coolBtn?.classList.contains('active')  ? 1 : 0;

    if (mode === 'power') {
        if (!fldOn) {
            fanBtn?.classList.remove('active');  if (fanBtn)  fanBtn.disabled  = true;
            coolBtn?.classList.remove('active'); if (coolBtn) coolBtn.disabled = true;
            fldFan = fldCool = 0;
        } else {
            if (fanBtn)  fanBtn.disabled  = false;
            if (coolBtn) coolBtn.disabled = !fanBtn?.classList.contains('active');
        }
    } else if (mode === 'fan') {
        if (!fldFan) {
            coolBtn?.classList.remove('active'); if (coolBtn) coolBtn.disabled = true;
            fldCool = 0;
        } else {
            if (coolBtn) coolBtn.disabled = false;
        }
    }

    // ✅ Update rect on power toggle
    if (mode === 'power') {
        const rect = document.querySelector(`rect.acu-unit[data-acu="${acuName}"]`);
        if (rect) {
            rect.classList.remove('status-on', 'status-off');
            rect.classList.add(fldOn === 1 ? 'status-on' : 'status-off');
        }
        const statusEl = document.getElementById('modalSystemStatus');
        if (statusEl) {
            statusEl.innerHTML  = fldOn ? '🟢 RUNNING' : '🔴 OFF';
            statusEl.className  = `value ${fldOn ? 'status-on' : 'status-off'}`;
        }
    }

    fetch('/TemperatureandHumidityMonitoring/SetAcuMode', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ Device: acuName, FldOn: fldOn, FldFan: fldFan, FldCool: fldCool })
    })
    .then(r => r.json())
    .then(data => {
        if (!data.success) { btn.classList.toggle('active'); return; }

        // ✅ Log the action
        if (mode === 'power') logDeviceAction(acuName, fldOn === 1 ? 'Power turned ON'  : 'Power turned OFF');
        if (mode === 'fan')   logDeviceAction(acuName, fldFan === 1 ? 'Fan turned ON'   : 'Fan turned OFF');
        if (mode === 'cool')  logDeviceAction(acuName, fldCool === 1 ? 'Cool turned ON' : 'Cool turned OFF');
    })
    .catch(() => btn.classList.toggle('active'));
}

// ========================================
// HELPERS
// ========================================
function getAcuRectState(latest, current, acuName = null) {
    if (!latest || latest.fldOn != 1) return 'power-off';

    // ✅ Match exactly to your unified 12 database field/input properties
    const t = (acuName && acuThresholds[acuName]) || {
        tempMin: 26, tempMax: 28,
        cmpr1Min: 0.5, cmpr1Max: 30,
        cmpr2Min: 0.5, cmpr2Max: 30,
        cmpr3Min: 0.5, cmpr3Max: 30,
        indoorFanMin: 0.5,   indoorFanMax: 10,
        outdoorFan1Min: 0.5, outdoorFan1Max: 10,
        outdoorFan2Min: 0.5, outdoorFan2Max: 10
    };

    if (current) {
        const last = arr => arr?.length ? parseFloat(arr.at(-1)) : 0;
        const temp = parseFloat(latest.fldTemperature) || 0;

        const c1 = last(current.compressor1), c2 = last(current.compressor2), c3 = last(current.compressor3);
        const f1 = last(current.indoorFan),   f2 = last(current.outdoorFan1), f3 = last(current.outdoorFan2);

        // ✅ Corrected properties prevent undefined bounds
        const outOfRange = temp < t.tempMin || temp > t.tempMax ||
                           c1 < t.cmpr1Min   || c1 > t.cmpr1Max   ||
                           c2 < t.cmpr2Min   || c2 > t.cmpr2Max   ||
                           c3 < t.cmpr3Min   || c3 > t.cmpr3Max   ||
                           f1 < t.indoorFanMin   || f1 > t.indoorFanMax   ||
                           f2 < t.outdoorFan1Min || f2 > t.outdoorFan1Max ||
                           f3 < t.outdoorFan2Min || f3 > t.outdoorFan2Max;

        if (outOfRange) return 'alert';
    }
    return 'fan-on';
}
function applyCurrentColor(elementId, value, keyMin, keyMax, t) {
    const el = document.getElementById(elementId);
    if (!el) return;
    
    value = parseFloat(value ?? 0);
    el.textContent = value.toFixed(1) + ' A';
    el.classList.remove('high', 'low');
    
    // ✅ Grab the real dynamic limits from the threshold configuration profile
    const minLimit = parseFloat(t[keyMin]) ?? 0.5;
    const maxLimit = parseFloat(t[keyMax]) ?? 30.0;
    
    // ✅ CRITICAL STIPULATION: Force 0.0 or out-of-bounds readings into the high/alert class
    if (value === 0.0 || value < minLimit || value > maxLimit) {
        el.classList.add('high');
    }
}
function updateCell(cell, value, keyMin, keyMax, t) {
    if (!cell) return;
    value = parseFloat(value ?? 0);
    cell.innerHTML = `${value.toFixed(1)}<span class="unit">A</span>`;
    cell.classList.remove('high', 'low');
    
    // ✅ Grab the real dynamic limits from the threshold configuration profile
    const minLimit = parseFloat(t[keyMin]) ?? 0.5;
    const maxLimit = parseFloat(t[keyMax]) ?? 30.0;
    
    // ✅ CRITICAL STIPULATION: If current value is exactly 0.0 OR falls outside 
    // the true database minimum/maximum range, add the 'high' class (triggers RED styling)
    if (value === 0.0 || value < minLimit || value > maxLimit) {
        cell.classList.add('high');
    }
}

function refreshStatusBarFromTable() {
    let onCount = 0;
    document.querySelectorAll('#acuPanel tbody tr').forEach(row => {
        if (row.querySelectorAll('.table-toggle')[0]?.classList.contains('active')) onCount++;
    });
    const total = document.querySelectorAll('#acuPanel tbody tr').length;
    document.querySelector('.status-item.acu-on') ?.textContent && (document.querySelector('.status-item.acu-on').textContent  = `❄️ ACU ON: ${onCount}`);
    document.querySelector('.status-item.acu-off')?.textContent && (document.querySelector('.status-item.acu-off').textContent = `🔴 ACU OFF: ${total - onCount}`);
}

function showTableToast(message, type) {
    document.querySelector('.table-toast')?.remove();
    const toast = Object.assign(document.createElement('div'), { className: `table-toast ${type}`, textContent: message });
    document.body.appendChild(toast);
    setTimeout(() => toast.classList.add('show'), 10);
    setTimeout(() => { toast.classList.remove('show'); setTimeout(() => toast.remove(), 300); }, 2000);
}
/**
 * Switches the ACU Table columns between real-time data and scheduling timestamps
 * @param {string} targetMode - Expected values: 'monitoring' or 'scheduling'
 */
function switchAcuTableMode(targetMode) {
    const table = document.getElementById("acuTable");
    if (!table) return;

    // Find all matching column cells across both the dynamic body rows and head rows
    const monitoringElements = table.querySelectorAll(".mode-monitoring");
    const schedulingElements = table.querySelectorAll(".mode-scheduling");

    if (targetMode === "scheduling") {
        // Update state tracking attribute on the table wrapper
        table.setAttribute("data-mode", "scheduling");
        
        // Hide monitoring numbers, display scheduling input/times
        monitoringElements.forEach(el => el.style.display = "none");
        schedulingElements.forEach(el => el.style.display = "table-cell");
    } else {
        // Fallback or default to monitoring mode
        table.setAttribute("data-mode", "monitoring");
        
        // Show monitoring numbers, hide scheduling columns
        monitoringElements.forEach(el => el.style.display = "table-cell");
        schedulingElements.forEach(el => el.style.display = "none");
    }
}


// ========================================
// MODAL OPEN / CLOSE
// ========================================
function updateModalAlertBanner(latest, current) {
    const banner = document.getElementById('modalAlertBanner');
    const list = document.getElementById('modalAlertList');
    if (!banner || !list) return;

    const acuName = document.getElementById('modalAcuName')?.textContent;
    
    // ✅ Re-mapped to unified component string bounds
    const t = acuThresholds[acuName] || {
        tempMin: 26, tempMax: 28,
        cmpr1Min: 0.5, cmpr1Max: 30,
        cmpr2Min: 0.5, cmpr2Max: 30,
        cmpr3Min: 0.5, cmpr3Max: 30,
        indoorFanMin: 0.5,   indoorFanMax: 10,
        outdoorFan1Min: 0.5, outdoorFan1Max: 10,
        outdoorFan2Min: 0.5, outdoorFan2Max: 10
    };

    const alerts = [];
    const last = arr => arr?.length ? parseFloat(arr.at(-1)) : 0;
    const temp = parseFloat(latest?.fldTemperature) || 0;

    if (temp < t.tempMin || temp > t.tempMax) {
        alerts.push(`🌡️ Temp: ${temp.toFixed(1)}°C (range ${t.tempMin}–${t.tempMax})`);
    }

    if (current) {
        // ✅ Corrected mapping arrays referencing matching bounds keys
        const checks = [
            { label: 'CMPR 1', val: last(current.compressor1), min: t.cmpr1Min,       max: t.cmpr1Max },
            { label: 'CMPR 2', val: last(current.compressor2), min: t.cmpr2Min,       max: t.cmpr2Max },
            { label: 'CMPR 3', val: last(current.compressor3), min: t.cmpr3Min,       max: t.cmpr3Max },
            { label: 'In Fan', val: last(current.indoorFan),   min: t.indoorFanMin,   max: t.indoorFanMax },
            { label: 'Out F1', val: last(current.outdoorFan1), min: t.outdoorFan1Min, max: t.outdoorFan1Max },
            { label: 'Out F2', val: last(current.outdoorFan2), min: t.outdoorFan2Min, max: t.outdoorFan2Max },
        ];

        checks.forEach(({ label, val, min, max }) => {
            if (val < min || val > max) {
                alerts.push(`⚡ ${label}: ${val.toFixed(2)}A (range ${min}–${max}A)`);
            }
        });
    }

    if (alerts.length > 0) {
        list.innerHTML = alerts.map(a => `<span class="alert-tag">${a}</span>`).join('');
        banner.style.display = 'block';
    } else {
        banner.style.display = 'none';
    }
}
function openAcuModal(acuName, temperature, fanStatus, type, humidity, fldOnStatus) {
    currentOpenModalAcu = acuName;
    document.getElementById('modalAcuName').textContent = acuName;
    document.getElementById('modalType').textContent    = type;
    document.getElementById('modalTemp').textContent    = temperature + '°C';
    document.getElementById('modalHum').textContent     = humidity + '%';
    document.getElementById('modalTitle').textContent   = acuName + ' Details';

    // 1. Instantly enforce the visual loading state placeholder text
    const logContainer = document.getElementById('historyLogsContainer');
    if (logContainer) {
        logContainer.innerHTML = '<div style="color:#64748b; padding:16px; text-align:center; font-size:0.75rem;">🔄 Loading log entries...</div>';
    }

    // ✅ Clean text node updates & completely hide settings status messaging alert element
    const settingsMsg = document.getElementById('settingsStatusMessage');
    if (settingsMsg) {
        settingsMsg.innerText = '';
        settingsMsg.style.display = 'none';
    }

    document.getElementById('acuModal').style.display = 'flex';

    // ✅ Reset to Overview tab on every open
    switchModalTab('overview', document.querySelector('.modal-tab-btn'));

    // Load charts safely
    loadModalCurrentCharts(acuName);
    loadModalTempHumCharts(acuName);

    // Load thresholds and history logs securely
    loadAcuThresholds(acuName);
    loadDeviceHistory(acuName);

    // Sync row selection in ACU table
    document.querySelectorAll('#acuPanel .devices-table tr').forEach(r => r.classList.remove('selected'));
    const row = document.querySelector(`#acuPanel tr[data-device="${acuName}"]`);
    if (row) {
        row.classList.add('selected');
        row.scrollIntoView({ behavior: 'smooth', block: 'center' });
    }

    // Fetch live relay state safely guarded against selector issues
    fetch(`/TemperatureandHumidityMonitoring/GetAcuLatestData?acuPrefixes=${encodeURIComponent(acuPrefixes.join(','))}`)
        .then(r => r.json())
        .then(latestData => {
            const latest = latestData[acuName];
            if (!latest) return;

            const isOn   = latest.fldOn   == 1;
            const isFan  = latest.fldFan  == 1;
            const isCool = latest.fldCool == 1;

            document.getElementById('modalPowerToggle')?.classList.toggle('active', isOn);

            const mFan  = document.getElementById('modalFanToggle');
            const mCool = document.getElementById('modalCoolToggle');
            if (mFan)  { mFan.classList.toggle('active', isFan);  mFan.disabled  = !isOn; }
            if (mCool) { mCool.classList.toggle('active', isCool); mCool.disabled = !isFan; }

            const statusEl = document.getElementById('modalSystemStatus');
            if (statusEl) {
                statusEl.innerHTML = isOn ? '🟢 RUNNING' : '🔴 OFF';
                statusEl.className = `value ${isOn ? 'status-on' : 'status-off'}`;
            }

            // FIXED: Using general class selector instead of tag-specific 'rect.acu-unit'
            const rect = document.querySelector(`.acu-unit[data-acu="${acuName}"]`);
            if (rect) {
                rect.classList.remove('status-on', 'status-off', 'fan-on', 'fan-off', 'power-off', 'alert');
                
                // Safety fallback object wrapper to prevent runtime errors
                const currentDataFallback = acuCurrentData && acuCurrentData[acuName] ? acuCurrentData[acuName] : {};
                const state = getAcuRectState(latest, currentDataFallback, acuName);
                rect.classList.add(state);
            }

            if (acuCurrentData && acuCurrentData[acuName]) {
                updateModalAlertBanner(latest, acuCurrentData[acuName]);
            }
        })
        .catch(err => console.error('Error fetching live relay state:', err));

    // ✅ Fetch Raspi IP — now populates the Settings tab input
    fetch(`/TemperatureandHumidityMonitoring/GetRaspiId?acuDevice=${encodeURIComponent(acuName)}`)
        .then(r => r.ok ? r.json() : Promise.reject())
        .then(data => {
            const input = document.getElementById('modalRaspiId');
            if (!input) return;
            const ip = data?.fldRaspiID ?? data?.fldRaspiId ?? null;
            if (ip) input.value = ip;
        })
        .catch(err => console.error('Raspi fetch failed:', err));
}


function closeAcuModal() {
    currentOpenModalAcu = null;
    document.getElementById('acuModal').style.display = 'none';
    [modalCompressorChart, modalFanChart, modalTempChart, modalHumChart].forEach(c => { c?.destroy(); });
    modalCompressorChart = modalFanChart = modalTempChart = modalHumChart = null;
    const selectedAcu = document.querySelector('#acuPanel tr.selected')?.getAttribute('data-device');
    if (selectedAcu) switchTab('acu', selectedAcu);
}
function switchModalTab(name, btn) {
    document.querySelectorAll('.modal-tab-btn').forEach(b => b.classList.remove('active'));
    if (btn) btn.classList.add('active');
    else document.querySelector(`#mtab-${name}`)?.classList.add('active');

    document.querySelectorAll('.modal-pane').forEach(p => {
        p.style.display = 'none';
        p.classList.remove('active');
    });
    const pane = document.getElementById(`mpane-${name}`);
    if (pane) { pane.style.display = 'block'; pane.classList.add('active'); }

    // ✅ Auto-load history when switching to history tab
    if (name === 'history') {
        const acuName = document.getElementById('modalAcuName')?.textContent;
        if (acuName && acuName !== '--') {
            loadDeviceHistory(acuName);
        }
    }
}

function loadAcuThresholds(acuName) {
    return fetch(`/TemperatureandHumidityMonitoring/GetAcuThresholds?acuDevice=${encodeURIComponent(acuName)}`)
        .then(r => r.json())
        .then(t => {
            // ✅ CONVERT CONTROLLER DATA KEYS TO CLEAN UI VALIDATION KEYS
            // This ensures acuThresholds[acuName] is perfectly dynamic and matches your validation logic!
            acuThresholds[acuName] = {
                tempMin: t.fldTempMin ?? t.tempMin ?? 26,
                tempMax: t.fldTempMax ?? t.tempMax ?? 28,
                humMin:  t.fldHumMin  ?? t.humMin  ?? 40,
                humMax:  t.fldHumMax  ?? t.humMax  ?? 80,
                
                cmpr1Min: t.fldCmpr1Min ?? t.cmpr1Min ?? 0.5,
                cmpr1Max: t.fldCmpr1Max ?? t.cmpr1Max ?? 30,
                cmpr2Min: t.fldCmpr2Min ?? t.cmpr2Min ?? 0.5,
                cmpr2Max: t.fldCmpr2Max ?? t.cmpr2Max ?? 30,
                cmpr3Min: t.fldCmpr3Min ?? t.cmpr3Min ?? 0.5,
                cmpr3Max: t.fldCmpr3Max ?? t.cmpr3Max ?? 30,
                
                indoorFanMin:   t.fldIndoorFanMin   ?? t.indoorFanMin   ?? 0.5,
                indoorFanMax:   t.fldIndoorFanMax   ?? t.indoorFanMax   ?? 10,
                outdoorFan1Min: t.fldOutdoorFan1Min ?? t.outdoorFan1Min ?? 0.5,
                outdoorFan1Max: t.fldOutdoorFan1Max ?? t.outdoorFan1Max ?? 10,
                outdoorFan2Min: t.fldOutdoorFan2Min ?? t.outdoorFan2Min ?? 0.5,
                outdoorFan2Max: t.fldOutdoorFan2Max ?? t.outdoorFan2Max ?? 10
            };

            // Helper function to set the HTML input element values safely
            const set = (id, val) => { 
                const el = document.getElementById(id); 
                if (el) el.value = val ?? ''; 
            };
            
            const cached = acuThresholds[acuName];
            
            // Populating HTML modal settings inputs using your cleaned cache
            set('settingTempMin', cached.tempMin);
            set('settingTempMax', cached.tempMax);
            set('settingHumMin',  cached.humMin);
            set('settingHumMax',  cached.humMax);
            
            set('settingCmpr1Min', cached.cmpr1Min);
            set('settingCmpr1Max', cached.cmpr1Max);
            set('settingCmpr2Min', cached.cmpr2Min);
            set('settingCmpr2Max', cached.cmpr2Max);
            set('settingCmpr3Min', cached.cmpr3Min);
            set('settingCmpr3Max', cached.cmpr3Max);
            
            set('settingIndoorFanMin',   cached.indoorFanMin);
            set('settingIndoorFanMax',   cached.indoorFanMax);
            set('settingOutdoorFan1Min', cached.outdoorFan1Min);
            set('settingOutdoorFan1Max', cached.outdoorFan1Max);
            set('settingOutdoorFan2Min', cached.outdoorFan2Min);
            set('settingOutdoorFan2Max', cached.outdoorFan2Max);
            
            return t;
        })
        .catch(err => console.error('Threshold load error:', err));
}

// ── SAVE SETTINGS ──
function saveAcuSettings() {
    if (!currentOpenModalAcu) {
        alert("No device selected.");
        return;
    }

    const payload = {
        acuDevice: currentOpenModalAcu,
        tempMin: parseFloat(document.getElementById('settingTempMin').value) || 0,
        tempMax: parseFloat(document.getElementById('settingTempMax').value) || 0,
        humMin:  parseFloat(document.getElementById('settingHumMin').value) || 0,
        humMax:  parseFloat(document.getElementById('settingHumMax').value) || 0,

        cmpr1Min: parseFloat(document.getElementById('settingCmpr1Min').value) || 0,
        cmpr1Max: parseFloat(document.getElementById('settingCmpr1Max').value) || 0,
        cmpr2Min: parseFloat(document.getElementById('settingCmpr2Min').value) || 0,
        cmpr2Max: parseFloat(document.getElementById('settingCmpr2Max').value) || 0,
        cmpr3Min: parseFloat(document.getElementById('settingCmpr3Min').value) || 0,
        cmpr3Max: parseFloat(document.getElementById('settingCmpr3Max').value) || 0,

        indoorFanMin:   parseFloat(document.getElementById('settingIndoorFanMin').value) || 0,
        indoorFanMax:   parseFloat(document.getElementById('settingIndoorFanMax').value) || 0,
        outdoorFan1Min: parseFloat(document.getElementById('settingOutdoorFan1Min').value) || 0,
        outdoorFan1Max: parseFloat(document.getElementById('settingOutdoorFan1Max').value) || 0,
        outdoorFan2Min: parseFloat(document.getElementById('settingOutdoorFan2Min').value) || 0,
        outdoorFan2Max: parseFloat(document.getElementById('settingOutdoorFan2Max').value) || 0
    };

    const statusMsg = document.getElementById('settingsStatusMessage');
    if (statusMsg) {
        statusMsg.style.color = '#3b82f6';
        statusMsg.style.display = 'block';
        statusMsg.innerText = "Saving settings...";
    }

    // 🌟 FIXED THE PATH ROUTING PREFIX HERE 🌟
    fetch('/TemperatureandHumidityMonitoring/SaveAcuThresholds', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    })
    .then(res => {
        if (!res.ok) {
            throw new Error(`HTTP error! Status: ${res.status}`);
        }
        return res.json();
    })
    .then(data => { 
        if (data.success) {
            if (statusMsg) {
                statusMsg.style.color = '#10b981';
                statusMsg.innerText = "Settings saved successfully!";
            }
            acuThresholds[currentOpenModalAcu] = payload;
        } else {
            if (statusMsg) {
                statusMsg.style.color = '#ef4444';
                statusMsg.innerText = "Error: " + data.error;
            }
        }
    })
    .catch(err => {
        console.error('Save thresholds context failure:', err);
        if (statusMsg) {
            statusMsg.style.color = '#ef4444';
            statusMsg.innerText = "Failed to communicate with server.";
        }
    });
}

// ── ACTIVITY LOGGER ──
function logDeviceAction(device, message) {
    fetch('/TemperatureandHumidityMonitoring/LogDeviceMessage', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ Device: device, Message: message })
    }).catch(err => console.error('Log error:', err));
    // Fire and forget — no .then() needed, don't block the UI
}
function loadDeviceHistory(device) {
    if (!device) return;
    
    const container = document.getElementById('modalHistoryList');
    const countBadge = document.getElementById('historyCount');
    if (!container) return;

    // Show loading state
    container.innerHTML = '<div style="color:#64748b; padding:16px; text-align:center; font-size:0.75rem;">🔄 Loading entries...</div>';
    if (countBadge) countBadge.textContent = '...';

    const url = `/TemperatureandHumidityMonitoring/GetDeviceHistory?device=${encodeURIComponent(device)}`;

    fetch(url)
        .then(res => {
            if (!res.ok) throw new Error(`HTTP ${res.status}`);
            return res.json();
        })
        .then(data => {
            // ✅ Delegate to renderHistory for consistent styling
            renderHistory(data);
        })
        .catch(err => {
            console.error('History load error:', err);
            container.innerHTML = '<div style="color:#dc2626; padding:16px; text-align:center; font-size:0.7rem;">❌ Failed to load history.</div>';
            if (countBadge) countBadge.textContent = 'Error';
        });
}

function renderHistory(data) {
    const container = document.getElementById("modalHistoryList");
    const countBadge = document.getElementById("historyCount");

    if (!container) return;

    // Update count badge
    if (countBadge) {
        countBadge.textContent = `${data?.length || 0} entries`;
    }

    // Empty state
    if (!data || data.length === 0) {
        container.innerHTML = '<div style="color:#64748b; padding:16px; text-align:center; font-size:0.7rem;">No activity recorded for this device.</div>';
        return;
    }

    // Render each item with type-based styling
    container.innerHTML = data.map(item => {
        // ✅ Read fldType with fallbacks
        const rawType = item.fldType || item.type || "Log";
        const type = rawType.toString().trim().toLowerCase();
        
        const isAlert = type === 'alert';
        const isLog = type === 'log';

        // 🎨 STYLING: Alert = Red, Log = Blue
        const bgColor       = isAlert ? '#fef2f2' : '#eff6ff';
        const leftBorder    = isAlert ? 'border-left: 3px solid #ef4444;' : 'border-left: 3px solid #3b82f6;';
        const dotColor      = isAlert ? '#ef4444' : '#3b82f6';
        const textColor     = isAlert ? '#991b1b' : '#1e40af';
        const fontWeight    = isAlert ? '600' : '500';
        
        // Message and timestamp
        const message = item.fldMessage || item.message || "No message";
        const rawDate = item.fldCreatedAt || item.createdAt || "";
        const displayDate = rawDate.toString().replace('T', ' ').substring(0, 19);

        return `
            <div style="
                display: flex; 
                justify-content: space-between; 
                align-items: center; 
                padding: 10px 14px; 
                font-size: 0.75rem; 
                border-bottom: 1px solid #e2e8f0; 
                background: ${bgColor}; 
                ${leftBorder}
                transition: background 0.2s ease;">
                
                <div style="display: flex; align-items: center; gap: 10px; flex: 1; padding-right: 12px; min-width: 0;">
                    <span style="
                        height: 8px; 
                        width: 8px; 
                        background-color: ${dotColor}; 
                        border-radius: 50%; 
                        display: inline-block; 
                        flex-shrink: 0;"></span>
                    <span style="
                        color: ${textColor}; 
                        font-weight: ${fontWeight}; 
                        line-height: 1.4; 
                        word-break: break-word;">
                        ${message}
                    </span>
                </div>
                
                <span style="
                    color: #64748b; 
                    font-family: 'SF Mono', monospace; 
                    font-size: 0.65rem; 
                    white-space: nowrap; 
                    flex-shrink: 0;">
                    ${displayDate}
                </span>
            </div>
        `;
    }).join('');
}

function clearHistoryFilter() {
    const from = document.getElementById('historyFrom');
    const to   = document.getElementById('historyTo');
    if (from) from.value = '';
    if (to)   to.value   = '';
    loadDeviceHistory(document.getElementById('modalAcuName').textContent);
}function renderHistory(data) {
    const container  = document.getElementById('modalHistoryList');
    const countBadge = document.getElementById('historyCount');

    if (!container) return;
    if (countBadge) countBadge.textContent = `${data?.length || 0} entries`;

    if (!data || data.length === 0) {
        container.innerHTML = '<div style="color:#64748b; padding:16px; text-align:center; font-size:0.7rem;">No activity recorded.</div>';
        return;
    }

    container.innerHTML = data.map(item => {
        const type    = (item.fldType || item.type || '').toString().trim().toLowerCase();
        const isAlert = type === 'alert';
        const isGood  = type === 'good';
        // Log or anything else = blue

        const bg         = isAlert ? '#fef2f2' : isGood ? '#f0fdf4' : '#eff6ff';
        const leftBorder = isAlert ? '3px solid #ef4444' : isGood ? '3px solid #22c55e' : '3px solid #3b82f6';
        const dotColor   = isAlert ? '#ef4444' : isGood ? '#22c55e' : '#3b82f6';
        const textColor  = isAlert ? '#b91c1c' : isGood ? '#15803d' : '#1d4ed8';
        const fontWeight = isAlert ? '600'     : isGood ? '600'     : '500';

        const message     = item.fldMessage || item.message || 'No message';
        const displayDate = (item.fldCreatedAt || item.createdAt || '').toString().replace('T', ' ').substring(0, 19);

        return `
            <div style="display:flex; justify-content:space-between; align-items:center;
                        padding:8px 14px; border-bottom:1px solid #f1f5f9;
                        background:${bg}; border-left:${leftBorder};">
                <div style="display:flex; align-items:center; gap:10px; flex:1; min-width:0; padding-right:12px;">
                    <span style="width:7px; height:7px; border-radius:50%;
                                 background:${dotColor}; flex-shrink:0; display:inline-block;"></span>
                    <span style="color:${textColor}; font-weight:${fontWeight};
                                 font-size:0.7rem; line-height:1.4; word-break:break-word;">
                        ${message}
                    </span>
                </div>
                <span style="color:#94a3b8; font-family:monospace; font-size:0.6rem;
                             white-space:nowrap; flex-shrink:0;">
                    ${displayDate}
                </span>
            </div>
        `;
    }).join('');
}

// ========================================
// INIT
// ========================================
document.addEventListener('DOMContentLoaded', () => {
    setInterval(updateDevicesLiveData,    3000);
    setInterval(updateAcuLiveData,        3000);
    setInterval(refreshActiveTrendCharts, 15000);
    updateDevicesLiveData();
    updateAcuLiveData();
});