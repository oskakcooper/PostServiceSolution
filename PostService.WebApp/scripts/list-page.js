import { postingApi, deliveryTitle } from './api.js';
import { notify, showPendingNotify } from './notify.js';

const tbody = document.querySelector('#postings tbody');
const counter = document.querySelector('#counter');

/** Формат числа з двома знаками. */
const money = (n) => (n == null ? '—' : Number(n).toFixed(2));

/** Створює рядок таблиці для одного відправлення. */
function renderRow(p) {
  const tr = document.createElement('tr');
  const cells = [
    p.id,
    p.from,
    p.to,
    p.content,
    deliveryTitle(p.deliveryType),
    Number(p.weight).toFixed(2),
    `${p.width}×${p.height}×${p.depth}`,
    money(p.value),
    money(p.price),
    new Date(p.createdAt).toLocaleString('uk-UA', { dateStyle: 'short', timeStyle: 'short' }),
  ];
  for (const value of cells) {
    const td = document.createElement('td');
    td.textContent = value;
    tr.append(td);
  }

  const actions = document.createElement('td');
  actions.className = 'actions';

  const edit = document.createElement('a');
  edit.href = `posting-edit.html?id=${p.id}`;
  edit.className = 'btn btn-small';
  edit.textContent = 'Редагувати';

  const del = document.createElement('button');
  del.type = 'button';
  del.className = 'btn btn-small btn-danger';
  del.textContent = 'Видалити';
  del.addEventListener('click', () => removePosting(p, tr));

  actions.append(edit, del);
  tr.append(actions);
  return tr;
}

/** Завантажує список відправлень із сервера. */
async function load() {
  tbody.innerHTML = '<tr><td colspan="11" class="muted">Завантаження…</td></tr>';
  try {
    const list = await postingApi.list();
    tbody.replaceChildren(...list.map(renderRow));
    if (list.length === 0) tbody.innerHTML = '<tr><td colspan="11" class="muted">Відправлень ще немає. Натисніть «Створити».</td></tr>';
    counter.textContent = `Усього: ${list.length}`;
  } catch (error) {
    tbody.innerHTML = '';
    counter.textContent = '';
    notify(error.message, 'error');
  }
}

/** Видаляє відправлення після підтвердження. */
async function removePosting(posting, row) {
  if (!confirm(`Видалити відправлення №${posting.id} (${posting.from} → ${posting.to})?`)) return;
  try {
    await postingApi.remove(posting.id);
    row.remove();
    notify(`Відправлення №${posting.id} видалено.`);
    counter.textContent = `Усього: ${tbody.rows.length}`;
  } catch (error) {
    notify(error.message, 'error');
  }
}

document.querySelector('#refresh').addEventListener('click', load);
showPendingNotify();
load();
