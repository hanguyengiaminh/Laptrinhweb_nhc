// =============================
// HOME SLIDER (only runs if slider exists)
// =============================
const slides = [
  {
    subTitle: "Order Cakes Online",
    mainTitle: "Upto 80% Off",
    image:
      "https://images.unsplash.com/photo-1578985545062-69928b1d9587?auto=format&fit=crop&w=900&q=80",
  },
  {
    subTitle: "Fresh & Delicious",
    mainTitle: "Upto 50% Off",
    image:
      "https://images.unsplash.com/photo-1565958011703-44f9829ba187?auto=format&fit=crop&w=900&q=80",
  },
  {
    subTitle: "Special Birthday",
    mainTitle: "Flat 30% Off",
    image:
      "https://images.unsplash.com/photo-1542826438-bd32f43d626f?auto=format&fit=crop&w=900&q=80",
  },
];

let currentIndex = 0;

function showSlide(index) {
  const subTitleEl = document.querySelector(".sub-title");
  const mainTitleEl = document.querySelector(".main-title");
  const imageEl = document.getElementById("slide-img");
  if (!subTitleEl || !mainTitleEl || !imageEl) return;

  const slide = slides[index];
  subTitleEl.textContent = slide.subTitle;
  mainTitleEl.textContent = slide.mainTitle;
  imageEl.src = slide.image;
}

function nextSlide() {
  currentIndex = (currentIndex + 1) % slides.length;
  showSlide(currentIndex);
}

function prevSlide() {
  currentIndex = (currentIndex - 1 + slides.length) % slides.length;
  showSlide(currentIndex);
}

document.addEventListener("DOMContentLoaded", () => {
  // init slider if on home
  showSlide(currentIndex);

  // =============================
  // SHOP FILTER (only runs if shop exists)
  // =============================
  const categoryList = document.getElementById("categoryList");
  const productGrid = document.getElementById("productGrid");
  const resultHint = document.getElementById("resultHint");
  const emptyState = document.getElementById("emptyState");
  const viewAll = document.getElementById("viewAll");

  if (!categoryList || !productGrid) return;

  const categoryButtons = Array.from(categoryList.querySelectorAll("[data-category]"));
  const productCards = Array.from(productGrid.querySelectorAll(".product-card"));

  function setActiveCategory(btn) {
    categoryButtons.forEach((b) => b.classList.remove("is-active"));
    btn.classList.add("is-active");
  }

  function filterProducts(category) {
    let shown = 0;
    productCards.forEach((card) => {
      const cat = card.getAttribute("data-category");
      const match = category === "all" || cat === category;
      card.classList.toggle("is-hidden", !match);
      if (match) shown++;
    });

    if (resultHint) {
      const label =
        category === "all"
          ? "All"
          : category.charAt(0).toUpperCase() + category.slice(1);
      resultHint.textContent = `Showing: ${label}`;
    }
    if (emptyState) emptyState.hidden = shown !== 0;
  }

  categoryButtons.forEach((btn) => {
    btn.addEventListener("click", () => {
      const category = btn.getAttribute("data-category");
      setActiveCategory(btn);
      filterProducts(category);
    });
  });

  if (viewAll) {
    viewAll.addEventListener("click", () => {
      const allBtn = categoryButtons.find(
        (b) => b.getAttribute("data-category") === "all"
      );
      if (allBtn) {
        setActiveCategory(allBtn);
        filterProducts("all");
        allBtn.scrollIntoView({ behavior: "smooth", inline: "center", block: "nearest" });
      }
    });
  }

  filterProducts("all");
});
