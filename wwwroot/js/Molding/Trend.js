

    // ── Month tracking (0 = current month, -1 = last month, etc.) ──
    let monthOffset = 0;
    let lineChart = null;
    let barChart  = null;

    // ── Get year/month from offset ──
    function getYearMonth(offset) {
        const now = new Date();
        const d   = new Date(now.getFullYear(), now.getMonth() + offset, 1);
        return { year: d.getFullYear(), month: d.getMonth() + 1 };
    }

    function getMonthName(year, month) {
        return new Date(year, month - 1, 1)
            .toLocaleString('default', { month: 'long', year: 'numeric' });
    }

    // ── Disable next button if already on current month ──
    function updateNavButtons() {
        document.getElementById('nextMonthBtn').disabled = monthOffset >= 0;
    }

    function changeMonth(dir) {
        monthOffset += dir;
        if (monthOffset > 0) monthOffset = 0;
        updateNavButtons();
        loadCharts();
    }

    // ── Load both charts ──
    async function loadCharts() {
        const { year, month } = getYearMonth(monthOffset);
        document.getElementById('monthLabel').textContent = getMonthName(year, month);

        const params = `year=${year}&month=${month}`
            + (machineId ? `&machineId=${encodeURIComponent(machineId)}` : '');

        try {
           const [lineRes, barRes] = await Promise.all([
    fetch(`/Trend/GetMonthlyCumulativeShots?${params}`).then(r => r.json()),
    fetch(`/Trend/GetDailyShots?${params}`).then(r => r.json())
]);

            renderLineChart(lineRes, year, month);
            renderBarChart(barRes, year, month);
            updateSummary(barRes.dailyShots);

        } catch (err) {
            console.error('Chart load error:', err);
        }
    }

    // ── Summary cards ──
    function updateSummary(dailyShots) {
        const total      = dailyShots.reduce((a, b) => a + b, 0);
        const active     = dailyShots.filter(v => v > 0);
        const avg        = active.length > 0 ? Math.round(total / active.length) : 0;
        const best       = active.length > 0 ? Math.max(...active) : 0;

        document.getElementById('totalShots').textContent  = total.toLocaleString();
        document.getElementById('dailyAvg').textContent    = avg.toLocaleString();
        document.getElementById('bestDay').textContent     = best.toLocaleString();
        document.getElementById('daysActive').textContent  = active.length;
    }

    // ── Line Chart ──
    function renderLineChart(res, year, month) {
        const ctx = document.getElementById('moldingLineChart').getContext('2d');
        if (lineChart) lineChart.destroy();

        lineChart = new Chart(ctx, {
            type: 'line',
            data: {
                labels: res.labels,
                datasets: [{
                    label: machineId ? `${machineId} — Cumulative Shots` : 'All Machines — Cumulative Shots',
                    data: res.cumulativeShots,
                    borderColor: '#1253a3',
                    backgroundColor: 'rgba(18, 83, 163, 0.08)',
                    fill: true,
                    tension: 0.3,
                    pointRadius: 3,
                    pointBackgroundColor: '#1253a3',
                    pointBorderColor: '#fff',
                    pointBorderWidth: 2,
                    pointHoverRadius: 5
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                animation: false,
                plugins: {
                    legend: { display: true, position: 'top' },
                    title: {
                        display: true,
                        text: `Monthly Cumulative Shots — ${getMonthName(year, month)}`,
                        font: { size: 14, weight: 'bold' },
                        color: '#1f2328'
                    },
                    tooltip: {
                        mode: 'index',
                        intersect: false,
                        callbacks: {
                            label: c => `Cumulative: ${c.parsed.y.toLocaleString()} shots`
                        }
                    }
                },
                scales: {
                    x: {
                        grid: { display: false },
                        title: { display: true, text: 'Date (MM-DD)', font: { size: 12 } }
                    },
                    y: {
                        grid: { color: 'rgba(0,0,0,0.05)' },
                        title: { display: true, text: 'Cumulative Shots', font: { size: 12 } },
                        beginAtZero: true,
                        ticks: { callback: v => v.toLocaleString() }
                    }
                }
            }
        });
    }

    // ── Bar Chart ──
    function renderBarChart(res, year, month) {
        const ctx = document.getElementById('moldingBarChart').getContext('2d');
        if (barChart) barChart.destroy();

        // Color bars: empty days grey, production days blue gradient
        const colors = res.dailyShots.map((v, i) => {
            if (v === 0) return 'rgba(200,200,200,0.4)';
            const intensity = 0.4 + (i / res.dailyShots.length) * 0.6;
            return `rgba(18, 83, 163, ${intensity})`;
        });

        barChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: res.labels,
                datasets: [{
                    label: machineId ? `${machineId} — Daily Output` : 'All Machines — Daily Output',
                    data: res.dailyShots,
                    backgroundColor: colors,
                    borderColor: '#1253a3',
                    borderWidth: 1,
                    borderRadius: 3
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                animation: false,
                plugins: {
                    legend: { display: true, position: 'top' },
                    title: {
                        display: true,
                        text: `Daily Production Output — ${getMonthName(year, month)}`,
                        font: { size: 14, weight: 'bold' },
                        color: '#1f2328'
                    },
                    tooltip: {
                        callbacks: {
                            label: c => `Shots: ${c.parsed.y.toLocaleString()}`
                        }
                    }
                },
                scales: {
                    x: {
                        grid: { display: false },
                        title: { display: true, text: 'Date (MM-DD)', font: { size: 12 } }
                    },
                    y: {
                        grid: { color: 'rgba(0,0,0,0.05)' },
                        title: { display: true, text: 'Shots per Day', font: { size: 12 } },
                        beginAtZero: true,
                        ticks: { callback: v => v.toLocaleString() }
                    }
                }
            }
        });
    }

    // ── Init ──
    updateNavButtons();
    loadCharts();