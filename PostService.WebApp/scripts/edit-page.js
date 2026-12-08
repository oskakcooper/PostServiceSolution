import { postingApi, DELIVERY_TYPES, RULES, ValidationError } from './api.js';
import { notify, notifyAfterRedirect } from './notify.js';

const form = document.querySelector('#posting-form');
const title = document.querySelector('#page-title');
const saveButton = form.querySelector('button[type="submit"]');

/** Id з адреси сторінки: posting-edit.html?id=5 — редагування, без id — створення. */
const id = Number(new URL(location.href).searchParams.get('id')) || null;

// Список способів доставки
for (const t of DELIVERY_TYPES) form.deliveryType.add(new Option(t.title, t.value));

/** Правила перевірки полів (повертають текст помилки або ''). */
const validators = {
  from: (v) => checkName(v),
  to: (v) => checkName(v),
  content: (v) => (!v.trim() ? 'Вкажіть вміст відправлення.' : v.length > RULES.contentMax ? `Не довше ${RULES.contentMax} символів.` : ''),
  weight: (v) => {
    const w = Number(v);
    if (!v || !(w > 0) || w > RULES.maxWeight) return `Вага від 0.01 до ${RULES.maxWeight} кг.`;
    if (form.deliveryType.value === '0' && w > RULES.maxDepartmentWeight) return `До відділення — не більше ${RULES.maxDepartmentWeight} кг.`;
    return '';
  },
  width: (v) => checkSize(v),
  height: (v) => checkSize(v),
  depth: (v) => checkSize(v),
  value: (v) => (v !== '' && !(Number(v) >= 0) ? 'Невід’ємне число або порожньо.' : ''),
  price: (v) => (v === '' || !(Number(v) >= 0) ? 'Вкажіть невід’ємну вартість.' : ''),
};

function checkName(v) {
  const len = v.trim().length;
  if (!len) return 'Поле обов’язкове.';
  if (len < RULES.nameMin || len > RULES.nameMax) return `Від ${RULES.nameMin} до ${RULES.nameMax} символів.`;
  return '';
}

function checkSize(v) {
  const n = Number(v);
  return !Number.isInteger(n) || n < 1 || n > RULES.maxSize ? `Ціле число від 1 до ${RULES.maxSize} см.` : '';
}

/** Показує або прибирає помилку біля поля. */
function setError(name, message) {
  const input = form.elements[name];
  const hint = form.querySelector(`[data-error-for="${name}"]`);
  input.classList.toggle('invalid', Boolean(message));
  if (hint) hint.textContent = message;
}

function validateField(name) {
  const message = validators[name]?.(form.elements[name].value) ?? '';
  setError(name, message);
  return !message;
}

// Перевірка при зміні поля, зняття помилки під час введення
for (const name of Object.keys(validators)) {
  form.elements[name].addEventListener('change', () => validateField(name));
  form.elements[name].addEventListener('input', () => setError(name, ''));
}
form.deliveryType.addEventListener('change', () => validateField('weight'));

/** Збирає дані форми у формат PostingPostDto. */
function readForm() {
  const data = Object.fromEntries(new FormData(form));
  return {
    from: data.from.trim(),
    to: data.to.trim(),
    content: data.content.trim(),
    deliveryType: Number(data.deliveryType),
    weight: Number(data.weight),
    width: Number(data.width),
    height: Number(data.height),
    depth: Number(data.depth),
    value: data.value === '' ? null : Number(data.value),
    price: Number(data.price),
  };
}

/** Заповнює форму даними відправлення. */
function fillForm(p) {
  for (const name of ['from', 'to', 'content', 'weight', 'width', 'height', 'depth', 'price']) form.elements[name].value = p[name];
  form.deliveryType.value = String(p.deliveryType);
  form.value.value = p.value ?? '';
}

form.addEventListener('submit', async (event) => {
  event.preventDefault();
  const invalid = Object.keys(validators).filter((name) => !validateField(name));
  if (invalid.length) {
    form.elements[invalid[0]].focus();
    notify('Виправте помилки у виділених полях.', 'warn');
    return;
  }

  saveButton.disabled = true;
  try {
    const data = readForm();
    if (id) {
      await postingApi.update(id, data);
      notifyAfterRedirect(`Зміни у відправленні №${id} збережено.`);
    } else {
      const created = await postingApi.create(data);
      notifyAfterRedirect(`Відправлення №${created.id} створено.`);
    }
    location.href = 'posting-list.html';
  } catch (error) {
    if (error instanceof ValidationError) {
      for (const [field, messages] of Object.entries(error.fields)) {
        const name = field.charAt(0).toLowerCase() + field.slice(1);
        if (form.elements[name]) setError(name, messages.join(' '));
      }
      notify('Сервер відхилив дані: ' + error.message, 'warn');
    } else {
      notify(error.message, 'error');
    }
  } finally {
    saveButton.disabled = false;
  }
});

form.querySelector('#cancel').addEventListener('click', () => {
  location.href = 'posting-list.html';
});

// Режим редагування: завантажуємо запис із сервера
if (id) {
  title.textContent = `Редагування відправлення №${id}`;
  document.title = title.textContent;
  try {
    fillForm(await postingApi.get(id));
  } catch (error) {
    notify(error.message, 'error');
    saveButton.disabled = true;
  }
}
