

$(document).ready(function () {
    $('.producto').click(function () {
        var id = $(this).find("input").attr("name")
        location.href = "/Home/Producto?id_producto=" + id;
    });
});