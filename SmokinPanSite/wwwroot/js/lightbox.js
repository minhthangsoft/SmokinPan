// Lightbox phóng to ảnh khi click, điều hướng prev/next trong cùng group, đóng bằng nút/phím Escape/click nền.
// Last modified: 2026-08-13
(function () {
  let currentGroup = [];
  let currentIndex = 0;
  let overlay = null;

  // Tạo overlay phóng to ảnh với nút đóng, prev/next, và click nền.
  // Last modified: 2026-08-13
  function buildOverlay() {
    const el = document.createElement("div");
    el.className = "fixed inset-0 z-[100] hidden items-center justify-center bg-black";
    el.innerHTML = `
      <button type="button" class="lightbox-close absolute right-4 top-4 text-3xl text-white" aria-label="Đóng">&times;</button>
      <button type="button" class="lightbox-prev absolute left-4 text-4xl text-white" aria-label="Ảnh trước">&#8249;</button>
      <img class="lightbox-image max-h-[90vh] max-w-[90vw] object-contain" alt="" />
      <button type="button" class="lightbox-next absolute right-4 text-4xl text-white" aria-label="Ảnh sau">&#8250;</button>
    `;
    document.body.appendChild(el);
    el.querySelector(".lightbox-close").addEventListener("click", close);
    el.querySelector(".lightbox-prev").addEventListener("click", () => step(-1));
    el.querySelector(".lightbox-next").addEventListener("click", () => step(1));
    el.addEventListener("click", (e) => {
      if (e.target === el) close();
    });
    return el;
  }

  // Mở lightbox, hiển thị group ảnh từ index chỉ định, và khóa scroll trang nền khi overlay đang mở.
  // Last modified: 2026-08-13
  function open(group, index) {
    currentGroup = group;
    currentIndex = index;
    if (!overlay) overlay = buildOverlay();
    overlay.classList.remove("hidden");
    overlay.classList.add("flex");
    document.body.classList.add("overflow-hidden");
    render();
  }

  // Cập nhật src và alt ảnh phóng to theo currentIndex hiện tại.
  // Last modified: 2026-08-13
  function render() {
    const img = overlay.querySelector(".lightbox-image");
    img.src = currentGroup[currentIndex].src;
    img.alt = currentGroup[currentIndex].alt;
  }

  // Điều hướng ảnh với delta (±1), quay vòng trong group.
  // Last modified: 2026-08-13
  function step(delta) {
    currentIndex = (currentIndex + delta + currentGroup.length) % currentGroup.length;
    render();
  }

  // Đóng lightbox bằng ẩn overlay và mở khóa lại scroll trang nền.
  // Last modified: 2026-08-13
  function close() {
    overlay.classList.add("hidden");
    overlay.classList.remove("flex");
    document.body.classList.remove("overflow-hidden");
  }

  // Xử lý Escape/ArrowLeft/ArrowRight khi lightbox đang mở; preventDefault để tránh cuộn trang nền theo phím mũi tên.
  // Last modified: 2026-08-13
  document.addEventListener("keydown", (e) => {
    if (!overlay || overlay.classList.contains("hidden")) return;
    if (e.key !== "Escape" && e.key !== "ArrowLeft" && e.key !== "ArrowRight") return;
    e.preventDefault();
    if (e.key === "Escape") close();
    if (e.key === "ArrowLeft") step(-1);
    if (e.key === "ArrowRight") step(1);
  });

  document.querySelectorAll(".lightbox-trigger").forEach((trigger) => {
    const groupName = trigger.dataset.lightboxGroup;
    const groupEls = [...document.querySelectorAll(`.lightbox-trigger[data-lightbox-group="${groupName}"]`)];
    const group = groupEls.map((el) => ({ src: el.dataset.lightboxSrc, alt: el.querySelector("img")?.alt || "" }));
    trigger.addEventListener("click", () => open(group, groupEls.indexOf(trigger)));
  });
})();
