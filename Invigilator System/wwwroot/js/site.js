// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// wwwroot/js/allocation.js
//function publishAllocation(allocationId) {
//    $.ajax({
//        url: `/Allocation/Publish/${allocationId}`,
//        method: 'POST',
//        success: function () {
//            alert('Published successfully!');
//            location.reload();
//        }
//    });
//}

        // Navigation functionality
    //function showView(viewId) {
    //        // Hide all views
    //        const views = document.querySelectorAll('.content-view');
    //        views.forEach(view => view.classList.remove('active'));

    //// Show selected view
    //document.getElementById(viewId).classList.add('active');

    //// Update navigation
    //const navItems = document.querySelectorAll('.nav-item');
    //        navItems.forEach(item => item.classList.remove('active'));

    //    if (event) {
    //        event.target.classList.add('active');
    //    }
//    }


//function showView(viewId, event) {
//    // Hide all content views
//    document.querySelectorAll('.content-view').forEach(view => {
//        view.classList.remove('active');
//        view.style.display = 'none';
//    });


//    // Show selected view
//    const targetView = document.getElementById(viewId);
//    if (targetView) {
//        targetView.classList.add('active');
//        targetView.style.display = 'block';

//    }

//    // Update active nav item
//    document.querySelectorAll('.nav-item').forEach(item =>
//        item.classList.remove('active')
//    );

//    // Ensure event and button exist
//    if (event && event.currentTarget) {
//        event.currentTarget.classList.add('active');
//    }
//}


//    // Dropdown functionality
//    function toggleDropdown(dropdownId) {
//            const dropdown = document.getElementById(dropdownId);
//    dropdown.classList.toggle('show');
//        }

//    // Close dropdown when clicking outside
//    window.onclick = function(event) {
//            if (!event.target.matches('.dropdown-btn')) {
//                const dropdowns = document.getElementsByClassName('dropdown-content');
//    for (let i = 0; i < dropdowns.length; i++) {
//                    const openDropdown = dropdowns[i];
//    if (openDropdown.classList.contains('show')) {
//        openDropdown.classList.remove('show');
//                    }
//                }
//            }
//        }

//        // Search functionality
//        document.querySelectorAll('.search-input').forEach(input => {
//        input.addEventListener('input', function (e) {
//            const searchTerm = e.target.value.toLowerCase();
//            const currentView = document.querySelector('.content-view.active');

//            if (currentView.id === 'invigilators') {
//                const cards = currentView.querySelectorAll('.invigilator-card');
//                cards.forEach(card => {
//                    const name = card.querySelector('.invigilator-name').textContent.toLowerCase();
//                    const email = card.querySelector('.contact-item').textContent.toLowerCase();
//                    if (name.includes(searchTerm) || email.includes(searchTerm)) {
//                        card.style.display = 'block';
//                    } else {
//                        card.style.display = 'none';
//                    }
//                });
//            } else if (currentView.id === 'venues') {
//                const cards = currentView.querySelectorAll('.venue-card');
//                cards.forEach(card => {
//                    const name = card.querySelector('.venue-name').textContent.toLowerCase();
//                    const hall = card.querySelector('.venue-detail').textContent.toLowerCase();
//                    if (name.includes(searchTerm) || hall.includes(searchTerm)) {
//                        card.style.display = 'block';
//                    } else {
//                        card.style.display = 'none';
//                    }
//                });
//            }
//        });
//        });

//    // Sample data management (for demo purposes)
//    const sampleData = {
//        invigilators: [
//    {
//        name: "Dr. Sarah Johnson",
//    email: "sarah.johnson@university.edu",
//    phone: "+1-234-567-8901",
//    availability: ["Mon", "Wed", "Fri"],
//    status: "active"
//                },
//    {
//        name: "Prof. Michael Chen",
//    email: "michael.chen@university.edu",
//    phone: "+1-234-567-8902",
//    availability: ["Tue", "Thu"],
//    status: "active"
//                },
//    {
//        name: "Dr. Emily Rodriguez",
//    email: "emily.rodriguez@university.edu",
//    phone: "+1-234-567-8903",
//    availability: ["Mon", "Tue", "Wed", "Thu", "Fri"],
//    status: "active"
//                }
//    ],
//    venues: [
//    {
//        name: "IT Block",
//    hall: "Hall 201",
//    capacity: 50,
//    status: "active"
//                },
//    {
//        name: "IT Block",
//    hall: "Hall 202",
//    capacity: 60,
//    status: "active"
//                },
//    {
//        name: "Science Block",
//    hall: "Hall 301",
//    capacity: 45,
//    status: "active"
//                },
//    {
//        name: "Arts Block",
//    hall: "Hall 101",
//    capacity: 55,
//    status: "active"
//                },
//    {
//        name: "Main Building",
//    hall: "Hall 401",
//    capacity: 70,
//    status: "active"
//                }
//    ],
//    allocations: [
//    {
//        invigilator: "Dr. Sarah Johnson",
//    venue: "IT Block Hall 201",
//    date: "22/01/2024",
//    day: "Monday",
//    status: "published"
//                },
//    {
//        invigilator: "Prof. Michael Chen",
//    venue: "Science Block Hall 301",
//    date: "23/01/2024",
//    day: "Tuesday",
//    status: "approved"
//                }
//    ]
//        };

//    // Initialize the application
//document.addEventListener('DOMContentLoaded', function () {
//    // Set up event listeners for buttons
//    document.getElementById('admin-portal-link').addEventListener('click', function (e) {
//        e.preventDefault();
//        alert('Admin Portal functionality would be implemented here');
//    });

//    document.getElementById('logout-link').addEventListener('click', function (e) {
//        e.preventDefault();
//        if (confirm('Are you sure you want to logout?')) {
//            alert('Logout functionality would be implemented here');
//        }
//    });
//}
//    // Add event listeners to action buttons
//    document.querySelectorAll('.btn').forEach(button => {
//        if (button.textContent.includes('Add Invigilator')) {
//            button.addEventListener('click', function () {
//                alert('Add Invigilator modal would open here');
//            });
//        }
//        if (button.textContent.includes('Add Venue')) {
//            button.addEventListener('click', function () {
//                alert('Add Venue modal would open here');
//            });
//        }
//        if (button.textContent.includes('Generate')) {
//            button.addEventListener('click', function () {
//                alert('Generate Draft functionality would be implemented here');
//            });
//        }
//        if (button.textContent.includes('Edit')) {
//            button.addEventListener('click', function () {
//                alert('Edit functionality would be implemented here');
//            });
//        }
//        if (button.textContent.includes('Delete')) {
//            button.addEventListener('click', function () {
//                if (confirm('Are you sure you want to delete this item?')) {
//                    alert('Delete functionality would be implemented here');
//                }
//            });
//        }
//        if (button.textContent.includes('Publish')) {
//            button.addEventListener('click', function () {
//                if (confirm('Are you sure you want to publish this allocation?')) {
//                    alert('Publish functionality would be implemented here');
//                }
//            });
//        }
//    });



// Wait for the page to load before running code
document.addEventListener('DOMContentLoaded', function () {

    // === Sidebar Navigation ===
    window.showView = function (viewId, event) {
        // Hide all views
        document.querySelectorAll('.content-view').forEach(view =>
            view.classList.remove('active')
        );

        // Show selected view
        const targetView = document.getElementById(viewId);
        if (targetView) {
            targetView.classList.add('active');
        }

        // Update active nav item
        document.querySelectorAll('.nav-item').forEach(item =>
            item.classList.remove('active')
        );

        if (event && event.currentTarget) {
            event.currentTarget.classList.add('active');
        }
    };

    // === Dropdown functionality ===
    window.toggleDropdown = function (dropdownId) {
        const dropdown = document.getElementById(dropdownId);
        dropdown.classList.toggle('show');
    };

    // Close dropdowns when clicking outside
    window.addEventListener('click', function (event) {
        if (!event.target.matches('.dropdown-btn')) {
            document.querySelectorAll('.dropdown-content').forEach(dropdown => {
                dropdown.classList.remove('show');
            });
        }
    });

    // === Search functionality ===
    document.querySelectorAll('.search-input').forEach(input => {
        input.addEventListener('input', function (e) {
            const searchTerm = e.target.value.toLowerCase();
            const currentView = document.querySelector('.content-view.active');

            if (!currentView) return;

            if (currentView.id === 'invigilators') {
                const cards = currentView.querySelectorAll('.invigilator-card');
                cards.forEach(card => {
                    const name = card.querySelector('.invigilator-name')?.textContent.toLowerCase() || "";
                    const email = card.querySelector('.contact-item')?.textContent.toLowerCase() || "";
                    card.style.display = (name.includes(searchTerm) || email.includes(searchTerm)) ? 'block' : 'none';
                });
            } else if (currentView.id === 'venues') {
                const cards = currentView.querySelectorAll('.venue-card');
                cards.forEach(card => {
                    const name = card.querySelector('.venue-name')?.textContent.toLowerCase() || "";
                    const hall = card.querySelector('.venue-detail')?.textContent.toLowerCase() || "";
                    card.style.display = (name.includes(searchTerm) || hall.includes(searchTerm)) ? 'block' : 'none';
                });
            }
        });
    });

    // === Admin and Logout Links ===
    //const adminLink = document.getElementById('admin-portal-link');
    //if (adminLink) {
    //    adminLink.addEventListener('click', function (e) {
    //        e.preventDefault();
    //        alert('Admin Portal functionality would be implemented here');
    //    });
    //}

    //const logoutLink = document.getElementById('logout-link');
    //if (logoutLink) {
    //    logoutLink.addEventListener('click', function (e) {
    //        e.preventDefault();
    //        if (confirm('Are you sure you want to logout?')) {
    //            alert('Logout functionality would be implemented here');
    //        }
    //    });
    //}

    // === Demo Button Actions ===
    document.querySelectorAll('.btn').forEach(button => {
        const text = button.textContent;
        if (text.includes('Add Invigilator')) {
            button.addEventListener('click', () => alert('Add Invigilator modal would open here'));
        } else if (text.includes('Add Venue')) {
            button.addEventListener('click', () => alert('Add Venue modal would open here'));
        } else if (text.includes('Generate')) {
            button.addEventListener('click', () => alert('Generate Draft functionality would be implemented here'));
        } else if (text.includes('Edit')) {
            button.addEventListener('click', () => alert('Edit functionality would be implemented here'));
        } else if (text.includes('Delete')) {
            button.addEventListener('click', () => {
                if (confirm('Are you sure you want to delete this item?')) {
                    alert('Delete functionality would be implemented here');
                }
            });
        } else if (text.includes('Publish')) {
            button.addEventListener('click', () => {
                if (confirm('Are you sure you want to publish this allocation?')) {
                    alert('Publish functionality would be implemented here');
                }
            });
        }
    });

}); // ✅ This closes DOMContentLoaded
