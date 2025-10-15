// API Base Configuration
const API_BASE_URL = 'http://192.168.8.105:5003/api';

// API Endpoints
const API_ENDPOINTS = {
    // Instructor
    instructorLogin: `${API_BASE_URL}/instructor/login`,
    instructorLogout: `${API_BASE_URL}/instructor/logout`,
    instructorProfile: `${API_BASE_URL}/instructor/profile`,

    // Session
    sessionStart: `${API_BASE_URL}/session/start`,
    sessionEnd: (id) => `${API_BASE_URL}/session/end/${id}`,
    sessionActive: `${API_BASE_URL}/session/active`,
    sessionList: `${API_BASE_URL}/session/list`,

    // Student
    studentList: `${API_BASE_URL}/student/list`,
    studentAdd: `${API_BASE_URL}/student/add`,

    // Attendance
    attendanceRecord: `${API_BASE_URL}/attendance/record`,
    attendanceList: `${API_BASE_URL}/attendance/list`,
    attendanceStats: `${API_BASE_URL}/attendance/stats`,

    // Device
    deviceRegister: `${API_BASE_URL}/device/register`,
    deviceCheck: `${API_BASE_URL}/device/check`,
    deviceApprove: (id) => `${API_BASE_URL}/device/approve/${id}`,
    devicePending: `${API_BASE_URL}/device/pending`
};

// Helper function to make API calls
async function apiCall(url, options = {}) {
    try {
        const defaultOptions = {
            credentials: 'include', // Important for session cookies
            headers: {
                ...options.headers
            }
        };

        const response = await fetch(url, { ...defaultOptions, ...options });

        // Handle different response types
        const contentType = response.headers.get('content-type');
        let data;

        if (contentType && contentType.includes('application/json')) {
            data = await response.json();
        } else {
            data = await response.text();
        }

        return {
            ok: response.ok,
            status: response.status,
            data: data
        };
    } catch (error) {
        console.error('API Call Error:', error);
        return {
            ok: false,
            status: 0,
            data: { status: 'error', message: 'Failed to connect to server' }
        };
    }
}

// Device Fingerprinting
function getDeviceFingerprint() {
    const canvas = document.createElement('canvas');
    const ctx = canvas.getContext('2d');
    ctx.textBaseline = 'top';
    ctx.font = '14px Arial';
    ctx.fillText('fingerprint', 2, 2);

    const fingerprint = [
        navigator.userAgent,
        navigator.language,
        screen.colorDepth,
        screen.width + 'x' + screen.height,
        new Date().getTimezoneOffset(),
        canvas.toDataURL()
    ].join('|');

    return btoa(fingerprint).substring(0, 100);
}

// Show Alert
function showAlert(elementId, message, type = 'info') {
    const alertEl = document.getElementById(elementId);
    if (!alertEl) return;

    alertEl.className = `alert alert-${type} show`;
    alertEl.textContent = message;

    setTimeout(() => {
        alertEl.classList.remove('show');
    }, 5000);
}

// Format Date
function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    });
}

// Check if instructor is logged in
async function checkAuth() {
    const result = await apiCall(API_ENDPOINTS.instructorProfile);
    return result.ok;
}