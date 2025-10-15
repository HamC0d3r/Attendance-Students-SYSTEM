let currentSessionId = null;

// Check authentication on page load
async function init() {
    const isAuth = await checkAuth();
    if (!isAuth) {
        window.location.href = 'index.html';
        return;
    }

    loadActiveSession();
}

// Load active session
async function loadActiveSession() {
    const result = await apiCall(API_ENDPOINTS.sessionActive);

    if (result.ok && result.data.data) {
        const session = result.data.data;
        currentSessionId = session.attendanceSessionId;
        showActiveSession(session);
        loadStats();
    } else {
        showNoSession();
    }
}

// Show active session UI
function showActiveSession(session) {
    document.getElementById('noSession').style.display = 'none';
    document.getElementById('activeSession').style.display = 'block';
    document.getElementById('statsSection').style.display = 'block';

    const startTime = new Date(session.startTime);
    const endTime = new Date(session.endTime);

    document.getElementById('sessionInfo').innerHTML = `
        Started: ${formatDate(session.startTime)}<br>
        Ends: ${formatDate(session.endTime)}
    `;

    // Load QR code if available
    if (session.qrUrl) {
        document.getElementById('qrCodeContainer').innerHTML = `
            <img src="${session.qrUrl}" alt="QR Code">
            <p style="margin-top: 15px; color: #6b7280;">Ask students to scan this QR code</p>
        `;
    }
}

// Show no session UI
function showNoSession() {
    document.getElementById('noSession').style.display = 'block';
    document.getElementById('activeSession').style.display = 'none';
    document.getElementById('statsSection').style.display = 'none';
    currentSessionId = null;
}

// Start session
document.getElementById('startSessionForm').addEventListener('submit', async (e) => {
    e.preventDefault();

    const duration = document.getElementById('duration').value;

    const formData = new FormData();
    formData.append('durationMinutes', duration);

    const result = await apiCall(API_ENDPOINTS.sessionStart, {
        method: 'POST',
        body: formData
    });

    if (result.ok) {
        const session = result.data.session;
        const qrUrl = result.data.qrUrl;

        showAlert('alert', 'Session started successfully', 'success');

        // Store QR URL with session
        session.qrUrl = qrUrl;
        currentSessionId = session.attendanceSessionId;

        showActiveSession(session);
        loadStats();
    } else {
        const message = result.data?.message || 'Failed to start session';
        showAlert('alert', message, 'danger');
    }
});

// End session
document.getElementById('endSessionBtn').addEventListener('click', async () => {
    if (!currentSessionId) return;

    if (!confirm('Are you sure you want to end this session?')) return;

    const result = await apiCall(API_ENDPOINTS.sessionEnd(currentSessionId), {
        method: 'POST'
    });

    if (result.ok) {
        showAlert('alert', 'Session ended', 'success');
        showNoSession();
    } else {
        const message = result.data?.message || 'Failed to end session';
        showAlert('alert', message, 'danger');
    }
});

// Load statistics
async function loadStats() {
    if (!currentSessionId) return;

    const result = await apiCall(`${API_ENDPOINTS.attendanceStats}?sessionId=${currentSessionId}`);

    if (result.ok && result.data.data) {
        document.getElementById('presentCount').textContent = result.data.data.present;
    }
}

// Logout
document.getElementById('logoutBtn').addEventListener('click', async (e) => {
    e.preventDefault();

    const result = await apiCall(API_ENDPOINTS.instructorLogout, {
        method: 'POST'
    });

    window.location.href = 'login.html';
});

// Auto-refresh stats every 10 seconds if session is active
setInterval(() => {
    if (currentSessionId) {
        loadStats();
    }
}, 10000);

// Initialize
init();