document.getElementById('loginForm').addEventListener('submit', async (e) => {
    e.preventDefault();

    const username = document.getElementById('username').value.trim();
    const password = document.getElementById('password').value;

    if (!username || !password) {
        showAlert('alert', 'Please enter all fields', 'danger');
        return;
    }

    const formData = new FormData();
    formData.append('username', username);
    formData.append('password', password);

    const result = await apiCall(API_ENDPOINTS.instructorLogin, {
        method: 'POST',
        body: formData
    });

    if (result.ok) {
        showAlert('alert', 'Login successful', 'success');
        setTimeout(() => {
            window.location.href = '../dashboard.html';
        }, 1000);
    } else {
        const message = result.data?.message || 'Login failed';
        showAlert('alert', message, 'danger');
    }
});