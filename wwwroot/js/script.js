// DEMOVIE JavaScript Functionality

document.addEventListener('DOMContentLoaded', function() {
    // Initialize all functionality
    initializeNavigation();
    initializeSearch();
    initializeMovieCards();
    initializeGenreFilters();
    initializeAnimations();
    initializeMediaPlayer();
});

// Navigation functionality
function initializeNavigation() {
    const navbar = document.querySelector('.navbar');
    const navLinks = document.querySelectorAll('.nav-link');
    
    // Navbar scroll effect
    window.addEventListener('scroll', function() {
        if (window.scrollY > 100) {
            navbar.style.background = 'rgba(0, 0, 0, 0.98)';
        } else {
            navbar.style.background = 'rgba(0, 0, 0, 0.95)';
        }
    });
    
    // Smooth scrolling for navigation links
    navLinks.forEach(link => {
        link.addEventListener('click', function(e) {
            const href = this.getAttribute('href');
            if (href.startsWith('#')) {
                e.preventDefault();
                const target = document.querySelector(href);
                if (target) {
                    target.scrollIntoView({
                        behavior: 'smooth',
                        block: 'start'
                    });
                }
            }
        });
    });
    
    // Top navigation buttons functionality
    const topNavButtons = document.querySelectorAll('.btn-group .btn');
    topNavButtons.forEach(button => {
        button.addEventListener('click', function() {
            // Remove active class from all buttons
            topNavButtons.forEach(btn => btn.classList.remove('active', 'btn-danger'));
            topNavButtons.forEach(btn => btn.classList.add('btn-outline-secondary'));
            
            // Add active class to clicked button
            this.classList.remove('btn-outline-secondary');
            this.classList.add('active', 'btn-danger');
            
            // Navigate to appropriate page
            const buttonText = this.textContent.trim();
            if (buttonText === 'Games') {
                window.location.href = '/Home/Games';
            } else if (buttonText === 'Movies') {
                window.location.href = '/Home/Movies';
            } else if (buttonText === 'Music') {
                window.location.href = '/Home/Music';
            }
        });
    });
    
    // Mobile menu toggle
    const mobileNavToggle = document.querySelector('.navbar-toggler');
    const mobileNav = document.querySelector('#mobileNav');
    
    if (mobileNavToggle && mobileNav) {
        mobileNavToggle.addEventListener('click', function() {
            mobileNav.classList.toggle('show');
        });
    }
    
    // Close mobile menu when clicking on links
    const mobileNavLinks = document.querySelectorAll('#mobileNav .nav-link');
    mobileNavLinks.forEach(link => {
        link.addEventListener('click', function() {
            mobileNav.classList.remove('show');
        });
    });
}

// Search functionality
function initializeSearch() {
    const searchInput = document.getElementById('searchInput');
    const searchButton = document.getElementById('searchBtn');
    
    if (searchInput && searchButton) {
        searchButton.addEventListener('click', performSearch);
        searchInput.addEventListener('keypress', function(e) {
            if (e.key === 'Enter') {
                performSearch();
            }
        });
    }
}

function performSearch() {
    const searchInput = document.getElementById('searchInput');
    const searchTerm = searchInput.value.trim();
    
    if (searchTerm) {
        // Simulate search functionality
        showNotification(`Searching for: "${searchTerm}"`, 'info');
        
        // In a real application, this would make an API call
        setTimeout(() => {
            showNotification(`Found 12 results for "${searchTerm}"`, 'success');
            // Clear search input
            searchInput.value = '';
        }, 1000);
    } else {
        showNotification('Please enter a search term', 'warning');
    }
}

// Modal functionality
function initializeModals() {
    // Login form
    const loginForm = document.querySelector('#loginModal form');
    if (loginForm) {
        loginForm.addEventListener('submit', function(e) {
            e.preventDefault();
            handleLogin();
        });
    }
    
    // Register form
    const registerForm = document.querySelector('#registerModal form');
    if (registerForm) {
        registerForm.addEventListener('submit', function(e) {
            e.preventDefault();
            handleRegister();
        });
    }
}

function handleLogin() {
    const email = document.getElementById('loginEmail').value;
    const password = document.getElementById('loginPassword').value;
    
    if (!email || !password) {
        showNotification('Please fill in all fields', 'error');
        return;
    }
    
    // Simulate login
    showNotification('Logging in...', 'info');
    
    setTimeout(() => {
        showNotification('Login successful!', 'success');
        bootstrap.Modal.getInstance(document.getElementById('loginModal')).hide();
        updateUserInterface(true);
    }, 1500);
}

function handleRegister() {
    const name = document.getElementById('registerName').value;
    const email = document.getElementById('registerEmail').value;
    const password = document.getElementById('registerPassword').value;
    
    if (!name || !email || !password) {
        showNotification('Please fill in all fields', 'error');
        return;
    }
    
    if (password.length < 6) {
        showNotification('Password must be at least 6 characters', 'error');
        return;
    }
    
    // Simulate registration
    showNotification('Creating account...', 'info');
    
    setTimeout(() => {
        showNotification('Account created successfully!', 'success');
        bootstrap.Modal.getInstance(document.getElementById('registerModal')).hide();
        updateUserInterface(true);
    }, 1500);
}

// Movie card functionality
function initializeMovieCards() {
    const movieCards = document.querySelectorAll('.movie-card');
    const playButton = document.querySelector('.play-btn');
    
    // Add click functionality to movie cards
    movieCards.forEach(card => {
        card.addEventListener('click', function() {
            const movieTitle = this.querySelector('h6').textContent;
            openMovieDetails(movieTitle);
        });
    });
    
    // Add click functionality to play button
    if (playButton) {
        playButton.addEventListener('click', function() {
            openMediaPlayer('movie');
        });
    }
    
    // Add click functionality to trending movies
    const trendingMovies = document.querySelectorAll('.trending-movie-item');
    trendingMovies.forEach(movie => {
        movie.addEventListener('click', function() {
            const movieTitle = this.querySelector('h6').textContent;
            openMovieDetails(movieTitle);
        });
    });
}

function openMovieDetails(movieTitle) {
    showNotification(`Opening details for "${movieTitle}"`, 'info');
    
    // In a real application, this would open a movie details modal or page
    setTimeout(() => {
        showNotification(`"${movieTitle}" details loaded`, 'success');
    }, 500);
}

// Genre filter functionality
function initializeGenreFilters() {
    const genreButtons = document.querySelectorAll('.genre-btn');
    
    genreButtons.forEach(button => {
        button.addEventListener('click', function() {
            // Remove active class from all buttons
            genreButtons.forEach(btn => {
                btn.classList.remove('btn-warning');
                btn.classList.add('btn-outline-warning');
            });
            
            // Add active class to clicked button
            this.classList.remove('btn-outline-warning');
            this.classList.add('btn-warning');
            
            const genre = this.textContent.trim();
            filterMoviesByGenre(genre);
        });
    });
}

function filterMoviesByGenre(genre) {
    if (genre === 'MORE') {
        showNotification('Opening more genres...', 'info');
        return;
    }
    
    showNotification(`Filtering movies by ${genre}...`, 'info');
    
    // In a real application, this would filter the movie grid
    setTimeout(() => {
        showNotification(`Showing ${genre} movies`, 'success');
    }, 500);
}

// Media player functionality
function initializeMediaPlayer() {
    // Create media player modal if it doesn't exist
    if (!document.getElementById('mediaPlayerModal')) {
        createMediaPlayerModal();
    }
}

function createMediaPlayerModal() {
    const modalHTML = `
        <div class="modal fade" id="mediaPlayerModal" tabindex="-1">
            <div class="modal-dialog modal-lg">
                <div class="modal-content bg-dark">
                    <div class="modal-header">
                        <h5 class="modal-title">Media Player</h5>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <div class="media-player-container">
                            <video id="mediaPlayer" class="w-100" controls>
                                <source src="" type="video/mp4">
                                Your browser does not support the video tag.
                            </video>
                            <div class="audio-player mt-3" id="audioPlayer" style="display: none;">
                                <audio controls class="w-100">
                                    <source src="" type="audio/mpeg">
                                    Your browser does not support the audio tag.
                                </audio>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    `;
    
    document.body.insertAdjacentHTML('beforeend', modalHTML);
}

function openMediaPlayer(type) {
    const modal = new bootstrap.Modal(document.getElementById('mediaPlayerModal'));
    const video = document.getElementById('mediaPlayer');
    const audio = document.querySelector('#audioPlayer audio');
    
    if (type === 'movie' || type === 'trailer') {
        video.style.display = 'block';
        audio.style.display = 'none';
        video.src = 'https://sample-videos.com/zip/10/mp4/SampleVideo_1280x720_1mb.mp4';
        document.querySelector('#mediaPlayerModal .modal-title').textContent = 'Marvel Avengers: Endgame';
    } else if (type === 'music') {
        video.style.display = 'none';
        audio.style.display = 'block';
        audio.src = 'https://www.soundjay.com/misc/sounds/bell-ringing-05.wav';
        document.querySelector('#mediaPlayerModal .modal-title').textContent = 'Music Player';
    }
    
    modal.show();
}

// Animation functionality
function initializeAnimations() {
    // Intersection Observer for fade-in animations
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };
    
    const observer = new IntersectionObserver(function(entries) {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('fade-in-up');
            }
        });
    }, observerOptions);
    
    // Observe all cards and sections
    const elementsToAnimate = document.querySelectorAll('.product-card, .news-card, .category-card, section');
    elementsToAnimate.forEach(el => observer.observe(el));
}

// Notification system
function showNotification(message, type = 'info') {
    // Remove existing notifications
    const existingNotifications = document.querySelectorAll('.notification');
    existingNotifications.forEach(notification => notification.remove());
    
    const notification = document.createElement('div');
    notification.className = `notification alert alert-${type === 'error' ? 'danger' : type} alert-dismissible fade show`;
    notification.style.cssText = `
        position: fixed;
        top: 100px;
        right: 20px;
        z-index: 9999;
        min-width: 300px;
        box-shadow: 0 5px 15px rgba(0,0,0,0.3);
    `;
    
    notification.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    document.body.appendChild(notification);
    
    // Auto remove after 5 seconds
    setTimeout(() => {
        if (notification.parentNode) {
            notification.remove();
        }
    }, 5000);
}

// User interface updates
function updateUserInterface(isLoggedIn) {
    const accountDropdown = document.querySelector('.dropdown-toggle');
    const dropdownMenu = document.querySelector('.dropdown-menu');
    
    if (isLoggedIn) {
        accountDropdown.innerHTML = '<i class="fas fa-user"></i> My Account';
        dropdownMenu.innerHTML = `
            <li><a class="dropdown-item" href="#profile"><i class="fas fa-user"></i> Profile</a></li>
            <li><a class="dropdown-item" href="#orders"><i class="fas fa-shopping-bag"></i> Orders</a></li>
            <li><a class="dropdown-item" href="#collection"><i class="fas fa-heart"></i> Collection</a></li>
            <li><hr class="dropdown-divider"></li>
            <li><a class="dropdown-item" href="#cart"><i class="fas fa-shopping-cart"></i> Cart</a></li>
            <li><hr class="dropdown-divider"></li>
            <li><a class="dropdown-item" href="#" onclick="logout()"><i class="fas fa-sign-out-alt"></i> Logout</a></li>
        `;
        
        // Show admin links in sidebar
        const adminLinks = document.querySelectorAll('#adminLink');
        adminLinks.forEach(link => {
            link.style.display = 'block';
        });
    } else {
        // Hide admin links when logged out
        const adminLinks = document.querySelectorAll('#adminLink');
        adminLinks.forEach(link => {
            link.style.display = 'none';
        });
    }
}

function logout() {
    showNotification('Logged out successfully', 'info');
    updateUserInterface(false);
    
    // Reset dropdown
    const accountDropdown = document.querySelector('.dropdown-toggle');
    const dropdownMenu = document.querySelector('.dropdown-menu');
    accountDropdown.innerHTML = '<i class="fas fa-user"></i> Account';
    dropdownMenu.innerHTML = `
        <li><a class="dropdown-item" href="#" data-bs-toggle="modal" data-bs-target="#loginModal">Login</a></li>
        <li><a class="dropdown-item" href="#" data-bs-toggle="modal" data-bs-target="#registerModal">Register</a></li>
        <li><hr class="dropdown-divider"></li>
        <li><a class="dropdown-item" href="#cart"><i class="fas fa-shopping-cart"></i> Cart</a></li>
    `;
}

// Category browsing
function browseCategory(category) {
    showNotification(`Browsing ${category}...`, 'info');
    
    // In a real application, this would filter products
    setTimeout(() => {
        showNotification(`Showing ${category} products`, 'success');
    }, 500);
}

// Add event listeners for category buttons
document.addEventListener('DOMContentLoaded', function() {
    const categoryButtons = document.querySelectorAll('.category-card .btn');
    categoryButtons.forEach(button => {
        button.addEventListener('click', function() {
            const category = this.closest('.category-card').querySelector('h4').textContent;
            browseCategory(category);
        });
    });
});

// Rating system
function rateProduct(productId, rating) {
    showNotification(`Rated ${rating} stars`, 'success');
    
    // In a real application, this would save the rating
    console.log(`Product ${productId} rated ${rating} stars`);
}

// Download functionality
function downloadContent(contentId, type) {
    showNotification(`Downloading ${type}...`, 'info');
    
    // Simulate download
    setTimeout(() => {
        showNotification(`${type} downloaded successfully!`, 'success');
    }, 2000);
}

// Forum functionality
function openForum() {
    showNotification('Opening forum...', 'info');
    
    // In a real application, this would navigate to forum
    setTimeout(() => {
        showNotification('Forum opened', 'success');
    }, 500);
}

// Feedback system
function submitFeedback() {
    const feedbackModal = document.createElement('div');
    feedbackModal.className = 'modal fade';
    feedbackModal.innerHTML = `
        <div class="modal-dialog">
            <div class="modal-content bg-dark">
                <div class="modal-header">
                    <h5 class="modal-title">Send Feedback</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <form id="feedbackForm">
                        <div class="mb-3">
                            <label for="feedbackSubject" class="form-label">Subject</label>
                            <input type="text" class="form-control" id="feedbackSubject" required>
                        </div>
                        <div class="mb-3">
                            <label for="feedbackMessage" class="form-label">Message</label>
                            <textarea class="form-control" id="feedbackMessage" rows="5" required></textarea>
                        </div>
                        <button type="submit" class="btn btn-success">Send Feedback</button>
                    </form>
                </div>
            </div>
        </div>
    `;
    
    document.body.appendChild(feedbackModal);
    
    const modal = new bootstrap.Modal(feedbackModal);
    modal.show();
    
    document.getElementById('feedbackForm').addEventListener('submit', function(e) {
        e.preventDefault();
        showNotification('Feedback sent successfully!', 'success');
        modal.hide();
        feedbackModal.remove();
    });
}

// Initialize tooltips
document.addEventListener('DOMContentLoaded', function() {
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
});

// Lazy loading for images
function initializeLazyLoading() {
    const images = document.querySelectorAll('img[data-src]');
    const imageObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const img = entry.target;
                img.src = img.dataset.src;
                img.classList.remove('lazy');
                imageObserver.unobserve(img);
            }
        });
    });
    
    images.forEach(img => imageObserver.observe(img));
}

// Initialize lazy loading when DOM is ready
document.addEventListener('DOMContentLoaded', initializeLazyLoading);

// Add to cart functionality
function addToCart(productName) {
    showNotification(`Added "${productName}" to cart`, 'success');
    
    // In a real application, this would make an API call to add to cart
    console.log(`Added ${productName} to cart`);
}

// Apply filters functionality
function applyFilters() {
    showNotification('Applying filters...', 'info');
    
    setTimeout(() => {
        showNotification('Filters applied successfully', 'success');
    }, 500);
}

function applyMovieFilters() {
    showNotification('Applying movie filters...', 'info');
    
    setTimeout(() => {
        showNotification('Movie filters applied successfully', 'success');
    }, 500);
}

function applyGameFilters() {
    showNotification('Applying game filters...', 'info');
    
    setTimeout(() => {
        showNotification('Game filters applied successfully', 'success');
    }, 500);
}

// Forum functionality
function showForumCategory(category) {
    showNotification(`Showing ${category} forum topics`, 'info');
}

function filterTopics(category) {
    showNotification(`Filtering topics by ${category}`, 'info');
}

function openTopic(topicId) {
    showNotification(`Opening topic: ${topicId}`, 'info');
}

function createTopic() {
    showNotification('Topic created successfully!', 'success');
}
