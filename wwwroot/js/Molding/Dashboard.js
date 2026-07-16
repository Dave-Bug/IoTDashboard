

// ── Track last known fldId per machine ──
const lastKnownIds = {};

// ── Temperature standards per machine ──
const tempStandards = {};

// ── Safe key (spaces → underscore) ──
function key(machineId) {
    return machineId.replace(/\s+/g, '_');
}

// ── Flash a value element when updated ──
function flash(el) {
    if (!el) return;
    el.classList.remove('updated');
    void el.offsetWidth;
    el.classList.add('updated');
}

// ── Pulse the live dot on a card ──
function pulseDot(machineId) {
    const k = key(machineId);
    const dot = document.getElementById(`dot_${k}`);
    const lbl = document.getElementById(`liveLabel_${k}`);
    if (!dot) return;
    dot.classList.add('active');
    if (lbl) {
        lbl.textContent = 'Updated!';
        setTimeout(() => { lbl.textContent = 'Live'; }, 2000);
    }
}

// ── Format a raw string value ──
function fmt(val) {
    const n = parseFloat(val);
    return isNaN(n) ? (val ?? '--') : n.toFixed(2);
}

// ── Fetch temperature standards ──
async function fetchTempStandards(machineId) {
    try {
        const res = await fetch(`/Molding/GetTempStandards?machineId=${encodeURIComponent(machineId)}`);
        const data = await res.json();
        tempStandards[machineId] = data;
    } catch (err) {
        console.error(`Temp standards error for ${machineId}:`, err);
    }
}

// ── Update Fill Mean/Max status ──
// MONITOR: Fill Mean and Fill Max against the baseline (Fill Mean value)
// If Fill Mean or Fill Max deviates ±10% from the baseline Fill Mean → CRITICAL
function updateFillStatus(machineId, fillMean, fillMax, fillMin) {
    const k = key(machineId);

    // Baseline = Fill Mean
    const baseline = parseFloat(fillMean);

    if (isNaN(baseline) || baseline === 0)
        return;

    const lower = baseline * 0.9;
    const upper = baseline * 1.1;

    const minVal = parseFloat(fillMin);
    const maxVal = parseFloat(fillMax);

    // ── Fill Min Monitoring ──
    const minBox = document.getElementById(`box_fillmin_${k}`);
    const minStatus = document.getElementById(`status_fillmin_${k}`);

    if (minBox && minStatus) {

        minBox.classList.remove(
            'status-ok',
            'status-warn',
            'status-critical'
        );

        if (minVal < lower || minVal > upper) {

            minBox.classList.add('status-critical');

            minStatus.innerHTML =
                '<i class="bi bi-exclamation-circle-fill" title="Fill Min out of tolerance"></i>';

        } else {

            minBox.classList.add('status-ok');

            minStatus.innerHTML =
                '<i class="bi bi-check-circle-fill" title="Fill Min within tolerance"></i>';
        }
    }

    // ── Fill Max Monitoring ──
    const maxBox = document.getElementById(`box_fillmax_${k}`);
    const maxStatus = document.getElementById(`status_fillmax_${k}`);

    if (maxBox && maxStatus) {

        maxBox.classList.remove(
            'status-ok',
            'status-warn',
            'status-critical'
        );

        if (maxVal < lower || maxVal > upper) {

            maxBox.classList.add('status-critical');

            maxStatus.innerHTML =
                '<i class="bi bi-exclamation-circle-fill" title="Fill Max out of tolerance"></i>';

        } else {

            maxBox.classList.add('status-ok');

            maxStatus.innerHTML =
                '<i class="bi bi-check-circle-fill" title="Fill Max within tolerance"></i>';
        }
    }
}

// ── Update temperature zone status ──
function updateTempStatus(machineId, zone, value) {
    const k = key(machineId);
    const cellId = `temp_${zone}_${k}`;
    const cell = document.getElementById(cellId);
    const valEl = document.getElementById(`${zone}_${k}`);

    if (!cell || !valEl) return;

    const standards = tempStandards[machineId];
    // Capitalize first letter for standard lookup (feed → Feed)
    const standardVal = standards ? standards[zone] : null;

    valEl.textContent = value;

    // Remove old status classes
    cell.classList.remove('temp-ok', 'temp-warn', 'temp-critical');

    if (!standardVal) {
        // No standard set, neutral
        return;
    }

    const standard = parseFloat(standardVal);
    const actual = parseFloat(value);

    if (isNaN(standard) || isNaN(actual)) return;

    const okLower = standard * 0.95;
const okUpper = standard * 1.05;

const warnLower = standard * 0.90;
const warnUpper = standard * 1.10;

if (actual >= okLower && actual <= okUpper) {

    cell.classList.add('temp-ok');

}
else if (actual >= warnLower && actual <= warnUpper) {

    cell.classList.add('temp-warn');

}
else {

    cell.classList.add('temp-critical');

}
}

// ── Load summary for one machine and update its card ──
async function loadMachineSummary(machineId) {
    try {
        const res = await fetch('/Molding/GetMachineSummary', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: `machineId=${encodeURIComponent(machineId)}`
        });
        const d = await res.json();
        const k = key(machineId);

        // Update basic metrics
        const fields = [
            { id: `shots_${k}`, val: d.shots, isText: false },
            { id: `fillmin_${k}`, val: d.fillmin, isText: false },
            { id: `ng_${k}`, val: d.ngPercent, isText: true },
            { id: `ok_${k}`, val: d.okPercent, isText: true },
            { id: `mold_${k}`, val: d.mold, isText: true },
            { id: `fillMean_${k}`, val: d.fillMean, isText: true },
            { id: `fillmax_${k}`, val: d.fillmax, isText: true },
        ];

        fields.forEach(({ id, val, isText }) => {
            const el = document.getElementById(id);
            if (!el) return;
            el.textContent = isText ? (val ?? '--') : fmt(val);
            flash(el);
        });

        // Update temperatures
        const zones = ['feed', 'front', 'nozzle', 'middle', 'rear1', 'rear2'];
        zones.forEach(zone => {
            const val = d[zone];
            if (val !== undefined && val !== null) {
                updateTempStatus(machineId, zone, val);
            }
        });

        // Update monitored metrics status
        // Pass fillMean, fillMax, fillMin for monitoring
        if (d.fillMean && d.fillmax && d.fillmin) {
            updateFillStatus(machineId, d.fillMean, d.fillmax, d.fillmin);
        }

        pulseDot(machineId);

    } catch (err) {
        console.error(`Summary error for ${machineId}:`, err);
    }
}

// ── Poll all machines every 2s ──
async function checkAllMachines() {
    try {
        const res = await fetch('/Molding/GetAllMachinesLatestId', {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' }
        });
        const results = await res.json();

        for (const { machineId, latestId } of results) {
            if (latestId !== lastKnownIds[machineId]) {
                lastKnownIds[machineId] = latestId;
                await loadMachineSummary(machineId);
            }
        }
    } catch (err) {
        console.error('Poll error:', err);
    }

    setTimeout(checkAllMachines, 2000);
}
document.addEventListener('DOMContentLoaded', async () => {
    console.log('MACHINES:', MACHINES);  // ← is it populated?
    
    await Promise.all(MACHINES.map(machine => fetchTempStandards(machine)));
    
    console.log('tempStandards:', tempStandards);  // ← did standards load?
    
    checkAllMachines();
});

// ── Action handlers ──
function showTrend(machineId) {
    window.location.href = `/Molding/Trend?machineId=${encodeURIComponent(machineId)}`;
}

function showMoldData(machineId) {
    window.location.href = `/MoldData?machineId=${encodeURIComponent(machineId)}`;
}

function showDiscrepancy(machineId) {
    window.location.href = `/Molding/Discrepancy?machineId=${encodeURIComponent(machineId)}`;
}