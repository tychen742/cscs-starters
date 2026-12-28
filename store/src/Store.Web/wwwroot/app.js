// Shared helpers for the store pages. Instructor-supplied; no changes needed.

const NAV = `
  <div class="wrap">
    <a class="brand" href="/">Thistlewood Home and Hardware</a>
    <nav>
      <a href="/">Search</a>
      <a href="/price.html">Price check</a>
      <a href="/report.html">Data report</a>
      <a href="/perf.html">Performance</a>
      <a href="/status.html">Status</a>
    </nav>
  </div>`;

document.addEventListener("DOMContentLoaded", () => {
  const header = document.createElement("header");
  header.innerHTML = NAV;
  document.body.prepend(header);
});

// Fetches JSON. Returns { ok, status, data }. A 501 means a milestone is not built yet.
async function getJson(url) {
  const response = await fetch(url);
  let data = null;
  try { data = await response.json(); } catch { data = null; }
  return { ok: response.ok, status: response.status, data };
}

// Shows a problem response (not built, invalid input, or an error) in an element.
function showProblem(element, result) {
  const title = result.data && result.data.title ? result.data.title : `HTTP ${result.status}`;
  const detail = result.data && result.data.detail ? result.data.detail : "";
  element.innerHTML = `<div class="notice"><strong>${escapeHtml(title)}</strong>` +
    (detail ? `<br><span>${escapeHtml(detail)}</span>` : "") + `</div>`;
}

function escapeHtml(text) {
  return String(text).replace(/[&<>"']/g, c =>
    ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
}

function money(value) {
  return "$" + Number(value).toFixed(2);
}
