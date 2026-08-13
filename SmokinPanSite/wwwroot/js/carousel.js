// Khởi tạo carousel tự động chuyển slide (autoplay) + chấm điều hướng, dùng chung cho hero/about/space/testimonial.
// Last modified: 2026-08-13
function initCarousel(root) {
  const slides = root.querySelectorAll(".carousel-slide");
  const dotsContainer = root.querySelector(".carousel-dots");
  const autoplayMs = Number(root.dataset.autoplayMs) || 0;
  if (slides.length === 0) return;

  let current = 0;
  let timer = null;

  const dots = [...slides].map((_, index) => {
    const dot = document.createElement("button");
    dot.type = "button";
    dot.setAttribute("aria-label", `Slide ${index + 1}`);
    const isLight = root.dataset.dotColor === "brand";
    dot.className = `h-2 w-2 rounded-full transition-colors ${isLight ? "bg-brand-header/30" : "bg-white/50"}`;
    dot.addEventListener("click", () => goTo(index));
    dotsContainer?.appendChild(dot);
    return dot;
  });

  // Cập nhật slide hiện tại và đánh dấu dot tương ứng.
  // Last modified: 2026-08-13
  function show(index) {
    slides.forEach((slide, i) => slide.classList.toggle("is-active", i === index));
    const activeClass = root.dataset.dotColor === "brand" ? "!bg-brand-header" : "!bg-white";
    dots.forEach((dot, i) => dot.classList.toggle(activeClass, i === index));
    current = index;
  }

  // Điều hướng đến slide được chỉ định và reset timer tự động phát.
  // Last modified: 2026-08-13
  function goTo(index) {
    show(index);
    resetTimer();
  }

  // Reset timer tự động phát carousel (dừng timer cũ và bắt đầu lại nếu autoplay được kích hoạt).
  // Last modified: 2026-08-13
  function resetTimer() {
    if (timer) clearInterval(timer);
    if (autoplayMs > 0 && slides.length > 1) {
      timer = setInterval(() => show((current + 1) % slides.length), autoplayMs);
    }
  }

  show(0);
  resetTimer();
}

document.querySelectorAll(".carousel").forEach(initCarousel);
