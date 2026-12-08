/**
 * Спливаючі повідомлення для користувача.
 * @module notify
 */

/**
 * Показує повідомлення в правому нижньому куті.
 * @param {string} text текст
 * @param {'ok'|'warn'|'error'} [kind]
 */
export function notify(text, kind = 'ok') {
  let box = document.querySelector('.notify-box');
  if (!box) {
    box = document.createElement('div');
    box.className = 'notify-box';
    document.body.append(box);
  }
  const item = document.createElement('div');
  item.className = `notify notify-${kind}`;
  item.textContent = text;
  box.append(item);
  setTimeout(() => item.remove(), kind === 'error' ? 7000 : 4000);
}

/** Повідомлення, яке потрібно показати після переходу на іншу сторінку. */
export function notifyAfterRedirect(text, kind = 'ok') {
  sessionStorage.setItem('notify', JSON.stringify({ text, kind }));
}

/** Показує відкладене повідомлення (викликається при завантаженні сторінки). */
export function showPendingNotify() {
  const saved = sessionStorage.getItem('notify');
  if (!saved) return;
  sessionStorage.removeItem('notify');
  const { text, kind } = JSON.parse(saved);
  notify(text, kind);
}
