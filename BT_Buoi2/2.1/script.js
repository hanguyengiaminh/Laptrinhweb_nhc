document
  .getElementById("fileInput")
  .addEventListener("change", function (event) {
    const file = event.target.files[0];

    // Kiểm tra định dạng file
    if (file && file.name.endsWith(".csv")) {
      const reader = new FileReader();

      // Khi đọc file thành công
      reader.onload = function (e) {
        const text = e.target.result;
        displayCSV(text);
      };

      // Đọc file với mã hóa UTF-8 để hiển thị tiếng Việt
      reader.readAsText(file, "UTF-8");
    } else {
      alert("Vui lòng chọn file đúng định dạng .csv");
      // Xóa input nếu chọn sai
      event.target.value = "";
      document.getElementById("tableContainer").innerHTML = "";
    }
  });

// Hàm xử lý và hiển thị dữ liệu
function displayCSV(csvText) {
  // Tách dòng, loại bỏ các dòng trống
  const rows = csvText.trim().split("\n");

  if (rows.length === 0) return;

  let tableHTML = "<table>";

  rows.forEach((row, index) => {
    // Tách cột bằng dấu phẩy
    const cols = row.split(",");

    tableHTML += "<tr>";

    cols.forEach((col) => {
      // Dòng đầu tiên là tiêu đề (th), các dòng sau là dữ liệu (td)
      if (index === 0) {
        tableHTML += `<th>${col.trim()}</th>`;
      } else {
        tableHTML += `<td>${col.trim()}</td>`;
      }
    });

    tableHTML += "</tr>";
  });

  tableHTML += "</table>";

  // Đưa bảng vào giao diện
  document.getElementById("tableContainer").innerHTML = tableHTML;
  document.querySelector(".btn-export").addEventListener("click", function () {
    const table = document.querySelector("table");
    if (!table) {
      alert("Không có dữ liệu để xuất");
      return;
    }

    let csvContent = "";
    const rows = table.querySelectorAll("tr");

    rows.forEach((row) => {
      const cols = row.querySelectorAll("th, td");
      const rowData = [];
      cols.forEach((col) => {
        // Xử lý trường hợp có dấu phẩy trong dữ liệu
        let text = col.innerText.replace(/"/g, '""');
        if (text.includes(",") || text.includes('"')) {
          text = `"${text}"`;
        }
        rowData.push(text);
      });
      csvContent += rowData.join(",") + "\n";
    });

    // Tạo file CSV và tải xuống
    const blob = new Blob([csvContent], { type: "text/csv;charset=utf-8;" });
    const url = URL.createObjectURL(blob);

    const link = document.createElement("a");
    link.href = url;
    link.download = "sinhvien.csv";
    link.click();

    URL.revokeObjectURL(url);
  });
}
