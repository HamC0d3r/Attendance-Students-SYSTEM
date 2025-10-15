// Check authentication on page load
async function init() {
    const isAuth = await checkAuth();
    if (!isAuth) {
        window.location.href = 'index.html';
        return;
    }

    loadPendingDevices();
}

// Load pending devices
async function loadPendingDevices() {
    const result = await apiCall(API_ENDPOINTS.devicePending);

    if (result.ok && result.data.data) {
        displayDevices(result.data.data);
    } else {
        document.getElementById('devicesTableBody').innerHTML = `
            <tr>
                <td colspan="4" style="text-align: center; color: #ef4444;">
                    Failed to load data
                </td>
            </tr>
        `;
    }
}

// Display pending devices
function displayDevices(devices) {
    const tbody = document.getElementById('devicesTableBody');

    if (devices.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="4">
                    <div class="empty-state">
                        <p>✓ No pending devices</p>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    tbody.innerHTML = devices.map(device => `
        <tr>
            <td>${device.studentId}</td>
            <td style="font-family: monospace; font-size: 12px;">${device.deviceFingerprint.substring(0, 30)}...</td>
            <td>${formatDate(device.boundAt)}</td>
            <td>
                <button class="btn btn-success" style="padding: 8px 20px; font-size: 14px;" 
                        onclick="approveDevice(${device.deviceBindingId})">
                    Approve
                </button>
            </td>
        </tr>
    `).join('');
}

// Approve device
async function approveDevice(bindingId) {
    if (!confirm('Do you want to approve this device?')) return;

    const result = await apiCall(API_ENDPOINTS.deviceApprove(bindingId), {
        method: 'POST'
    });

    if (result.ok) {
        showAlert('alert', 'Device approved successfully', 'success');
        loadPendingDevices();
    } else {
        const message = result.data?.message || 'Failed to approve device';
        showAlert('alert', message, 'danger');
    }
}

// Make approveDevice available globally
window.approveDevice = approveDevice;

// Logout
document.getElementById('logoutBtn').addEventListener('click', async (e) => {
    e.preventDefault();
    await apiCall(API_ENDPOINTS.instructorLogout, { method: 'POST' });
    window.location.href = 'index.html';
});

// Initialize
init();