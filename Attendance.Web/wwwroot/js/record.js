document.getElementById('recordForm').addEventListener('submit', async (e) => {
    e.preventDefault();

    const studentNumber = document.getElementById('studentNumber').value.trim();

    if (!studentNumber) {
        showAlert('alert', 'Please enter your Student ID', 'danger');
        return;
    }

    // Get device fingerprint
    const fingerprint = getDeviceFingerprint();

    const formData = new FormData();
    formData.append('studentNumber', studentNumber);
    formData.append('fingerprint', fingerprint);

    // Show loading
    const submitBtn = e.target.querySelector('button[type="submit"]');
    const originalText = submitBtn.textContent;
    submitBtn.textContent = 'Submitting...';
    submitBtn.disabled = true;

    const result = await apiCall(API_ENDPOINTS.attendanceRecord, {
        method: 'POST',
        body: formData
    });

    // Reset button
    submitBtn.textContent = originalText;
    submitBtn.disabled = false;

    if (result.ok) {
        const data = result.data;

        if (data.status === 'Success') {
            showAlert('alert', 'Attendance recorded successfully ✓', 'success');
            document.getElementById('studentNumber').value = '';
        } else if (data.status === 'Pending') {
            showAlert('alert', 'Device registered, awaiting instructor approval ⏳', 'warning');
        } else if (data.status === 'Duplicate') {
            showAlert('alert', 'Attendance already recorded ℹ️', 'info');
        } else {
            showAlert('alert', data.message || 'Please check with your instructor', 'warning');
        }
    } else {
        const message = result.data?.message || 'Failed to record attendance';
        showAlert('alert', message, 'danger');
    }
});