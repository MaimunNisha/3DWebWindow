document.getElementById('loginBtn').addEventListener('click', login);
document.getElementById('password').addEventListener('keydown', e => {
    if (e.key === 'Enter') login();
});

async function login() {
    const username = document.getElementById('username').value.trim();
    const password = document.getElementById('password').value.trim();
    const errorEl = document.getElementById('errorAlert');

    if (!username || !password) {
        showError('Please enter username and password.');
        return;
    }

    try {
        const res = await fetch('/api/auth/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ username, password })
        });

        const data = await res.json();

        if (res.ok && data.success) {
            window.location.href = '/ItemCategory/Index';
        } else {
            showError(data.message || 'Login failed.');
        }
    } catch {
        showError('Server error. Please try again.');
    }
}

function showError(msg) {
    const el = document.getElementById('errorAlert');
    el.textContent = msg;
    el.classList.remove('d-none');
}