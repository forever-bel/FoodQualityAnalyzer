// Дополнительные функции для FoodQualityAnalyzer

// Сохранение выбранных продуктов
function saveSelectedProducts() {
    var selectedProducts = [];
    $('.product-checkbox:checked').each(function () {
        var id = $(this).val();
        var name = $(this).closest('tr').find('td:nth-child(2)').text().trim();
        selectedProducts.push({ id: id, name: name });
    });

    localStorage.setItem('selectedProducts', JSON.stringify(selectedProducts));
}

// Загрузка выбранных продуктов
function loadSelectedProducts() {
    var selectedProducts = JSON.parse(localStorage.getItem('selectedProducts') || '[]');
    $('.product-checkbox').each(function () {
        var id = $(this).val();
        var isSelected = selectedProducts.some(p => p.id == id);
        $(this).prop('checked', isSelected);
    });
    updateSelectedCount();
}

// Обновление счетчика выбранных продуктов
function updateSelectedCount() {
    var count = $('.product-checkbox:checked').length;
    $('#selectedCount').text(count);
    $('#analyzeSelected').prop('disabled', count === 0);
    $('#deleteSelected').prop('disabled', count === 0);
}

// Инициализация при загрузке страницы
$(document).ready(function () {
    // Загрузка выбранных продуктов если есть
    if ($('.product-checkbox').length > 0) {
        loadSelectedProducts();

        // Сохранение при изменении
        $('.product-checkbox').change(function () {
            saveSelectedProducts();
            updateSelectedCount();
        });
    }

    // Подсветка строк с истекающим сроком
    $('td:nth-child(5)').each(function () {
        var days = parseInt($(this).text());
        if (days <= 3) {
            $(this).closest('tr').addClass('expired');
        } else if (days <= 7) {
            $(this).closest('tr').addClass('expiring-soon');
        }
    });

    // Инициализация tooltips
    $('[data-bs-toggle="tooltip"]').tooltip();
});