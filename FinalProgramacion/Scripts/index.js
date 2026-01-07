
function tamañoil() {
    $("#carousel ul li").width($("#principal").width());
    $("#carousel ul li img").width($("#carousel ul li").width());
    $("#carousel ul li").height($("#carousel ul li img").height());;
}


//carrusel
$(document).ready(
    function () {
        var t = setInterval(function () {
            $("#carousel ul").animate({ marginLeft: -($("#carousel ul li img").width())/*tamaño imagen*/ }, 1000, function () {
                $(this).find("li:last").after($(this).find("li:first"));
                $(this).css({ marginLeft: 0 });
            })
        }, 5000);
    }
    );


//tamaño de los li
$(document).ready(tamañoil());

var resizeTimer;

$(window).on('resize', function (e) {

    clearTimeout(resizeTimer);
    resizeTimer = setTimeout(function () {

        tamañoil();

    }, 250);

});

