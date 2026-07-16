const deviceMap = {

        "172.29.21.67": { name: "SDP15043C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.64": { name: "SDP15040C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.62": { name: "SDP1503EC",location:"Encoder Process Clean Booth 1"},
          "172.29.21.63": { name: "SDP1503FC",location:"Encoder Process Clean Booth 1"},
          "172.29.21.77": { name: "SDP1504DC",location:"Encoder Process Clean Booth 1"},
          "172.29.21.65": { name: "SDP15041C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.60": { name: "SDP1503CC",location:"Encoder Process Clean Booth 1"},
          "172.29.21.53": { name: "SDP15035C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.58": { name: "SDP1503AC",location:"Encoder Process Clean Booth 1"},
          "172.29.21.71": { name: "SDP15047C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.70": { name: "SDP15046C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.69": { name: "SDP15045C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.166": { name: "SDP150A6C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.165": { name: "SDP150A5C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.164": { name: "SDP150A4C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.167": { name: "SDP150A7C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.168": { name: "SDP150A8C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.169": { name: "SDP150A9C",location:"Encoder Process Clean Booth 1"},
          "172.29.21.171": { name: "SDP150ABC",location:"Encoder Process Clean Booth 1"},
          "172.29.21.170": { name: "SDP150AAC",location:"Encoder Process Clean Booth 1"},
          "172.29.21.172": { name: "SDP150ACC",location:"LINE 1 INSPECTION"},
          "172.29.21.177": { name: "SDP150B1C",location:"LINE 1 INSPECTION"},
          "172.29.21.187": { name: "SDP150BBC",location:"LINE 1 INSPECTION"},
          "172.29.21.88": { name: "SDP15058C",location:"LINE 1 INSPECTION"},
          "172.29.21.91": { name: "SDP1505BC",location:"LINE 1 INSPECTION"},
          "172.29.21.90": { name: "SDP1505AC",location:"LINE 1 INSPECTION"},
          "172.29.21.173": { name: "SDP150ADC",location:"LINE 2 INSPECTION"},
          "172.29.21.152": { name: "SDP15098C",location:"LINE 2 INSPECTION"},
          "172.29.21.95": { name: "SDP1505FC",location:"LINE 2 INSPECTION"},
          "172.29.21.92": { name: "SDP1505CC",location:"LINE 2 INSPECTION"},
          "172.29.21.73": { name: "SDP1505DC",location:"LINE 2 INSPECTION"},
          "172.29.21.174": { name: "SDP150AEC",location:"LINE 3 INSPECTION"},
          "172.29.21.96": { name: "SDP15060C",location:"LINE 3 INSPECTION"},
          "172.29.21.98": { name: "SDP15062C",location:"LINE 3 INSPECTION"},
          "172.29.21.97": { name: "SDP15061C",location:"LINE 3 INSPECTION"},
          "172.29.21.99": { name: "SDP15063C",location:"LINE 3 INSPECTION"},
          "172.29.21.100": { name: "SDP15064C",location:"LINE 3 INSPECTION"},
          "172.29.21.175": { name: "SDP150AFC",location:"LINE 4 INSPECTION"},
          "172.29.21.179": { name: "SDP150B3C",location:"LINE 4 INSPECTION"},
          "172.29.21.102": { name: "SDP15066C",location:"LINE 4 INSPECTION"},
          "172.29.21.104": { name: "SDP15068C",location:"LINE 4 INSPECTION"},
          "172.29.21.103": { name: "SDP15067C",location:"LINE 4 INSPECTION"},
          "172.29.21.105": { name: "SDP15069C",location:"LINE 4 INSPECTION"},
          "172.29.21.106": { name: "SDP1506AC",location:"LINE 4 INSPECTION"},
          "172.29.21.146": { name: "SDP15092C",location:"LINE 5 INSPECTION"},
          "172.29.21.147": { name: "SDP15093C",location:"LINE 5 INSPECTION"},
          "172.29.21.180": { name: "SDP150B4C",location:"LINE 5 INSPECTION"},
          "172.29.21.159": { name: "SDP1509FC",location:"LINE 5 INSPECTION"},
          "172.29.21.121": { name: "SDP15079C",location:"LINE 5 INSPECTION"},
          "172.29.21.111": { name: "SDP1506FC",location:"LINE 5 INSPECTION"},
          "172.29.21.113": { name: "SDP15071C",location:"LINE 5 INSPECTION"},
          "172.29.21.89": { name: "SDP15059C",location:"LINE 5 INSPECTION"},
          "172.29.21.176": { name: "SDP150B0C",location:"LINE 6 INSPECTION"},
          "172.29.21.112": { name: "SDP15070C",location:"LINE 6 INSPECTION"},
          "172.29.21.123": { name: "SDP1507BC",location:"LINE 6 INSPECTION"},
          "172.29.21.115": { name: "SDP15073C",location:"LINE 6 INSPECTION"},
          "172.29.21.116": { name: "SDP15074C",location:"LINE 6 INSPECTION"},
          "172.29.21.117": { name: "SDP15075C",location:"LINE 6 INSPECTION"},
          "172.29.21.118": { name: "SDP15076C",location:"LINE 6 INSPECTION"},
          "172.29.21.119": { name: "SDP15077C",location:"LINE 6 INSPECTION"},
          "172.29.21.181": { name: "SDP150B5C",location:"LINE 7 INSPECTION"},
          "172.29.21.186": { name: "SDP150BAC",location:"LINE 7 INSPECTION"},
          "172.29.21.185": { name: "SDP150B9C",location:"LINE 7 INSPECTION"},
          "172.29.21.192": { name: "SDP150C0C",location:"LINE 7 INSPECTION"},
          "172.29.21.191": { name: "SDP150BFC",location:"LINE 7 INSPECTION"},
          "172.29.21.158": { name: "SDP1509EC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.157": { name: "SDP1509DC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.156": { name: "SDP1509CC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.155": { name: "SDP1509BC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.154": { name: "SDP1509AC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.153": { name: "SDP15099C",location:"Encoder Process Clean Booth 2"},
          "172.29.21.75": { name: "SDP1504BC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.78": { name: "SDP1504EC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.72": { name: "SDP15048C",location:"Encoder Process Clean Booth 2"},
          "172.29.21.84": { name: "SDP15054C",location:"Encoder Process Clean Booth 2"},
          "172.29.21.83": { name: "SDP15053C",location:"Encoder Process Clean Booth 2"},
          "172.29.21.82": { name: "SDP15052C",location:"Encoder Process Clean Booth 2"},
          "172.29.21.81": { name: "SDP15051C",location:"Encoder Process Clean Booth 2"},
          "172.29.21.80": { name: "SDP15050C",location:"Encoder Process Clean Booth 2"},
          "172.29.21.79": { name: "SDP1504FC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.188": { name: "SDP150BCC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.76": { name: "SDP1504CC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.74": { name: "SDP1504AC",location:"Encoder Process Clean Booth 2"},
          "172.29.21.34": { name: "SDP15022C",location:"OUTSIDE"},
          "172.29.21.42": { name: "SDP1502AC",location:"OUTSIDE"},
          "172.29.21.49": { name: "SDP15031C",location:"OUTSIDE"},
          "172.29.21.40": { name: "SDP15028C",location:"OUTSIDE"},
          "172.29.21.33": { name: "SDP15021C",location:"OUTSIDE"},
          "172.29.21.39": { name: "SDP15027C",location:"OUTSIDE"},
          "172.29.21.36": { name: "SDP15024C",location:"OUTSIDE"},
          "172.29.21.29": { name: "SDP1501DC",location:"OUTSIDE"},
          "172.29.21.24": { name: "SDP15018C",location:"OUTSIDE"},
          "172.29.21.35": { name: "SDP15023C",location:"OUTSIDE"},
          "172.29.21.22": { name: "SDP15016C",location:"OUTSIDE"},
          "172.29.21.145": { name: "SDP15091C",location:"OUTSIDE"},
          "172.29.21.131": { name: "SDP15083C",location:"OUTSIDE"},
          "172.29.21.144": { name: "SDP15090C",location:"OUTSIDE"},
          "172.29.21.45": { name: "SDP1502DC",location:"OUTSIDE"},
          "172.29.21.46": { name: "SDP1502EC",location:"OUTSIDE"},
          "172.29.21.47": { name: "SDP1502FC",location:"OUTSIDE"},
          "172.29.21.48": { name: "SDP15030C",location:"OUTSIDE"},
          "172.29.21.44": { name: "SDP1502CC",location:"OUTSIDE"},
          "172.29.21.30": { name: "SDP1501EC",location:"OUTSIDE"},
          "172.29.21.134": { name: "SDP15086C",location:"OUTSIDE"},
          "172.29.21.38": { name: "SDP15026C",location:"OUTSIDE"},
          "172.29.21.26": { name: "SDP1501AC",location:"OUTSIDE"},
          "172.29.21.27": { name: "SDP1501BC",location:"OUTSIDE"},
          "172.29.21.32": { name: "SDP15020C",location:"OUTSIDE"},
          "172.29.22.251": { name: "sdp160fbc",location:"Large R Inspection"},
          "172.29.22.10": { name: "sdp1600ac",location:"Name PlatePrint"},
          "172.29.22.12": { name: "sdp1600cc",location:"Large R Assy"},
          "172.29.22.13": { name: "sdp1600dc",location:"Large R Assy"},
          "172.29.22.27": { name: "sdp1601bc",location:"Large R Inspection"},
          "172.29.22.28": { name: "sdp1601cc",location:"Large R Inspection"},
          "172.29.22.29": { name: "sdp1601dc",location:"Large R Inspection"},
          "172.29.22.30": { name: "sdp1601ec",location:"Large R Inspection"},
          "172.29.22.42": { name: "sdp1602ac",location:"180 R Assy"},
          "172.29.22.43": { name: "sdp1602bc",location:"180 R Assy"},
          "172.29.22.44": { name: "sdp1602cc",location:"180 R Assy"},
          "172.29.22.45": { name: "sdp1602dc",location:"180 R Assy"},
          "172.29.22.46": { name: "sdp1602ec",location:"180 R Assy"},
          "172.29.22.47": { name: "sdp1602fc",location:"180 R Assy"},
          "172.29.22.58": { name: "sdp1603ac",location:"180 R Inspection"},
          "172.29.22.59": { name: "sdp1603bc",location:"180 R Inspection"},
          "172.29.22.61": { name: "sdp1603dc",location:"180 R Inspection"},
          "172.29.22.63": { name: "sdp1603fc",location:"180 R Inspection"},
          "172.29.22.74": { name: "SDP1604AC",location:"Large R Clean Booth"},
          "172.29.22.75": { name: "sdp1604bc",location:"Large R Clean Booth"},
          "172.29.22.114": { name: "sdp15072c",location:"Large R Assy"},
          "172.29.22.62": { name: "sdp16010c",location:"Large R Clean Booth"},
          "172.29.22.17": { name: "SDP16011C",location:"Large R Clean Booth"},
          "172.29.22.18": { name: "sdp16012c",location:"Large R Clean Booth"},
          "172.29.22.19": { name: "sdp16013c",location:"Large R Clean Booth"},
          "172.29.22.20": { name: "sdp16014c",location:"Large R Clean Booth"},
          "172.29.22.21": { name: "sdp16015c",location:"Large R Clean Booth"},
          "172.29.22.22": { name: "SDP16016C",location:"Large R Clean Booth"},
          "172.29.22.23": { name: "sdp16017c",location:"Large R Clean Booth"},
          "172.29.22.24": { name: "sdp16018c",location:"Large R Clean Booth"},
          "172.29.22.25": { name: "sdp16019C",location:"Large R Clean Booth"},
          "172.29.22.32": { name: "sdp16020c",location:"Large R Inspection"},
          "172.29.22.33": { name: "sdp16021c",location:"Large R Inspection"},
          "172.29.22.34": { name: "sdp16022c",location:"Large R Inspection"},
          "172.29.22.35": { name: "sdp16023c",location:"Large R Inspection"},
          "172.29.22.36": { name: "sdp16024cc",location:"Large R Inspection"},
          "172.29.22.37": { name: "sdp16025c",location:"Large R Inspection"},
          "172.29.22.38": { name: "sdp16026c",location:"Large R Inspection"},
          "172.29.22.40": { name: "sdp16028c",location:"180 R Assy"},
          "172.29.22.41": { name: "sdp16029c",location:"180 R Assy"},
          "172.29.22.48": { name: "sdp16030c",location:"180 R Assy"},
          "172.29.22.49": { name: "sdp16031c",location:"180 R Inspection"},
          "172.29.22.51": { name: "sdp16033c",location:"180 R Inspection"},
          "172.29.22.52": { name: "sdp16034c",location:"180 R Inspection"},
          "172.29.22.54": { name: "sdp16036c",location:"180 R Inspection"},
          "172.29.22.56": { name: "sdp16038c",location:"180 R Inspection"},
          "172.29.22.57": { name: "sdp16039c",location:"180 R Inspection"},
          "172.29.22.65": { name: "sdp16041c",location:"180 R Inspection"},
          "172.29.22.66": { name: "sdp16042c",location:"Large R Clean Booth"},
          "172.29.22.70": { name: "sdp16046c",location:"Large R Clean Booth"},
          "172.29.22.71": { name: "sdp16047c",location:"Large R Clean Booth"},
          "172.29.22.96": { name: "sdp16060c",location:"Large R Assy"},
          "172.29.22.67": { name: "sdp16043c",location:"Large R Clean Booth"},
          "172.29.5.8": { name: "SDP05008C",location:"180 R Inspection"},
          "172.29.5.238": { name: "SDP050EEC",location:"Large R Inspection"},
          "172.29.5.159": { name: "SDP0509FC",location:"Large R Assy"},
          "172.29.5.37": { name: "SDP05025C",location:"Large R Assy"},
          "172.29.5.67": { name: "SDP05043C",location:"Large R "},
          "172.29.5.211": { name: "SDP050D3C",location:"180 R Inspection"},
          "172.29.21.127": { name: "SDP1507FC",location:"Insulation Attachment Line 2"},
          "172.29.21.15": { name: "SDP15096C",location:"Motor Assembly Machine Line 12    "},
          "172.29.21.25": { name: "SDP15019C",location:"Motor Assembly Machine Line "},
          "172.29.21.135": { name: "SDP15087C",location:"OUTSIDE"},
          "172.29.21.31": { name: "SDP1501FC",location:"OUTSIDE"},
          "172.29.21.162": { name: "SDP150A2C",location:"OUTSIDE"},
          "172.29.21.86": { name: "SDP15056C",location:"LINE 4 INSPECTION"},
          "172.29.22.31": { name: "SDP1601FC",location:"Large R "},
          "172.29.21.178": { name: "SDP150B2C ",location:"LINE 3 INSPECTION"},
          "172.29.22.5": { name: "SDP16032C",location:"180 R Inspection"}


          };

     function startLoading() {

        const btn = document.getElementById("pingBtn");
        const icon = document.getElementById("pingIcon");
        const text = document.getElementById("pingText");

        btn.disabled = true;
        icon.className = "fas fa-spinner fa-spin";
        text.innerText = "Pinging Devices...";

        const progress = document.getElementById("scanProgress");
        const bar = progress.querySelector(".scan-progress-bar");

        progress.classList.remove("d-none");
        bar.style.width = "40%";
    }

    function stopLoading() {

        const btn = document.getElementById("pingBtn");
        const icon = document.getElementById("pingIcon");
        const text = document.getElementById("pingText");

        btn.disabled = false;
        icon.className = "fas fa-play";
        text.innerText = "Ping Devices";

        const progress = document.getElementById("scanProgress");
        const bar = progress.querySelector(".scan-progress-bar");

        bar.style.width = "100%";

        setTimeout(() => {
            progress.classList.add("d-none");
            bar.style.width = "0%";
        }, 500);

    }

          // Simulated ping results (replace with actual AJAX calls)
      async function pingDevices(ips) {

        startLoading();

        try {

            const response = await fetch('/PCpinger/PingDevices', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(ips)
            });

            if (!response.ok) {
                throw new Error("Server error");
            }

            const results = await response.json();

            renderResults(results);
            updateStats(results);

            showToast("Ping completed successfully", "success");

        } catch (error) {

            showToast("Ping failed. Check server connection.", "error");
            console.error(error);

        } finally {

            stopLoading();

        }

    }

          // Update statistics
          function updateStats(results) {
              const online = results.filter(r => r.status === 'online').length;
              const offline = results.filter(r => r.status === 'offline').length;
              const total = results.length;

              animateValue('onlineCount', parseInt(document.getElementById('onlineCount').textContent), online, 500);
              animateValue('offlineCount', parseInt(document.getElementById('offlineCount').textContent), offline, 500);
              animateValue('totalCount', parseInt(document.getElementById('totalCount').textContent), total, 500);
          }

          // Animate number changes
          function animateValue(id, start, end, duration) {
              const obj = document.getElementById(id);
              const range = end - start;
              const increment = end > start ? 1 : -1;
              const stepTime = Math.abs(Math.floor(duration / range));
              let current = start;

              if (range === 0) return;

              const timer = setInterval(() => {
                  current += increment;
                  obj.textContent = current;
                  if (current === end) {
                      clearInterval(timer);
                  }
              }, Math.max(stepTime, 10));
          }

               function renderResults(results) {

              const tbody = document.getElementById("resultsBody");
              tbody.innerHTML = "";

              results.forEach(r => {

                  const device = deviceMap[r.ip] || { name: "-", location: "-" };

                  const statusBadge =
                      r.status === "online"
                          ? `<span class="status-badge online"><span class="status-dot"></span>Online</span>`
                          : `<span class="status-badge offline"><span class="status-dot"></span>Offline</span>`;

                  const row = `
                  <tr data-status="${r.status}">
                      <td>${r.ip}</td>
                      <td>${device.name}</td>
                      <td>${device.location}</td>
                      <td>${statusBadge}</td>
                      <td>${r.latency}</td>
                      <td>${r.ttl}</td>
                      <td>${r.packetLoss}</td>
                      <td>${r.lastChecked}</td>
                  </tr>
                  `;

                  tbody.innerHTML += row;
              });

          }
                  document.addEventListener("DOMContentLoaded", function () {

        document.querySelectorAll(".filter-btn").forEach(btn => {

            btn.addEventListener("click", function () {

                const filter = this.getAttribute("data-filter");
                const rows = document.querySelectorAll("#resultsBody tr");

                rows.forEach(row => {

                    if (row.id === "emptyState") return;

                    const status = row.getAttribute("data-status");

                    if (filter === "all") row.style.display = "";
                    else if (filter === "online" && status === "online") row.style.display = "";
                    else if (filter === "offline" && status === "offline") row.style.display = "";
                    else row.style.display = "none";

                });

                document.querySelectorAll(".filter-btn").forEach(b => b.classList.remove("active"));
                this.classList.add("active");

            });

        });

    });

          function exportExcel() {
              let rows = document.querySelectorAll("#resultsBody tr");
              let online = [];
              let offline = [];
              rows.forEach(row => {

                  if (row.id === "emptyState") return;

                  let cols = row.querySelectorAll("td");

                  if (cols.length === 0) return;

                  let data = [
                      cols[0].innerText.trim(),
                      cols[1].innerText.trim(),
                      cols[2].innerText.trim(),
                      cols[3].innerText.trim(),
                      cols[4].innerText.trim(),
                      cols[5].innerText.trim(),
                      cols[6].innerText.trim(),
                      cols[7].innerText.trim()
                  ];

                  if (cols[3].innerText.toLowerCase().includes("online"))
                      online.push(data);
                  else
                      offline.push(data);

              });

              let sheetData = [
                  ["IP NETWORK MONITOR REPORT"],
                  ["Generated:", new Date().toLocaleString()],
                  [],
                  ["SUMMARY"],
                  ["Online Devices", online.length],
                  ["Offline Devices", offline.length],
                  ["Total Devices", online.length + offline.length],
                  [],
                  ["DEVICE LIST"],
                  ["IP Address","Computer Name","Location","Status","Latency","TTL","Packet Loss","Last Checked"]
              ];

              let finalData = [...sheetData, ...online, ...offline];

              let ws = XLSX.utils.aoa_to_sheet(finalData);
              let wb = XLSX.utils.book_new();

              XLSX.utils.book_append_sheet(wb, ws, "Ping Report");

              XLSX.writeFile(wb, "Network_Ping_Report.xlsx");
          }



          // Show toast notification
          function showToast(message, type = 'info') {
              const container = document.getElementById('toastContainer');
              const toast = document.createElement('div');
              toast.className = `custom-toast ${type}`;

              const icons = {
                  success: 'check-circle',
                  error: 'exclamation-circle',
                  info: 'info-circle'
              };

              toast.innerHTML = `
                  <i class="fas fa-${icons[type]}"></i>
                  <span>${message}</span>
              `;

              container.appendChild(toast);

              setTimeout(() => {
                  toast.style.animation = 'slideIn 0.3s ease reverse';
                  setTimeout(() => toast.remove(), 300);
              }, 3000);
          }

          // Event Listeners
              document.getElementById("pingBtn").addEventListener("click", function () {

        const ipInput = document.getElementById("ipInput").value.trim();

        if (!ipInput) {
            alert("Please enter at least one IP address.");
            return;
        }

        const ips = ipInput.split("\n")
            .map(ip => ip.trim())
            .filter(ip => ip !== "");

        pingDevices(ips);

    });



          document.getElementById("loadExampleBtn").addEventListener("click", function () {
              const ips = Object.keys(deviceMap);
              document.getElementById("ipInput").value = ips.join("\n");

          });

          document.getElementById('clearBtn').addEventListener('click', function() {
              document.getElementById('ipInput').value = '';
              document.getElementById('resultsBody').innerHTML = `
                  <tr id="emptyState">
                      <td colspan="6">
                          <div class="empty-state">
                              <div class="empty-state-icon">
                                  <i class="fas fa-search"></i>
                              </div>
                              <div class="empty-state-title">No devices scanned yet</div>
                              <div class="empty-state-text">Enter IP addresses above and click "Ping Devices" to start monitoring</div>
                          </div>
                      </td>
                  </tr>
              `;
              updateStats([]);
              showToast('Cleared all data', 'info');
          });

          // Auto-scan simulation (every 3 minutes)
          setInterval(() => {
              const input = document.getElementById('ipInput').value.trim();
              if (input) {
                  const ips = input.split('\n').filter(ip => ip.trim());
                  if (ips.length > 0) {
    pingDevices(ips);
                      showToast('Auto-scan completed', 'success');
                  }
              }
          }, 180000); // 3 minutes