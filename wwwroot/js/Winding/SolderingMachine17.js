document.addEventListener('DOMContentLoaded', () => {
    const tabs = document.querySelectorAll('.tab');
const content = document.getElementById('content-smc17');

function loadContent(tabName) {
    content.innerHTML = '<p>Loading...</p>';
    fetch(`/SolderingMachine17/LoadTab?name=${tabName}`)
            .then(res => {
                if (!res.ok) throw new Error('Failed to load');
return res.text();
            })
            .then(html => {
    content.innerHTML = html;
            })
            .catch(err => {
    content.innerHTML = `<p style="color:red;">Error loading content for "${tabName}"</p>`;
console.error(err);
            });
    }

    tabs.forEach(tab => {
    tab.addEventListener('click', () => {
        tabs.forEach(t => t.classList.remove('active'));
        tab.classList.add('active');

        const tabName = tab.dataset.tab;
        loadContent(tabName);
    });
    });

const defaultTab = document.querySelector('.tab.active');
if (defaultTab) {
    loadContent(defaultTab.dataset.tab);
    }
});

<script>
    function loadMachineData() {
        $.ajax({
            url: '/YourController/GetMachineData',
            type: 'GET',
            success: function (data) {

                if (data) {
                    $('#machineData').html(`
                        <p><strong>Shoporder:</strong> ${data.fldShopOrder}</p>
                        <p><strong>Model:</strong> ${data.fldProductType}</p>
                        <p><strong>Planned Quantity:</strong> ${data.fldPlannedQty}</p>
                        <p><strong>Actual Quantity:</strong> ${data.fldActualQty}</p>
                        <p><strong>Flux Height:</strong> ${data.fldFluxHeight} mm</p>
                        <p><strong>Solder Height:</strong> ${data.fldSolderHeight} mm</p>
                        <p><strong>IP Address:</strong> 172.29.1.182</p>
                        <p><strong>Port No.:</strong> 8500</p>
                        <p><strong>ID Number:</strong> ${data.fldPersonInCharge}</p>
                    `);
                }
            }
        });
    }

    // Refresh every 1 second
    setInterval(loadMachineData, 1000);
</script>


