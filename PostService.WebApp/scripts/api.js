/**
 * Клієнт REST API PostService.
 * @module api
 */

/** Адреса сервісу PostService (див. launchSettings.json серверного проєкту). */
export const API_URL = 'http://localhost:5211';

/** Значення переліку DeliveryType на сервері та їхні назви. */
export const DELIVERY_TYPES = [
  { value: 0, title: 'До відділення' },
  { value: 1, title: 'Кур’єрська доставка' },
  { value: 2, title: 'Експрес-кур’єрська доставка' },
];

/** Правила PostService (ті самі, що й у PostService.CommonTypes/PostingRules.cs). */
export const RULES = {
  nameMin: 2,
  nameMax: 100,
  contentMax: 200,
  maxWeight: 1000,
  maxDepartmentWeight: 30,
  maxSize: 300,
};

/** Помилка валідації, яку повернув сервер (HTTP 400, ValidationProblem). */
export class ValidationError extends Error {
  /** @param {Record<string, string[]>} fields помилки за полями */
  constructor(fields) {
    super(Object.values(fields).flat().join('\n') || 'Сервер відхилив дані.');
    this.name = 'ValidationError';
    this.fields = fields;
  }
}

/**
 * Виконує запит до API і повертає розібраний JSON (або null для 204).
 * @param {string} path шлях, наприклад '/postings/1'
 * @param {RequestInit} [options]
 */
async function request(path, options = {}) {
  let response;
  try {
    response = await fetch(API_URL + path, {
      ...options,
      headers: { 'Content-Type': 'application/json', ...(options.headers ?? {}) },
    });
  } catch {
    throw new Error(`Сервер недоступний. Запустіть PostService (${API_URL}).`);
  }

  if (response.status === 400) {
    const problem = await response.json().catch(() => ({}));
    throw new ValidationError(problem.errors ?? {});
  }
  if (response.status === 404) throw new Error('Відправлення не знайдено (можливо, його вже видалено).');
  if (!response.ok) throw new Error(`Помилка сервера: HTTP ${response.status}`);

  return response.status === 204 ? null : response.json();
}

/** Операції над поштовими відправленнями. */
export const postingApi = {
  /** GET /postings */
  list: () => request('/postings'),
  /** GET /postings/{id} */
  get: (id) => request(`/postings/${id}`),
  /** POST /postings */
  create: (data) => request('/postings', { method: 'POST', body: JSON.stringify(data) }),
  /** PUT /postings/{id} */
  update: (id, data) => request(`/postings/${id}`, { method: 'PUT', body: JSON.stringify({ ...data, id }) }),
  /** DELETE /postings/{id} */
  remove: (id) => request(`/postings/${id}`, { method: 'DELETE' }),
};

/** @param {number} value */
export const deliveryTitle = (value) => DELIVERY_TYPES.find((t) => t.value === value)?.title ?? value;
