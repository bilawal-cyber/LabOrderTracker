const API_BASE = 'https://localhost:7027/api';

const today = new Date().toISOString().split('T')[0];
document.getElementById('collectionDate').min = today;

// Field helpers
function getField(id) {
  return document.getElementById(id);
}

function showError(fieldId, msg) {
  const input = getField(fieldId);
  const err = getField('err-' + fieldId);
  if (input) input.classList.add('has-error');
  if (err) { err.textContent = msg; err.classList.add('visible'); }
}

function clearError(fieldId) {
  const input = getField(fieldId);
  const err = getField('err-' + fieldId);
  if (input) input.classList.remove('has-error');
  if (err) { err.textContent = ''; err.classList.remove('visible'); }
}

function clearAllErrors() {
  ['patientName', 'testType', 'priority', 'collectionDate'].forEach(clearError);
  const ne = getField('network-error');
  ne.textContent = '';
  ne.classList.remove('visible');
}

// Client-side validation
function validateForm() {
  clearAllErrors();
  let valid = true;

  const name = getField('patientName').value.trim();
  const test = getField('testType').value;
  const date = getField('collectionDate').value;

  if (!name) { showError('patientName', 'Patient name is required.'); valid = false; }
  if (!test) { showError('testType', 'Test type is required.'); valid = false; }
  if (!date) {
    showError('collectionDate', 'Collection date is required.'); valid = false;
  } else if (date < today) {
    showError('collectionDate', 'Collection date must not be in the past.'); valid = false;
  }

  return valid;
}

// Loading state
function setLoading(on) {
  const btn = getField('submitBtn');
  const spinner = getField('spinner');
  const label = getField('submitLabel');
  btn.disabled = on;
  spinner.style.display = on ? 'block' : 'none';
  label.textContent = on ? 'Submitting...' : 'Submit order';
}

// Submit
async function submitOrder() {
  if (!validateForm()) return;

  const payload = {
    patientName: getField('patientName').value.trim(),
    testType: getField('testType').value,
    priority: document.querySelector('input[name="priority"]:checked').value,
    collectionDate: getField('collectionDate').value
  };

  setLoading(true);

  try {
    const res = await fetch(`${API_BASE}/orders`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });

    const json = await res.json();

    if (!res.ok) {
      if (json.errors) {
        const map = {
          patientname:    'patientName',
          testtype:       'testType',
          priority:       'priority',
          collectiondate: 'collectionDate'
        };
        Object.entries(json.errors).forEach(([key, msgs]) => {
          const fieldId = map[key.toLowerCase()];
          if (fieldId) showError(fieldId, msgs[0]);
        });
      } else {
        showNetworkError('Server returned an error. Please try again.');
      }
      return;
    }

    resetForm();
    showToast();
    await loadOrders();

  } catch (err) {
    showNetworkError('Unable to reach the server. Check your connection and try again.');
  } finally {
    setLoading(false);
  }
}

function showNetworkError(msg) {
  const el = getField('network-error');
  el.textContent = msg;
  el.classList.add('visible');
}

function resetForm() {
  getField('patientName').value = '';
  getField('testType').value = '';
  getField('collectionDate').value = '';
  document.getElementById('priority-routine').checked = true;
  clearAllErrors();
}

// Toast
function showToast() {
  const t = getField('toast');
  t.classList.add('show');
  setTimeout(() => t.classList.remove('show'), 2500);
}

// Load & render orders
async function loadOrders() {
  try {
    const res = await fetch(`${API_BASE}/orders`);
    const json = await res.json();
    renderOrders(json.data || []);
  } catch {
    // Silent — don't overwrite form errors with list error
  }
}

function renderOrders(orders) {
  const container = getField('ordersContainer');
  const badge = getField('countBadge');
  badge.textContent = `${orders.length} order${orders.length !== 1 ? 's' : ''}`;

  if (orders.length === 0) {
    container.innerHTML = '<div class="empty-state">No orders yet. Submit one above.</div>';
    return;
  }

  const rows = orders.map(o => {
    const isStat = o.priority === 'STAT';
    const date = new Date(o.collectionDate).toLocaleDateString('en-GB', {
      day: '2-digit', month: 'short', year: 'numeric'
    });
    const priorityBadge = isStat
      ? '<span class="badge badge-stat">STAT</span>'
      : '<span class="badge badge-routine">Routine</span>';

    return `
      <tr class="${isStat ? 'stat-row' : ''}">
        <td>${escHtml(o.patientName)}</td>
        <td>${escHtml(o.testType)}</td>
        <td>${priorityBadge}</td>
        <td>${date}</td>
      </tr>`;
  }).join('');

  container.innerHTML = `
    <div class="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Patient</th>
            <th>Test</th>
            <th>Priority</th>
            <th>Collection date</th>
          </tr>
        </thead>
        <tbody>${rows}</tbody>
      </table>
    </div>`;
}

function escHtml(str) {
  return String(str)
    .replace(/&/g, '&amp;').replace(/</g, '&lt;')
    .replace(/>/g, '&gt;').replace(/"/g, '&quot;');
}

// Init
loadOrders();
