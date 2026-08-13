// Bật/tắt menu điều hướng trên mobile (dưới breakpoint lg = 992px, khớp navbar-expand-lg của site gốc).
// Last modified: 2026-08-13
(function () {
  const toggle = document.getElementById("nav-toggle");
  const nav = document.getElementById("main-nav");
  if (!toggle || !nav) return;

  toggle.addEventListener("click", () => {
    const isOpen = nav.classList.toggle("flex");
    nav.classList.toggle("hidden", !isOpen);
    toggle.setAttribute("aria-expanded", String(isOpen));
  });
})();
