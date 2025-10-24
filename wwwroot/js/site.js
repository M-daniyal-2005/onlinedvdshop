// Write your JavaScript code here.

// Logout function for admin dashboard
function logout() {
    if (confirm('Are you sure you want to logout?')) {
        try {
            document.getElementById('logoutForm').submit();
        } catch (error) {
            // Fallback: redirect to main area Account/Logout
            window.location.href = '/Account/Logout';
        }
    }
}