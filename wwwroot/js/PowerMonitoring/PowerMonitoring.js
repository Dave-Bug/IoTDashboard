let pollingInterval = null;

// Store multiple charts globally
window.currentChart = null;
window.currentChart2 = null;

function loadTab(tabName) {
    // Add timestamp to prevent caching
    fetch(`/PowerMonitoring/LoadTab?name=${tabName}&ts=${new Date().getTime()}`)
        .then(response => {
            if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);
            return response.text();
        })
        .then(html => {
            const contentDiv = document.getElementById("content-power");
            if (contentDiv) {
                contentDiv.innerHTML = html;

                // Destroy old charts if they exist
                if (window.currentChart) {
                    window.currentChart.destroy();
                    window.currentChart = null;
                }
                if (window.currentChart2) {
                    window.currentChart2.destroy();
                    window.currentChart2 = null;
                }

                // Call the correct chart renderer
                switch (tabName.toLowerCase()) {
                    case "charts":
                        if (typeof renderMonthlyChart === "function") window.currentChart = renderMonthlyChart();
                        if (typeof renderMonthlyChart2 === "function") window.currentChart2 = renderMonthlyChart2();
                        break;  
                    case "pqanalysis":  // <-- Add this
                        if (typeof initPQAnalysisTab === "function") initPQAnalysisTab();
                        break;

                }
            }
        })
        .catch(error => {
            console.error("Failed to load tab content:", error);
        });
}


function startAutoRefresh(tabName) {
    stopAutoRefresh(); // stop any old interval
    loadTab(tabName); // load immediately

    pollingInterval = setInterval(() => {
        loadTab(tabName);
    }, 3600000); // refresh every 1 Hour
}

function stopAutoRefresh() {
    if (pollingInterval) {
        clearInterval(pollingInterval);
        pollingInterval = null;
    }
}

function stopPythonScript() {
    navigator.sendBeacon('/PowerMonitoring/StopPython');
}

// Initialize tabs on page load
document.addEventListener("DOMContentLoaded", () => {
    const activeButton = document.querySelector(".tab.active");
    const defaultTab = activeButton ? activeButton.dataset.tab : "dashboard";
    startAutoRefresh(defaultTab);

    const tabButtons = document.querySelectorAll(".tab");
    tabButtons.forEach(button => {
        button.addEventListener("click", () => {
            if (window.maintenanceTabs && window.maintenanceTabs.includes(button.dataset.tab)) return; // <- added
            tabButtons.forEach(btn => btn.classList.remove("active"));
            button.classList.add("active");
            startAutoRefresh(button.dataset.tab);
        });
    });
});

// Stop auto-refresh and Python script on page unload
window.addEventListener("beforeunload", () => {
    stopAutoRefresh();
    stopPythonScript();
});

function scheduleHourlyHardRefresh() {
    const now = new Date();
    const nextHour = new Date();

    // Set nextHour to the start of the next hour
    nextHour.setHours(now.getHours() + 1, 0, 0, 0);

    const timeout = nextHour - now; // milliseconds until next full hour

    setTimeout(() => {
        // Hard refresh current tab
        const activeButton = document.querySelector(".tab.active");
        const currentTab = activeButton ? activeButton.dataset.tab : "dashboard";
        loadTab(currentTab); // reload the tab content

        // Schedule the next hourly refresh recursively
        scheduleHourlyHardRefresh();
    }, timeout);
}

// Call this once after page load
document.addEventListener("DOMContentLoaded", () => {
    scheduleHourlyHardRefresh();
});
