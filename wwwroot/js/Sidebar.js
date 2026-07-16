const toggleButton = document.getElementById('toggle-btn')
const sidebar = document.getElementById('sidebar')
const toggleIcon = toggleButton.querySelector('i');

function toggleSidebar() {
    sidebar.classList.toggle('close');

    // Toggle between left and right chevron
    if (toggleIcon.classList.contains('bi-chevron-left')) {
        toggleIcon.classList.remove('bi-chevron-left');
        toggleIcon.classList.add('bi-chevron-right');
    } else {
        toggleIcon.classList.remove('bi-chevron-right');
        toggleIcon.classList.add('bi-chevron-left');
    }

    if (sidebar.classList.contains('close')) {
        closeAllMainMenus();
        closeAllSubMenus();
    }
}

// Toggle main menu (e.g. P1FA Oil Proof)
function toggleMainMenu(button) {
    const mainMenu = button.nextElementSibling;

    // Close all other main menus
    document.querySelectorAll('#sidebar > ul > li > ul.main-menu').forEach(menu => {
        if (menu !== mainMenu) {
            menu.classList.remove('show');
            if (menu.previousElementSibling) {
                menu.previousElementSibling.classList.remove('rotate');
            }
        }
    });

    // Toggle clicked one
    mainMenu.classList.toggle('show');
    button.classList.toggle('rotate');

    if (sidebar.classList.contains('close')) {
        toggleSidebar();
    }
    closeAllSubMenus();

   
}

// Toggle sub menu (works both inside or outside main menu)
function toggleSubMenu(button) {
    const subMenu = button.nextElementSibling;
    const container = button.closest('ul'); // either main-menu or sidebar root

    // Close other submenus within the same container
    container.querySelectorAll('ul.sub-menu').forEach(menu => {
        if (menu !== subMenu) {
            menu.classList.remove('show');
            if (menu.previousElementSibling) {
                menu.previousElementSibling.classList.remove('rotate');
            }
        }
    });

    // Toggle clicked one
    subMenu.classList.toggle('show');
    button.classList.toggle('rotate');
}

function closeAllMainMenus() {
    document.querySelectorAll('#sidebar ul.main-menu').forEach(menu => {
        menu.classList.remove('show');
        if (menu.previousElementSibling) {
            menu.previousElementSibling.classList.remove('rotate');
        }
    });
}

function closeAllSubMenus() {
    document.querySelectorAll('#sidebar ul.sub-menu').forEach(menu => {
        menu.classList.remove('show');
        if (menu.previousElementSibling) {
            menu.previousElementSibling.classList.remove('rotate');
        }
    });
}



//function toggleSubMenu(button) {

//    if (!button.nextElementSibling.classList.contains('show')) {
//        closeAllSubMenus()
//    }

//    button.nextElementSibling.classList.toggle('show')
//    button.classList.toggle('rotate')

//    if (sidebar.classList.contains('close')) {
//        sidebar.classList.toggle('close')
//        toggleButton.classList.toggle('rotate')
//    }
//}

//function closeAllSubMenus() {
//    Array.from(sidebar.getElementsByClassName('show')).forEach(ul => {
//        ul.classList.remove('show')
//        ul.previousElementSibling.classList.remove('rotate')
//    })
//}

//window.onload = function () {
//    const sidebar = document.getElementById('sidebar');

//    // Check if sidebar is currently open (you can adjust this condition based on your actual implementation)
//    const isSidebarOpen = !sidebar.classList.contains('closed'); // Assuming 'closed' class hides sidebar

//    if (isSidebarOpen) {
//        toggleSidebar();
//    }
//};
