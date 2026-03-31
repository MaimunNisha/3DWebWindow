let currentPage = 1;
let searchTerm = '';

document.addEventListener('DOMContentLoaded', () => loadCategories());

async function loadCategories(page = 1) {
    currentPage = page;
    const url = `/api/itemcategory?search=${encodeURIComponent(searchTerm)}&page=${page}&pageSize=5`;

    try {
        const res = await fetch(url);
        if (res.status === 401) { window.location.href = '/'; return; }
        const data = await res.json();
        renderTable(data.data);
        renderPagination(data.currentPage, data.totalPages);
        document.getElementById('pageInfo').textContent =
            `Page ${data.currentPage} of ${data.totalPages}`;
    } catch {
        showToast('Error loading data', 'error');
    }
}

function renderTable(rows) {
    const tbody = document.getElementById('categoryBody');
    if (!rows.length) {
        tbody.innerHTML = '<tr><td colspan="5" class="text-center text-muted py-3">No records found</td></tr>';
        return;
    }
    tbody.innerHTML = rows.map(r => `
        <tr>
            <td><strong>${escHtml(r.itemCategory)}</strong></td>
            <td>${escHtml(r.prefix || '')}</td>
            <td>${escHtml(r.entryBy || '')}</td>
            <td>${formatDate(r.entryDate)}</td>
            <td class="text-center">
                <button class="btn btn-sm btn-outline-primary me-1"
                        onclick="startEdit(${r.categoryId},'${escJs(r.itemCategory)}','${escJs(r.prefix || '')}')">
                    <i class="fa fa-edit"></i>
                </button>
                <button class="btn btn-sm btn-outline-danger"
                        onclick="deleteCategory(${r.categoryId})">
                    <i class="fa fa-trash"></i>
                </button>
            </td>
        </tr>`).join('');
}

function renderPagination(current, total) {
    const div = document.getElementById('pagination');
    let html = '';
    if (current > 1)
        html += `<a class="btn btn-sm btn-outline-primary" onclick="loadCategories(${current - 1})">Prev</a> `;
    for (let i = 1; i <= total; i++)
        html += `<a class="btn btn-sm ${i === current ? 'btn-primary' : 'btn-outline-primary'}"
                    onclick="loadCategories(${i})">${i}</a> `;
    if (current < total)
        html += `<a class="btn btn-sm btn-outline-primary" onclick="loadCategories(${current + 1})">Next</a>`;
    div.innerHTML = html;
}

// CRUD 

async function saveCategory() {
    const itemCategory = document.getElementById('ItemCategory').value.trim();
    const prefix = document.getElementById('Prefix').value.trim();

    if (!itemCategory) { showToast('Item Category is required!', 'error'); return; }

    const res = await fetch('/api/itemcategory', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ itemCategory, prefix })
    });
    const data = await res.json();

    if (res.ok) {
        showToast(data.message, 'success');
        resetForm();
        loadCategories(currentPage);
    } else {
        showToast(data.message, 'error');
    }
}

async function updateCategory() {
    const id = document.getElementById('editCategoryId').value;
    const itemCategory = document.getElementById('editItemCategory').value.trim();
    const prefix = document.getElementById('editPrefix').value.trim();

    if (!itemCategory) { showToast('Item Category is required!', 'error'); return; }

    const res = await fetch(`/api/itemcategory/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ itemCategory, prefix })
    });
    const data = await res.json();

    if (res.ok) {
        showToast(data.message, 'success');
        cancelEdit();
        loadCategories(currentPage);
    } else {
        showToast(data.message, 'error');
    }
}

async function deleteCategory(id) {
    if (!confirm('Are you sure you want to delete this category?')) return;

    const res = await fetch(`/api/itemcategory/${id}`, { method: 'DELETE' });
    const data = await res.json();

    if (res.ok) {
        showToast(data.message, 'success');
        loadCategories(currentPage);
    } else {
        showToast(data.message, 'error');
    }
}

// UI helpers 

function startEdit(id, category, prefix) {
    document.getElementById('addForm').style.display = 'none';
    document.getElementById('editForm').style.display = 'block';
    document.getElementById('editCategoryId').value = id;
    document.getElementById('editItemCategory').value = category;
    document.getElementById('editPrefix').value = prefix;
}

function cancelEdit() {
    document.getElementById('editForm').style.display = 'none';
    document.getElementById('addForm').style.display = 'block';
}

function resetForm() {
    document.getElementById('ItemCategory').value = '';
    document.getElementById('Prefix').value = '';
}

let searchTimer;
function searchCategories() {
    clearTimeout(searchTimer);
    searchTimer = setTimeout(() => {
        searchTerm = document.getElementById('searchBox').value.trim();
        loadCategories(1);
    }, 400);
}

// Utilities 

function escHtml(str) {
    return String(str)
        .replace(/&/g, '&amp;').replace(/</g, '&lt;')
        .replace(/>/g, '&gt;').replace(/"/g, '&quot;');
}

function escJs(str) {
    return String(str).replace(/'/g, "\\'").replace(/\\/g, '\\\\');
}

function formatDate(d) {
    if (!d) return '-';
    const dt = new Date(d);
    return dt.toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
}

function showToast(message, type = 'success') {
    if (typeof window.showToast === 'function') {
        window.showToast(message, type);
    } else {
        alert(message);
    }
}