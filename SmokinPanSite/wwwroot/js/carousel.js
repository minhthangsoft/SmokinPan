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
    dot.className = "h-2 w-2 rounded-full bg-white/50 transition-colors";
    dot.addEventListener("click", () => goTo(index));
    dotsContainer?.appendChild(dot);
    return dot;
  });

  function show(index) {
    slides.forEach((slide, i) => slide.classList.toggle("is-active", i === index));
    dots.forEach((dot, i) => dot.classList.toggle("!bg-white", i === index));
    current = index;
  }

  function goTo(index) {
    show(index);
    resetTimer();
  }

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
