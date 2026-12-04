const url = '/api/TodoItems';
const form = document.getElementById('todoForm');
const list = document.getElementById('taskList');
const message = document.getElementById('message');
const idInput = document.getElementById('taskId');
const titleInput = document.getElementById('title');
const completeInput = document.getElementById('isComplete');
const cancelBtn = document.getElementById('cancelBtn');
let items = [];

async function api(path = '', options = {}) {
  const response = await fetch(url + path, {
    headers: { 'Content-Type': 'application/json', ...options.headers },
    ...options
  });
  if (!response.ok) {
    let detail = 'Error HTTP ' + response.status;
    try { detail = (await response.json()).message || detail; } catch (_) {}
    throw new Error(detail);
  }
  return response.status === 204 ? null : response.json();
}

function resetForm() {
  form.reset(); idInput.value = '';
  document.getElementById('formHeading').textContent = 'Nueva tarea';
  document.getElementById('saveBtn').textContent = 'Guardar tarea';
  cancelBtn.hidden = true;
}

async function loadTasks() {
  try { items = await api(); render(); message.textContent = ''; }
  catch (error) { message.textContent = 'No se pudieron cargar tareas: ' + error.message; }
}
function render() {
  list.replaceChildren();
  if (!items.length) { const empty = document.createElement('p'); empty.textContent = 'No hay tareas. Crea la primera.'; list.append(empty); return; }
  for (const item of items) {
    const row = document.createElement('div'); row.className = 'item';
    const detail = document.createElement('div');
    const name = document.createElement('strong'); name.textContent = item.title;
    if (item.isComplete) name.className = 'done';
    const status = document.createElement('div'); status.className = 'meta'; status.textContent = item.isComplete ? 'Completada' : 'Pendiente';
    detail.append(name, status);
    const actions = document.createElement('div'); actions.className = 'item-actions';
    const edit = document.createElement('button'); edit.textContent = 'Editar'; edit.className = 'secondary';
    edit.onclick = () => { idInput.value = item.id; titleInput.value = item.title; completeInput.checked = item.isComplete; document.getElementById('formHeading').textContent = 'Editar tarea'; document.getElementById('saveBtn').textContent = 'Guardar cambios'; cancelBtn.hidden = false; titleInput.focus(); };
    const del = document.createElement('button'); del.textContent = 'Eliminar';
    del.onclick = async () => { if (!confirm('¿Eliminar esta tarea?')) return; try { await api('/' + item.id, { method: 'DELETE' }); await loadTasks(); } catch (e) { message.textContent = e.message; } };
    actions.append(edit, del); row.append(detail, actions); list.append(row);
  }
}
form.addEventListener('submit', async event => {
  event.preventDefault();
  const id = idInput.value;
  const payload = { title: titleInput.value.trim(), isComplete: completeInput.checked };
  if (!payload.title) return;
  try {
    await api(id ? '/' + id : '', { method: id ? 'PUT' : 'POST', body: JSON.stringify(payload) });
    resetForm(); await loadTasks();
  } catch (e) { message.textContent = e.message; }
});
cancelBtn.addEventListener('click', resetForm);
document.getElementById('refreshBtn').addEventListener('click', loadTasks);
loadTasks();
