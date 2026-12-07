(() => {
  const form = document.querySelector('#studentFilter');
  if (!form) return;
  const results = document.querySelector(form.dataset.results || '#studentResults');
  if (!results) return;
  const exportLink = document.querySelector('#studentExport');
  let timer;
  let active;
  const refresh = async (page = 1) => {
    clearTimeout(timer);
    active?.abort();
    const request = new AbortController();
    active = request;
    const params = new URLSearchParams(new FormData(form));
    params.set('page', page);
    const url = new URL(form.action, location.href);
    url.search = params.toString();
    try {
      const response = await fetch(url, {
        signal: request.signal,
        headers: { 'X-Requested-With': 'XMLHttpRequest' }
      });
      if (response.redirected) { location.assign(response.url); return; }
      if (!response.ok) throw new Error('Request failed');
      const html = await response.text();
      if (request.signal.aborted) return;
      results.innerHTML = html;
      const exportUrl = results.querySelector('[data-export-url]')?.dataset.exportUrl;
      if (exportLink && exportUrl) exportLink.href = exportUrl;
      history.replaceState(null, '', url);
    } catch (error) {
      if (error.name !== 'AbortError' && !request.signal.aborted) location.assign(url);
    }
  };
  form.addEventListener('submit', event => { event.preventDefault(); refresh(1); });
  form.addEventListener('input', event => {
    if (event.target.name === 'search') {
      clearTimeout(timer);
      active?.abort();
      timer = setTimeout(() => refresh(1), 350);
    }
  });
  form.addEventListener('change', event => {
    if (event.target.matches('select')) refresh(1);
  });
  results.addEventListener('click', event => {
    const button = event.target.closest('.ajax-page');
    if (button && !button.disabled) refresh(Number(button.dataset.page));
  });
})();

// Form có data-confirm: hỏi lại trước khi gửi (ví dụ Khóa / Đặt lại mật khẩu ở trang Tài khoản).
document.addEventListener('submit', event => {
  const message = event.target.dataset?.confirm;
  if (message && !window.confirm(message)) event.preventDefault();
});
