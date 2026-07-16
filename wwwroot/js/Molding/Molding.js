 // ── Parameter definitions ──
    const PARAMS = [
        { id: 1,  name: 'Shots',           unit: ''    },
        { id: 2,  name: 'Fill Time',       unit: 's'   },
        { id: 3,  name: 'INJ. lap TM POS', unit: ''    },
        { id: 4,  name: 'Inject Ready',    unit: 'mm'  },
        { id: 5,  name: 'V-P CHGOVER',     unit: 'mm'  },
        { id: 6,  name: 'SRW Most FWD',    unit: 'mm'  },
        { id: 7,  name: 'INJ. End POS',    unit: 'mm'  },
        { id: 8,  name: 'V-Ps CHG P',      unit: 'MPa' },
        { id: 9,  name: 'SRW Most FWD P',  unit: 'MPa' },
        { id: 10, name: 'INJ. Peak P',     unit: 'MPa' },
        { id: 11, name: 'INJ. Lap P POS',  unit: 'MPa' },
        { id: 12, name: 'Section AVG P',   unit: 'MPa' },
        { id: 13, name: 'INJ. Start P',    unit: 'MPa' },
        { id: 14, name: 'INJ. Stroke',     unit: 'mm'  },
        { id: 15, name: 'INJ. P Lap POS',  unit: 'mm'  },
        { id: 16, name: 'PLAST TM',        unit: 's'   },
        { id: 17, name: 'MTG Ready',       unit: 'mm'  },
        { id: 18, name: 'SRW ROT Count',   unit: ''    },
        { id: 19, name: 'AVG MTG TRQ',     unit: '%'   },
        { id: 20, name: 'MTG DEC V ST',    unit: 'mm'  },
        { id: 21, name: 'MTG Stop',        unit: 'mm'  },
        { id: 22, name: 'PRE-PACK DSTNC',  unit: 'mm'  },
        { id: 23, name: 'PRE-PACK Angle',  unit: '°'   },
        { id: 24, name: 'Cycle TM',        unit: 's'   },
        { id: 25, name: 'Nozzle',          unit: '°C'  },
        { id: 26, name: 'Front',           unit: '°C'  },
        { id: 27, name: 'Middle',          unit: '°C'  },
        { id: 28, name: 'Rear 1',          unit: '°C'  },
        { id: 29, name: 'Rear 2',          unit: '°C'  },
        { id: 30, name: 'Feed',            unit: '°C'  },
    ];

    const charts = {};
    let lastKnownId = null; // ← tracks the last fldId we loaded

    // ── Build cards once ──
    function renderParamCards() {
        const grid = document.getElementById('paramsGrid');
        grid.innerHTML = '';
        PARAMS.forEach(p => {
            const card = document.createElement('div');
            card.className = 'monitor-card';
            card.innerHTML = `
                <div class="data-container">
                    <h5>${p.name}</h5>
                    <div class="main-value" id="val_${p.id}">--</div>
                    <div class="extra-values">
                        <div class="ucl-value">UCL: <span id="ucl_${p.id}">--</span> <span class="unit">${p.unit}</span></div>
                        <div class="avg-value">Avg: <span id="avg_${p.id}">--</span> <span class="unit">${p.unit}</span></div>
                        <div class="lcl-value">LCL: <span id="lcl_${p.id}">--</span> <span class="unit">${p.unit}</span></div>
                    </div>
                </div>
                <div class="chart-wrapper">
                    <canvas id="chart_${p.id}"></canvas>
                </div>`;
            grid.appendChild(card);
        });
    }

    // ── Clock ──
    function updateClock() {
        document.getElementById('currentTime').textContent =
            new Date().toLocaleTimeString('en-US', { hour12: false });
    }

    // ── Render Chart ──
    function renderChart(id, values, ucl, lcl) {
        const canvasId = `chart_${id}`;
        const ctx = document.getElementById(canvasId);
        if (!ctx) return;
        if (charts[canvasId]) charts[canvasId].destroy();

        const range = (ucl - lcl) || 1;

        charts[canvasId] = new Chart(ctx, {
            type: 'line',
            data: {
                labels: values.map((_, i) => i + 1),
                datasets: [
                    {
                        data: values,
                        borderColor: '#1253a3',
                        borderWidth: 1.5,
                        pointRadius: 0,
                        pointHoverRadius: 3,
                        fill: false,
                        tension: 0.3
                    },
                    {
                        data: Array(values.length).fill(ucl),
                        borderColor: '#cf222e',
                        borderWidth: 1,
                        borderDash: [3, 3],
                        pointRadius: 0,
                        fill: false
                    },
                    {
                        data: Array(values.length).fill(lcl),
                        borderColor: '#1a7f37',
                        borderWidth: 1,
                        borderDash: [3, 3],
                        pointRadius: 0,
                        fill: false
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                animation: { duration: 400, easing: 'easeOutQuart' },
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: '#ffffff',
                        titleColor: '#1f2328',
                        bodyColor: '#57606a',
                        borderColor: '#d0d7de',
                        borderWidth: 1,
                        padding: 8,
                        displayColors: false,
                        callbacks: {
                            title: () => '',
                            label: (c) => `Value: ${c.parsed.y.toFixed(2)}`
                        }
                    }
                },
                scales: {
                    x: { display: false },
                    y: {
                        display: false,
                        min: lcl - range * 0.05,
                        max: ucl + range * 0.05
                    }
                }
            }
        });
    }

    // ── Flash a value element blue briefly when updated ──
    function flashUpdate(id) {
        const el = document.getElementById(`val_${id}`);
        if (!el) return;
        el.classList.add('updated');
        setTimeout(() => el.classList.remove('updated'), 1500);
    }

    // ── Set live dot state ──
    function setLiveState(isNew) {
        const dot   = document.getElementById('liveDot');
        const label = document.getElementById('liveLabel');
        if (isNew) {
            dot.classList.add('active');
            label.textContent = 'New data';
            setTimeout(() => {
                dot.classList.remove('active');
                label.textContent = 'Watching...';
            }, 2000);
        }
    }

    // ── Full data load — only called when new ID detected ──
    async function loadData() {
        const body    = `machineId=${encodeURIComponent(machineId)}`;
        const headers = { 'Content-Type': 'application/x-www-form-urlencoded' };

        const [paramRes, latestRes, limitRes] = await Promise.all([
            fetch('/Molding/GetMoldingParameterData', { method: 'POST', headers, body }),
            fetch('/Molding/GetLatestMoldingData',    { method: 'POST', headers, body }),
            fetch('/Molding/GetMoldingControlLimit',  { method: 'POST', headers, body })
        ]);

        const paramData  = await paramRes.json();
        const latestData = await latestRes.json();
        const limitData  = await limitRes.json();

        PARAMS.forEach((p, i) => {
            // ── Latest value ──
            const rawVal   = latestData[i]?.[0] ?? '--';
            const numVal   = parseFloat(rawVal);
            const valEl    = document.getElementById(`val_${p.id}`);
            if (valEl) {
                valEl.textContent = isNaN(numVal)
                    ? '--'
                    : (p.unit === '' ? Math.round(numVal).toString() : numVal.toFixed(2));
                flashUpdate(p.id);
            }

            // ── UCL / AVG / LCL ── (controller returns [LCL, UCL, AVG])
            const lcl = parseFloat(limitData[i]?.[0]);
            const ucl = parseFloat(limitData[i]?.[1]);
            const avg = parseFloat(limitData[i]?.[2]);

            const uclEl = document.getElementById(`ucl_${p.id}`);
            const avgEl = document.getElementById(`avg_${p.id}`);
            const lclEl = document.getElementById(`lcl_${p.id}`);

            if (uclEl) uclEl.textContent = isNaN(ucl) ? '--' : ucl.toFixed(2);
            if (avgEl) avgEl.textContent = isNaN(avg) ? '--' : avg.toFixed(2);
            if (lclEl) lclEl.textContent = isNaN(lcl) ? '--' : lcl.toFixed(2);

            // ── Chart ──
            const history = (paramData[i] ?? []).map(v => parseFloat(v) || 0);
            if (history.length > 0) {
                renderChart(
                    p.id,
                    history,
                    isNaN(ucl) ? Math.max(...history) : ucl,
                    isNaN(lcl) ? Math.min(...history) : lcl
                );
            }
        });

        // ── Update header meta ──
        await updateHeader();

        // ── Mark last updated time ──
        document.getElementById('lastUpdated').textContent =
            new Date().toLocaleTimeString('en-US', { hour12: false });
    }

    // ── Update header bar (date / time / lot / mold) ──
    async function updateHeader() {
        try {
            const res = await fetch('/Molding/GetLatestRecordMeta', {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: `machineId=${encodeURIComponent(machineId)}`
            });
            if (!res.ok) return;
            const meta = await res.json();
            document.getElementById('latestDate').textContent     = meta.date         ?? '--';
            document.getElementById('latestTime').textContent     = meta.time         ?? '--';
            document.getElementById('latestLot').textContent      = meta.lot          ?? '--';
            document.getElementById('latestMoldCode').textContent = meta.moldCode     ?? '--';
            document.getElementById('moldDataName').textContent   = 'Mold: ' + (meta.moldDataName ?? '--');
        } catch { /* non-critical */ }
    }

    // ── Lightweight poll — only checks the latest fldId ──
    async function checkForNewData() {
        try {
            const res = await fetch('/Molding/GetLatestId', {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: `machineId=${encodeURIComponent(machineId)}`
            });

            const { latestId } = await res.json();

            if (latestId !== lastKnownId) {
                // ✅ New record detected — run the full data load
                lastKnownId = latestId;
                setLiveState(true);
                await loadData();
            }
        } catch (err) {
            console.error('Poll error:', err);
        }

        // Schedule next check 2 seconds after this one finishes
        setTimeout(checkForNewData, 2000);
    }

    // ── Init ──
    renderParamCards();
    updateClock();
    setInterval(updateClock, 1000);
    checkForNewData(); // starts the smart polling loop