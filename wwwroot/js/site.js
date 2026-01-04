document.addEventListener("DOMContentLoaded", function () {

    if (document.querySelector(".featuredSwiper")) {
        new Swiper(".featuredSwiper", {
            loop: true,
            speed: 900,

            autoplay: {
                delay: 3000,
                disableOnInteraction: false
            },

            pagination: {
                el: ".swiper-pagination",
                clickable: true
            },

            navigation: {
                nextEl: ".swiper-button-next",
                prevEl: ".swiper-button-prev"
            }
        });
    }

});
