let allStudents = [];

// Check authentication on page load
async function init() {
    const isAuth = await checkAuth();
    if (!isAuth) {
        window.location.href = 'index.html';
        return;
    }

    loadStudents();
}

// Load all students
async function loadStudents() {
    const result = await apiCall(API_ENDPOINTS.studentList);

    if (result.ok && result.data.data) {
        allStudents = result.data.data;
        displayStudents(allStudents);
    } else {
        document.getElementById('studentsTableBody').innerHTML = `
            <tr>
                <td colspan="3" style="text-align: center; color: #ef4444;">
                    Failed to load data
                </td>
            </tr>
        `;
    }
}

// Display students in table
function displayStudents(students) {
    const tbody = document.getElementById('studentsTableBody');

    if (students.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="3">
                    <div class="empty-state">
                        <p>No students found</p>
                    </div>
                </td>
            </tr>
        `;
        return;
    }

    tbody.innerHTML = students.map(student => `
        <tr>
            <td>${student.studentNumber || '-'}</td>
            <td>${student.fullName || '-'}</td>
            <td>${student.email || '-'}</td>
        </tr>
    `).join('');
}

// Filter students
function filterStudents() {
    const studentId = document.getElementById('filterStudentId').value.toLowerCase().trim();
    const name = document.getElementById('filterName').value.toLowerCase().trim();

    const filtered = allStudents.filter(student => {
        const matchStudentId = !studentId || (student.studentNumber && student.studentNumber.toLowerCase().includes(studentId));
        const matchName = !name || (student.fullName && student.fullName.toLowerCase().includes(name));

        return matchStudentId && matchName;
    });

    displayStudents(filtered);
}

// Add event listeners for filters
document.getElementById('filterStudentId').addEventListener('input', filterStudents);
document.getElementById('filterName').addEventListener('input', filterStudents);

// Reset filters
document.getElementById('resetFilters').addEventListener('click', () => {
    document.getElementById('filterStudentId').value = '';
    document.getElementById('filterName').value = '';
    displayStudents(allStudents);
});

// Add student
document.getElementById('addStudentForm').addEventListener('submit', async (e) => {
    e.preventDefault();

    const studentNumber = document.getElementById('newStudentNumber').value.trim();
    const fullName = document.getElementById('newFullName').value.trim();
    const email = document.getElementById('newEmail').value.trim();

    const formData = new FormData();
    formData.append('studentNumber', studentNumber);
    formData.append('fullName', fullName);
    if (email) formData.append('email', email);

    const result = await apiCall(API_ENDPOINTS.studentAdd, {
        method: 'POST',
        body: formData
    });

    if (result.ok) {
        showAlert('alert', 'Student added successfully', 'success');
        document.getElementById('addStudentForm').reset();
        loadStudents();
    } else {
        const message = result.data?.message || 'Failed to add student';
        showAlert('alert', message, 'danger');
    }
});

// Logout
document.getElementById('logoutBtn').addEventListener('click', async (e) => {
    e.preventDefault();
    await apiCall(API_ENDPOINTS.instructorLogout, { method: 'POST' });
    window.location.href = 'index.html';
});

// Initialize
init();