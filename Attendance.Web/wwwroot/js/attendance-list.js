// Check authentication on page load
async function init() {
    const isAuth = await checkAuth();
    if (!isAuth) {
        window.location.href = 'index.html';
        return;
    }

    loadAttendance();
}

// Load attendance records
async function loadAttendance(filters = {}) {
    try {
        let url = API_ENDPOINTS.attendanceList;
        const params = new URLSearchParams();

        if (filters.studentNumber) params.append('studentNumber', filters.studentNumber);
        if (filters.from) params.append('from', filters.from);
        if (filters.to) params.append('to', filters.to);

        if (params.toString()) {
            url += '?' + params.toString();
        }

        console.log('Loading attendance from:', url);
        const result = await apiCall(url);
        console.log('Full API Response:', result);

        if (result.ok) {
            let data = null;

            // Handle the API response structure
            if (result.data && result.data.data && Array.isArray(result.data.data)) {
                data = result.data.data;
            } else if (result.data && Array.isArray(result.data)) {
                data = result.data;
            }

            console.log('Extracted data:', data);

            if (data && Array.isArray(data)) {
                displayAttendance(data);
            } else {
                console.warn('No valid data array found in response');
                showNoDataMessage('No attendance records found');
            }
        } else {
            console.error('API call failed:', result.data);
            showErrorMessage(`Failed to load data: ${result.data?.message || 'Unknown error'}`);
        }
    } catch (error) {
        console.error('Error loading attendance:', error);
        showErrorMessage('Network error loading data');
    }
}

// Helper functions for messages
function showNoDataMessage(message) {
    document.getElementById('attendanceTableBody').innerHTML = `
        <tr>
            <td colspan="4" style="text-align: center; color: #f59e0b;">
                ${message}
            </td>
        </tr>
    `;
}

function showErrorMessage(message) {
    document.getElementById('attendanceTableBody').innerHTML = `
        <tr>
            <td colspan="4" style="text-align: center; color: #ef4444;">
                ${message}
            </td>
        </tr>
    `;
}

// Display attendance records
function displayAttendance(records) {
    const tbody = document.getElementById('attendanceTableBody');

    if (!Array.isArray(records)) {
        console.error('Records is not an array:', records);
        tbody.innerHTML = `
            <tr>
                <td colspan="4" style="text-align: center; color: #ef4444;">
                    Invalid data format received
                </td>
            </tr>
        `;
        return;
    }

    if (records.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="4">
                    <div class="empty-state">
                        <p>No attendance records found</p>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    tbody.innerHTML = records.map(record => {
        const studentNumber = record.student?.studentNumber || '-';
        const studentName = record.student?.fullName || '-';
        const recordedAt = record.timestamp || record.recordedAt;

        return `
            <tr>
                <td>${escapeHtml(studentNumber)}</td>
                <td>${escapeHtml(studentName)}</td>
                <td>${recordedAt ? formatDate(recordedAt) : 'Invalid Date'}</td>
                <td>
                    <span class="badge badge-approved">Present</span>
                </td>
            </tr>
        `;
    }).join('');
}

// Helper function to escape HTML
function escapeHtml(unsafe) {
    if (unsafe === null || unsafe === undefined) return '-';
    return unsafe
        .toString()
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#039;");
}

// Format date function
function formatDate(dateString) {
    if (!dateString) return 'Invalid Date';

    try {
        const date = new Date(dateString);
        if (isNaN(date.getTime())) return 'Invalid Date';

        return date.toLocaleDateString('en-US', {
            year: 'numeric',
            month: 'short',
            day: 'numeric',
            hour: '2-digit',
            minute: '2-digit'
        });
    } catch (error) {
        console.error('Error formatting date:', error);
        return 'Invalid Date';
    }
}

// Apply filters
document.getElementById('applyFilters').addEventListener('click', () => {
    const filters = {
        studentNumber: document.getElementById('filterStudentNumber').value.trim(),
        from: document.getElementById('filterDateFrom').value,
        to: document.getElementById('filterDateTo').value
    };

    loadAttendance(filters);
});

// Reset filters
document.getElementById('resetFilters').addEventListener('click', () => {
    document.getElementById('filterStudentNumber').value = '';
    document.getElementById('filterDateFrom').value = '';
    document.getElementById('filterDateTo').value = '';
    loadAttendance();
});

// Logout
document.getElementById('logoutBtn').addEventListener('click', async (e) => {
    e.preventDefault();
    await apiCall(API_ENDPOINTS.instructorLogout, { method: 'POST' });
    window.location.href = 'index.html';
});

// Initialize
init();