document.addEventListener("DOMContentLoaded", () => {
  // 1. Hiệu ứng hiển thị khi cuộn (Scroll Reveal)
  const revealEls = document.querySelectorAll(
    ".news-item, .article-detail, .widget",
  );
  const observer = new IntersectionObserver(
    (entries) => {
      entries.forEach((e) => {
        if (e.isIntersecting) e.target.classList.add("is-visible");
      });
    },
    { threshold: 0.12 },
  );

  revealEls.forEach((el) => {
    el.classList.add("reveal");
    observer.observe(el);
  });

  // 2. Thanh tiến trình (Scroll Progress) & Nút Back to Top
  const bar = document.getElementById("progressBar");
  const btn = document.getElementById("backToTop");

  window.addEventListener(
    "scroll",
    () => {
      const doc = document.documentElement;
      const scrollTotal = doc.scrollHeight - doc.clientHeight;
      const scrollPos = doc.scrollTop;

      // Tính % cuộn
      const pct = scrollTotal > 0 ? (scrollPos / scrollTotal) * 100 : 0;

      if (bar) bar.style.width = pct + "%";

      // Hiện nút back to top khi cuộn > 450px
      if (btn) {
        if (scrollPos > 450) btn.classList.add("show");
        else btn.classList.remove("show");
      }
    },
    { passive: true },
  );

  // 3. Sự kiện click Back to Top
  if (btn) {
    btn.addEventListener("click", () => {
      window.scrollTo({ top: 0, behavior: "smooth" });
    });
  }
});
