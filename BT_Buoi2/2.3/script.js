document
  .getElementById("ticketNumber")
  .addEventListener("keypress", function (event) {
    if (event.key === "Enter") {
      // nhấn Enter là hoạt động
      event.preventDefault();
      checkPrize();
    }
  });

function checkPrize() {
  var userNumberRaw = document.getElementById("ticketNumber").value;
  var userNumber = userNumberRaw.toString().trim();
  var resultDisplay = document.getElementById("resultMessage");

  // Phải nhập đủ 6 số
  if (userNumber.length !== 6) {
    alert("Vui lòng nhập đủ 6 số trên vé!");
    return;
  }

  const prizes = {
    "Đặc biệt": ["359722"],
    "Giải nhất": ["48670"],
    "Giải nhì": ["79155"],
    "Giải ba": ["03225", "49331"],
    "Giải tư": ["67816", "92462", "21942", "36097", "01206", "90230", "22598"],
    "Giải năm": ["7213"],
    "Giải sáu": ["2020", "0194", "8175"],
    "Giải bảy": ["435"],
    "Giải tám": ["81"],
  };

  function checkMatch(ticket, prizeNumber) {
    return ticket.slice(-prizeNumber.length) === prizeNumber;
  }

  // 1. Kiểm tra Giải Đặc Biệt
  if (userNumber === prizes["Đặc biệt"][0]) {
    resultDisplay.innerHTML =
      "🎉 Chúc mừng! Bạn trúng <b style='color:red'>GIẢI ĐẶC BIỆT</b>";
    showWinnerModal();
    startFireworks();
    return;
  }

  // 2. Kiểm tra Giải An Ủi (Sai số đầu, trúng 5 số cuối)
  if (userNumber.slice(-5) === prizes["Đặc biệt"][0].slice(-5)) {
    resultDisplay.innerHTML =
      "Chúc mừng! Bạn trúng <b style='color:orange'>GIẢI AN ỦI</b> (Sai số đầu, trúng 5 số cuối)";
    showWinnerModal();
    startFireworks();
    return;
  }

  // 3. Các giải khác (Ưu tiên từ cao xuống thấp)
  let prizeOrder = [
    "Giải nhất",
    "Giải nhì",
    "Giải ba",
    "Giải tư",
    "Giải năm",
    "Giải sáu",
    "Giải bảy",
    "Giải tám",
  ];

  for (let prizeName of prizeOrder) {
    for (let winNum of prizes[prizeName]) {
      if (checkMatch(userNumber, winNum)) {
        resultDisplay.innerHTML =
          "Chúc mừng! Bạn trúng <b>" + prizeName.toUpperCase() + "</b>";

        // Giải Nhất, Nhì -> Hiện Modal + Pháo hoa
        if (prizeName === "Giải nhất" || prizeName === "Giải nhì") {
          showWinnerModal();
          startFireworks();
        } else {
          // Giải nhỏ -> Không hiện Modal, tự động reset để khách nhập tiếp
          stopFireworks();
          resetInputDelay(4000); // Tự xóa số sau 3 giây (không hiện modal)
        }
        return;
      }
    }
  }

  // 4. Không trúng
  resultDisplay.innerHTML = "Rất tiếc, vé của bạn không trúng giải nào.";
  resultDisplay.style.color = "black";
  stopFireworks();

  // Nếu không trúng, cũng tự xóa số sau 2 giây để khách nhập vé mới cho lẹ
  // resetInputDelay(2000); // (Bỏ comment dòng này nếu muốn)
}

/* --- PHẦN 2: QUẢN LÝ MODAL & TỰ ĐỘNG TẮT --- */
const modal = document.getElementById("winnerModal");
const closeModalBtn = document.getElementById("closeModal");
let autoCloseTimer;
let resetInputTimer;

// Hàm hiện Modal và hẹn giờ tắt
function showWinnerModal() {
  if (modal) modal.classList.add("show");

  // Xóa hẹn giờ cũ để tránh lỗi
  if (autoCloseTimer) clearTimeout(autoCloseTimer);

  autoCloseTimer = setTimeout(() => {
    closeWinnerModal();
  }, 3000);
}

// Hàm đóng Modal và Reset ô nhập
function closeWinnerModal() {
  if (modal) modal.classList.remove("show");

  stopFireworks();
  if (autoCloseTimer) clearTimeout(autoCloseTimer);

  // Xóa trắng ô nhập và focus lại
  resetInputNow();
}

// Hàm xóa ô nhập ngay lập tức
function resetInputNow() {
  const ticketInput = document.getElementById("ticketNumber");
  const resultDisplay = document.getElementById("resultMessage");

  if (ticketInput) {
    ticketInput.value = "";
    ticketInput.focus();
  }
  if (resultDisplay) {
    resultDisplay.textContent = "";
  }
}

// Hàm hẹn giờ xóa ô nhập (dùng cho các giải nhỏ không hiện modal)
function resetInputDelay(delay) {
  if (resetInputTimer) clearTimeout(resetInputTimer);
  resetInputTimer = setTimeout(() => {
    resetInputNow();
  }, delay);
}

// Gán sự kiện nút X
if (closeModalBtn) closeModalBtn.addEventListener("click", closeWinnerModal);

// Đóng khi click ra ngoài
if (modal)
  modal.addEventListener("click", function (e) {
    if (e.target === modal) closeWinnerModal();
  });

/* --- PHẦN 3: HIỆU ỨNG PHÁO HOA --- */
const canvas = document.getElementById("fireworksCanvas");
const ctx = canvas ? canvas.getContext("2d") : null;
let particles = [];
let animationId;
let intervalId;

function resizeCanvas() {
  if (canvas) {
    canvas.width = window.innerWidth;
    canvas.height = window.innerHeight;
  }
}
window.addEventListener("resize", resizeCanvas);

function createParticle(x, y) {
  const particleCount = 30;
  for (let i = 0; i < particleCount; i++) {
    particles.push({
      x: x,
      y: y,
      radius: Math.random() * 3 + 1,
      color: `hsl(${Math.random() * 360}, 100%, 50%)`,
      velocity: { x: (Math.random() - 0.5) * 6, y: (Math.random() - 0.5) * 6 },
      alpha: 1,
    });
  }
}

function animate() {
  if (!ctx) return;
  animationId = requestAnimationFrame(animate);
  ctx.fillStyle = "rgba(0, 0, 0, 0.1)";
  ctx.fillRect(0, 0, canvas.width, canvas.height);

  particles.forEach((p, index) => {
    if (p.alpha <= 0) {
      particles.splice(index, 1);
    } else {
      p.velocity.y += 0.05;
      p.x += p.velocity.x;
      p.y += p.velocity.y;
      p.alpha -= 0.01;
      ctx.save();
      ctx.globalAlpha = p.alpha;
      ctx.fillStyle = p.color;
      ctx.beginPath();
      ctx.arc(p.x, p.y, p.radius, 0, Math.PI * 2);
      ctx.fill();
      ctx.restore();
    }
  });
}

function startFireworks() {
  if (canvas) {
    canvas.style.display = "block";
    resizeCanvas();
    animate();
    if (intervalId) clearInterval(intervalId);
    intervalId = setInterval(() => {
      if (canvas.style.display === "block") {
        createParticle(
          Math.random() * canvas.width,
          (Math.random() * canvas.height) / 2,
        );
      }
    }, 800);
  }
}

function stopFireworks() {
  if (canvas) canvas.style.display = "none";
  if (animationId) cancelAnimationFrame(animationId);
  if (intervalId) clearInterval(intervalId);
  particles = [];
  if (ctx && canvas) ctx.clearRect(0, 0, canvas.width, canvas.height);
}
