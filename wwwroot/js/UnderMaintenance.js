// Function na tatawagin sa menu click
function showMaintenanceAlert(name) {
    // Save target name sa sessionStorage
    sessionStorage.setItem("maintenanceTarget", name);

    // Redirect muna sa Home
    window.location.href = "/Home/Index";
}

// Function kung i-close manually
function closeAlert() {
    const alert = document.getElementById('maintenanceAlert');
    alert.classList.remove('show');
    setTimeout(() => alert.classList.add('d-none'), 500);
}
