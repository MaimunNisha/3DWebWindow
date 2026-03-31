let currentPage = 1;
let searchTerm = '';

document.addEventListener('DOMContentLoaded', async () => {
    await loadCategories();   // Fill Category Dropdown
    await loadItems();        // Load Items Grid
});

//LOAD CATEGORIES FOR DROPDOWN 
async function loadCategories() {
    try {
        const res = await fetch('/api/item/categories');
        if (res.status === 401) {
            window.location.href = '/';
            return;
        }
        const cats = await res.json();

        const html = cats.map(c =>
            `<option value="${c.categoryId}">${escHtml(c.itemCategory)}</option>`
        ).join('');

        document.getElementById('CategoryId').innerHTML =
            '<option value="">-- Select Category --</option>' + html;

        document.getElementById('editCategoryId').innerHTML = html;
    } catch (err) {
        console.error(err);
        showToast('Failed to load categories', 'error');
    }
}

// LOAD ITEMS GRID 
async function loadItems(page = 1) {
    currentPage = page;
    const url = `/api/item?search=${encodeURIComponent(searchTerm)}&page=${page}&pageSize=5`;

    try {
        const res = await fetch(url);
        if (res.status === 401) {
            window.location.href = '/';
            return;
        }
        const data = await res.json();

        renderTable(data.data || []);
        renderPagination(data.currentPage, data.totalPages);

        document.getElementById('pageInfo').textContent =
            `Page ${data.currentPage} of ${data.totalPages}`;
    } catch (err) {
        console.error(err);
        showToast('Error loading items', 'error');
    }
}

function renderTable(rows) {
    const tbody = document.getElementById('itemBody');

    if (!rows.length) {
        tbody.innerHTML = `<tr><td colspan="6" class="text-center text-muted py-4">No records found</td></tr>`;
        return;
    }

    tbody.innerHTML = rows.map(r => `
        <tr>
            <td><strong>${escHtml(r.categoryName || '')}</strong></td>
            <td>${escHtml(r.itemDescription)}</td>
            <td class="text-end fw-bold">${parseFloat(r.stock).toFixed(2)}</td>
            <td>${r.stockDate ? formatDate(r.stockDate) : '-'}</td>
            <td>${escHtml(r.remarks || '')}</td>
            <td class="text-center">
                <button class="btn btn-sm btn-outline-primary me-1" 
                    onclick="startEdit(${r.itemId}, ${r.categoryId}, '${escJs(r.itemDescription)}', 
                             ${r.stock}, '${r.stockDate ? r.stockDate.substring(0, 10) : ''}', 
                             '${escJs(r.remarks || '')}')">
                    <i class="fa fa-edit"></i>
                </button>
                <button class="btn btn-sm btn-outline-danger" 
                    onclick="deleteItem(${r.itemId})">
                    <i class="fa fa-trash"></i>
                </button>
            </td>
        </tr>
    `).join('');
}

function renderPagination(current, total) {
    const div = document.getElementById('pagination');
    let html = '';

    if (current > 1)
        html += `<a class="btn btn-sm btn-outline-primary me-1" onclick="loadItems(${current - 1})">Prev</a>`;

    for (let i = 1; i <= total; i++) {
        html += `<a class="btn btn-sm ${i === current ? 'btn-primary' : 'btn-outline-primary'} me-1" 
                    onclick="loadItems(${i})">${i}</a>`;
    }

    if (current < total)
        html += `<a class="btn btn-sm btn-outline-primary ms-1" onclick="loadItems(${current + 1})">Next</a>`;

    div.innerHTML = html;
}

// CRUD 
async function saveItem() {
    const body = {
        categoryId: document.getElementById('CategoryId').value,
        itemDescription: document.getElementById('ItemDescription').value.trim(),
        stock: parseFloat(document.getElementById('Stock').value) || 0,
        stockDate: document.getElementById('StockDate').value || null,
        remarks: document.getElementById('Remarks').value.trim()
    };

    if (!body.categoryId) return showToast('Please select a category!', 'error');
    if (!body.itemDescription) return showToast('Item Description is required!', 'error');

    try {
        const res = await fetch('/api/item', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(body)
        });

        const data = await res.json();

        if (res.ok) {
            showToast('Item added successfully!', 'success');
            resetItemForm();
            loadItems(1);        
        } else {
            showToast(data.message || 'Failed to save item', 'error');
        }
    } catch (err) {
        showToast('Network error! Please try again.', 'error');
    }
}

async function updateItem() {
    const id = document.getElementById('editItemId').value;
    const body = {
        categoryId: document.getElementById('editCategoryId').value,
        itemDescription: document.getElementById('editItemDescription').value.trim(),
        stock: parseFloat(document.getElementById('editStock').value) || 0,
        stockDate: document.getElementById('editStockDate').value || null,
        remarks: document.getElementById('editRemarks').value.trim()
    };

    try {
        const res = await fetch(`/api/item/${id}`, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(body)
        });

        const data = await res.json();

        if (res.ok) {
            showToast('Item updated successfully!', 'success');
            cancelItemEdit();
            loadItems(currentPage);
        } else {
            showToast(data.message || 'Update failed', 'error');
        }
    } catch (err) {
        showToast('Network error during update', 'error');
    }
}

async function deleteItem(id) {
    if (!confirm('Are you sure you want to delete this item?')) return;

    try {
        const res = await fetch(`/api/item/${id}`, { method: 'DELETE' });
        const data = await res.json();

        if (res.ok) {
            showToast('Item deleted successfully!', 'success');
            loadItems(currentPage);
        } else {
            showToast(data.message || 'Delete failed', 'error');
        }
    } catch (err) {
        showToast('Network error during delete', 'error');
    }
}

// UI FUNCTIONS 
function startEdit(id, catId, desc, stock, stockDate, remarks) {
    document.getElementById('addForm').style.display = 'none';
    document.getElementById('editForm').style.display = 'block';

    document.getElementById('editItemId').value = id;
    document.getElementById('editCategoryId').value = catId;
    document.getElementById('editItemDescription').value = desc;
    document.getElementById('editStock').value = stock;
    document.getElementById('editStockDate').value = stockDate || '';
    document.getElementById('editRemarks').value = remarks || '';
}

function cancelItemEdit() {
    document.getElementById('editForm').style.display = 'none';
    document.getElementById('addForm').style.display = 'block';
}

function resetItemForm() {
    document.getElementById('CategoryId').value = '';
    document.getElementById('ItemDescription').value = '';
    document.getElementById('Stock').value = '';
    document.getElementById('StockDate').value = '';
    document.getElementById('Remarks').value = '';
}

let searchTimer;
function searchItems() {
    clearTimeout(searchTimer);
    searchTimer = setTimeout(() => {
        searchTerm = document.getElementById('searchBox').value.trim();
        loadItems(1);
    }, 400);
}

function escHtml(str) {
    return String(str || '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

function escJs(str) {
    return String(str || '').replace(/\\/g, '\\\\').replace(/'/g, "\\'");
}

function formatDate(d) {
    if (!d) return '-';
    return new Date(d).toLocaleDateString('en-GB', {
        day: '2-digit',
        month: 'short',
        year: 'numeric'
    });
}