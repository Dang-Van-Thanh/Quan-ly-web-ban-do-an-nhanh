// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function updateCartCount() {
    $.get('/Cart/GetCartCount', function(count) {
        $('.cart-count').text(count);
    });
}

$(document).ready(function() {
    updateCartCount();
});

// Auto-hide alerts sau 3 giây
document.addEventListener('DOMContentLoaded', function () {
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            alert.classList.add('fade');
            alert.classList.remove('show');
        }, 3000); // 3 giây
    });
});

// Xác nhận khi xóa (áp dụng cho nút có class .btn-delete)
document.querySelectorAll('.btn-delete').forEach(button => {
    button.addEventListener('click', function (e) {
        const confirmDelete = confirm("Bạn có chắc chắn muốn xóa?");
        if (!confirmDelete) {
            e.preventDefault();
        }
    });
});

// Kích hoạt tooltip của Bootstrap (nếu dùng)
const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
tooltipTriggerList.map(function (tooltipTriggerEl) {
    return new bootstrap.Tooltip(tooltipTriggerEl);
});